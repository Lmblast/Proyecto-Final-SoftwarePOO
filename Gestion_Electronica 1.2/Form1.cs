using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gestion_Electronica_1._1
{
    public partial class Form1 : Form
    {
        private int _idCliente = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarClientes();
            Limpiar();
        }

        private void ConfigurarGrid()
        {
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.ReadOnly = true;
            dgvClientes.MultiSelect = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.RowHeadersVisible = false;
        }

        private void CargarClientes(string filtro = "")
        {
            const string consultaBase = "SELECT IdCliente, Nombre, Apellido, Telefono, Direccion FROM Clientes";
            DataTable datos;

            if (string.IsNullOrWhiteSpace(filtro))
            {
                datos = ConexionDB.ConsultaDB(consultaBase + " ORDER BY IdCliente DESC;");
            }
            else
            {
                const string consultaFiltrada = consultaBase + @"
                    WHERE Nombre LIKE @filtro
                       OR Apellido LIKE @filtro
                       OR Telefono LIKE @filtro
                       OR Direccion LIKE @filtro
                    ORDER BY IdCliente DESC;";
                datos = ConexionDB.ConsultaDB(consultaFiltrada,
                    new SqlParameter("@filtro", "%" + filtro.Trim() + "%"));
            }

            dgvClientes.DataSource = datos;

            if (dgvClientes.Columns.Contains("IdCliente"))
            {
                dgvClientes.Columns["IdCliente"].HeaderText = "ID";
                dgvClientes.Columns["IdCliente"].FillWeight = 40;
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtBuscar.Clear();

            _idCliente = 0;
            dgvClientes.ClearSelection();

            txtNombre.Focus();
        }

        private bool ValidarCliente()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del cliente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Ingrese el apellido del cliente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return false;
            }

            return true;
        }

        private void Guardar()
        {
            if (!ValidarCliente()) return;

            const string consulta = @"
                INSERT INTO Clientes (Nombre, Apellido, Telefono, Direccion)
                VALUES (@Nombre, @Apellido, @Telefono, @Direccion);";

            try
            {
                ConexionDB.Ejecutar(consulta,
                    new SqlParameter("@Nombre", txtNombre.Text.Trim()),
                    new SqlParameter("@Apellido", txtApellido.Text.Trim()),
                    new SqlParameter("@Telefono", string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim()),
                    new SqlParameter("@Direccion", string.IsNullOrWhiteSpace(txtDireccion.Text) ? (object)DBNull.Value : txtDireccion.Text.Trim()));

                MessageBox.Show("Cliente guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el cliente.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Modificar()
        {
            if (_idCliente == 0)
            {
                MessageBox.Show("Seleccione un cliente para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCliente()) return;

            const string consulta = @"
                UPDATE Clientes
                SET Nombre = @Nombre,
                    Apellido = @Apellido,
                    Telefono = @Telefono,
                    Direccion = @Direccion
                WHERE IdCliente = @IdCliente;";

            try
            {
                int filas = ConexionDB.Ejecutar(consulta,
                    new SqlParameter("@Nombre", txtNombre.Text.Trim()),
                    new SqlParameter("@Apellido", txtApellido.Text.Trim()),
                    new SqlParameter("@Telefono", string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim()),
                    new SqlParameter("@Direccion", string.IsNullOrWhiteSpace(txtDireccion.Text) ? (object)DBNull.Value : txtDireccion.Text.Trim()),
                    new SqlParameter("@IdCliente", _idCliente));

                if (filas == 0)
                {
                    MessageBox.Show("No se encontró el cliente a modificar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cliente modificado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modificar el cliente.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Borrar()
        {
            if (_idCliente == 0)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar este cliente?\n\nNota: si el cliente tiene equipos asociados, la eliminación puede fallar.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            const string consulta = "DELETE FROM Clientes WHERE IdCliente = @IdCliente;";

            try
            {
                int filas = ConexionDB.Ejecutar(consulta,
                    new SqlParameter("@IdCliente", _idCliente));

                if (filas == 0)
                {
                    MessageBox.Show("No se encontró el cliente a eliminar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cliente eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();
                Limpiar();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "No se puede eliminar el cliente porque tiene equipos registrados.\n\nElimine primero los equipos asociados o reasígnelos.",
                    "No se puede eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar el cliente.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Modificar();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            Borrar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEquipos_Click(object sender, EventArgs e)
        {
            using (var form2 = new Form2())
            {
                form2.ShowDialog(this);
            }
            CargarClientes(txtBuscar.Text);
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvClientes.Rows[e.RowIndex].IsNewRow) return;

            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            if (fila.DataBoundItem is DataRowView datos)
            {
                _idCliente = Convert.ToInt32(datos["IdCliente"]);
                txtNombre.Text = datos["Nombre"].ToString();
                txtApellido.Text = datos["Apellido"].ToString();
                txtTelefono.Text = datos["Telefono"] == DBNull.Value ? "" : datos["Telefono"].ToString();
                txtDireccion.Text = datos["Direccion"] == DBNull.Value ? "" : datos["Direccion"].ToString();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarClientes(txtBuscar.Text);
        }
    }
}


