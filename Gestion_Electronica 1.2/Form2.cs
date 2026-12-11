using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gestion_Electronica_1._1
{
    public partial class Form2 : Form
    {
        private int _idEquipo = 0;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigurarControles();
                ConfigurarGrid();
                CargarClientes();
                CargarTiposEquipos();
                CargarEstados();
                CargarEquipos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el formulario.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarControles()
        {
            cmbDueno.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;

            nudCosto.DecimalPlaces = 2;
            nudCosto.Maximum = 99999999.99m;
            nudCosto.Minimum = 0;
            nudCosto.Increment = 100;
            nudCosto.ThousandsSeparator = true;

            dtpSalida.ShowCheckBox = true;
            dtpSalida.Checked = false;
            dtpEntrada.Value = DateTime.Today;
            dtpSalida.Value = DateTime.Today;
        }

        private void ConfigurarGrid()
        {
            dgvEquipos.AutoGenerateColumns = true;
            dgvEquipos.ReadOnly = true;
            dgvEquipos.MultiSelect = false;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.RowHeadersVisible = false;
        }

        private void CargarClientes()
        {
            const string consulta = @"
                SELECT IdCliente,
                       (Nombre + ' ' + Apellido) AS NombreCompleto
                FROM Clientes
                ORDER BY Nombre, Apellido;";

            DataTable clientes = ConexionDB.ConsultaDB(consulta);

            cmbDueno.DataSource = clientes;
            cmbDueno.DisplayMember = "NombreCompleto";
            cmbDueno.ValueMember = "IdCliente";
            cmbDueno.SelectedIndex = -1;
        }

        private void CargarTiposEquipos()
        {
            cmbTipoEquipo.Items.Clear();
            cmbTipoEquipo.Items.AddRange(new object[]
            {
                "Televisor",
                "Radio",
                "Bocina",
                "Microondas",
                "Monitor",
                "Licuadora",
                "Computadora",
                "Otro"
            });
            cmbTipoEquipo.SelectedIndex = -1;
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new object[]
            {
                "Recibido",
                "En diagnóstico",
                "Pendiente de aprobación",
                "En reparación",
                "Pendiente de repuestos",
                "Reparado",
                "Entregado",
                "Cancelado",
                "Sin solución"
            });
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarEquipos()
        {
            const string consulta = @"
                SELECT e.IdEquipo,
                       e.IdCliente,
                       (c.Nombre + ' ' + c.Apellido) AS Dueno,
                       e.TipoEquipo,
                       e.Marca,
                       e.Modelo,
                       e.Falla,
                       e.FechaEntrada,
                       e.FechaSalida,
                       e.Estado,
                       e.Costo
                FROM Equipos e
                INNER JOIN Clientes c ON c.IdCliente = e.IdCliente
                ORDER BY e.IdEquipo DESC;";

            DataTable equipos = ConexionDB.ConsultaDB(consulta);
            dgvEquipos.DataSource = equipos;

            if (dgvEquipos.Columns.Contains("IdEquipo"))
            {
                dgvEquipos.Columns["IdEquipo"].HeaderText = "ID";
                dgvEquipos.Columns["IdEquipo"].FillWeight = 35;
            }
            if (dgvEquipos.Columns.Contains("IdCliente"))
            {
                dgvEquipos.Columns["IdCliente"].Visible = false; 
            }
            if (dgvEquipos.Columns.Contains("Dueno"))
            {
                dgvEquipos.Columns["Dueno"].HeaderText = "Dueño";
            }
            if (dgvEquipos.Columns.Contains("FechaEntrada"))
            {
                dgvEquipos.Columns["FechaEntrada"].HeaderText = "Entrada";
                dgvEquipos.Columns["FechaEntrada"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvEquipos.Columns.Contains("FechaSalida"))
            {
                dgvEquipos.Columns["FechaSalida"].HeaderText = "Salida";
                dgvEquipos.Columns["FechaSalida"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvEquipos.Columns.Contains("Costo"))
            {
                dgvEquipos.Columns["Costo"].DefaultCellStyle.Format = "N2";
            }
        }

        private bool Validar()
        {
            if (cmbDueno.SelectedIndex == -1 || cmbDueno.SelectedValue == null)
            {
                MessageBox.Show("Seleccione el dueño del equipo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDueno.Focus();
                return false;
            }

            if (cmbTipoEquipo.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cmbTipoEquipo.Text))
            {
                MessageBox.Show("Seleccione el tipo de equipo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipoEquipo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFalla.Text))
            {
                MessageBox.Show("Ingrese la falla reportada del equipo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFalla.Focus();
                return false;
            }

            if (cmbEstado.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cmbEstado.Text))
            {
                MessageBox.Show("Seleccione el estado del equipo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return false;
            }

            if (dtpSalida.Checked && dtpSalida.Value.Date < dtpEntrada.Value.Date)
            {
                MessageBox.Show("La fecha de salida no puede ser anterior a la fecha de entrada.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpSalida.Focus();
                return false;
            }

            return true;
        }

        private SqlParameter[] ConstruirParametros(bool incluirId)
        {
            var parametros = new System.Collections.Generic.List<SqlParameter>
            {
                new SqlParameter("@IdCliente", Convert.ToInt32(cmbDueno.SelectedValue)),
                new SqlParameter("@TipoEquipo", cmbTipoEquipo.Text.Trim()),
                new SqlParameter("@Marca", string.IsNullOrWhiteSpace(txtMarca.Text) ? (object)DBNull.Value : txtMarca.Text.Trim()),
                new SqlParameter("@Modelo", string.IsNullOrWhiteSpace(txtModelo.Text) ? (object)DBNull.Value : txtModelo.Text.Trim()),
                new SqlParameter("@Falla", txtFalla.Text.Trim()),
                new SqlParameter("@FechaEntrada", dtpEntrada.Value.Date),
                new SqlParameter("@FechaSalida", dtpSalida.Checked ? (object)dtpSalida.Value.Date : DBNull.Value),
                new SqlParameter("@Estado", cmbEstado.Text.Trim()),
                new SqlParameter("@Costo", nudCosto.Value) { SqlDbType = SqlDbType.Decimal, Precision = 10, Scale = 2 }
            };

            if (incluirId)
            {
                parametros.Add(new SqlParameter("@IdEquipo", _idEquipo));
            }

            return parametros.ToArray();
        }

        private void Guardar()
        {
            if (!Validar()) return;

            const string consulta = @"
                INSERT INTO Equipos
                    (IdCliente, TipoEquipo, Marca, Modelo, Falla, FechaEntrada, FechaSalida, Estado, Costo)
                VALUES
                    (@IdCliente, @TipoEquipo, @Marca, @Modelo, @Falla, @FechaEntrada, @FechaSalida, @Estado, @Costo);";

            try
            {
                ConexionDB.Ejecutar(consulta, ConstruirParametros(false));
                MessageBox.Show("Equipo guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEquipos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el equipo.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Modificar()
        {
            if (_idEquipo == 0)
            {
                MessageBox.Show("Seleccione un equipo para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Validar()) return;

            const string consulta = @"
                UPDATE Equipos SET
                    IdCliente = @IdCliente,
                    TipoEquipo = @TipoEquipo,
                    Marca = @Marca,
                    Modelo = @Modelo,
                    Falla = @Falla,
                    FechaEntrada = @FechaEntrada,
                    FechaSalida = @FechaSalida,
                    Estado = @Estado,
                    Costo = @Costo
                WHERE IdEquipo = @IdEquipo;";

            try
            {
                int filas = ConexionDB.Ejecutar(consulta, ConstruirParametros(true));
                if (filas == 0)
                {
                    MessageBox.Show("No se encontró el equipo a modificar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Equipo modificado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEquipos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modificar el equipo.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Borrar()
        {
            if (_idEquipo == 0)
            {
                MessageBox.Show("Seleccione un equipo para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar este equipo?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            const string consulta = "DELETE FROM Equipos WHERE IdEquipo = @IdEquipo;";

            try
            {
                int filas = ConexionDB.Ejecutar(consulta, new SqlParameter("@IdEquipo", _idEquipo));
                if (filas == 0)
                {
                    MessageBox.Show("No se encontró el equipo a eliminar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Equipo eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEquipos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar el equipo.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            _idEquipo = 0;

            if (cmbDueno.Items.Count > 0) cmbDueno.SelectedIndex = -1;
            if (cmbTipoEquipo.Items.Count > 0) cmbTipoEquipo.SelectedIndex = -1;
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;

            txtMarca.Clear();
            txtModelo.Clear();
            txtFalla.Clear();

            nudCosto.Value = 0;
            dtpEntrada.Value = DateTime.Today;
            dtpSalida.Value = DateTime.Today;
            dtpSalida.Checked = false;

            dgvEquipos.ClearSelection();
            cmbDueno.Focus();
        }

        private void SeleccionarOpcion(ComboBox combo, string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                combo.SelectedIndex = -1;
                return;
            }

            int idx = combo.FindStringExact(valor);
            if (idx >= 0)
            {
                combo.SelectedIndex = idx;
            }
            else
            {
                combo.Items.Add(valor);
                combo.SelectedItem = valor;
            }
        }

        private void dgvEquipos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvEquipos.Rows[e.RowIndex].IsNewRow) return;

            DataGridViewRow fila = dgvEquipos.Rows[e.RowIndex];
            if (!(fila.DataBoundItem is DataRowView datos)) return;

            _idEquipo = Convert.ToInt32(datos["IdEquipo"]);

            // Seleccionar dueño por IdCliente
            if (datos["IdCliente"] != DBNull.Value)
            {
                cmbDueno.SelectedValue = Convert.ToInt32(datos["IdCliente"]);
            }

            SeleccionarOpcion(cmbTipoEquipo, datos["TipoEquipo"] == DBNull.Value ? "" : datos["TipoEquipo"].ToString());
            txtMarca.Text = datos["Marca"] == DBNull.Value ? "" : datos["Marca"].ToString();
            txtModelo.Text = datos["Modelo"] == DBNull.Value ? "" : datos["Modelo"].ToString();
            txtFalla.Text = datos["Falla"] == DBNull.Value ? "" : datos["Falla"].ToString();
            SeleccionarOpcion(cmbEstado, datos["Estado"] == DBNull.Value ? "" : datos["Estado"].ToString());

            dtpEntrada.Value = datos["FechaEntrada"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(datos["FechaEntrada"]);

            if (datos["FechaSalida"] == DBNull.Value)
            {
                dtpSalida.Value = DateTime.Today;
                dtpSalida.Checked = false;
            }
            else
            {
                dtpSalida.Value = Convert.ToDateTime(datos["FechaSalida"]);
                dtpSalida.Checked = true;
            }

            nudCosto.Value = datos["Costo"] == DBNull.Value ? 0 : Convert.ToDecimal(datos["Costo"]);
        }

        private void btnGuardar_Click(object sender, EventArgs e) { Guardar(); }
        private void btnModificar_Click(object sender, EventArgs e) { Modificar(); }
        private void btnBorrar_Click(object sender, EventArgs e) { Borrar(); }
        private void btnLimpiar_Click(object sender, EventArgs e) { Limpiar(); }
        private void btnSalir_Click(object sender, EventArgs e) { Close(); }

        private void btnRefrescarClientes_Click(object sender, EventArgs e)
        {
            var seleccionado = cmbDueno.SelectedValue;
            CargarClientes();
            if (seleccionado != null)
            {
                try { cmbDueno.SelectedValue = seleccionado; } catch { cmbDueno.SelectedIndex = -1; }
            }
        }
    }
}

