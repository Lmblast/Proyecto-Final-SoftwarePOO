namespace Gestion_Electronica_1._1
{
    partial class FormInicio
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelLateral = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.lblPie = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.panelCardEquipos = new System.Windows.Forms.Panel();
            this.btnEquipos = new System.Windows.Forms.Button();
            this.lblDescEquipos = new System.Windows.Forms.Label();
            this.lblCardEquipos = new System.Windows.Forms.Label();
            this.panelCardClientes = new System.Windows.Forms.Panel();
            this.btnClientes = new System.Windows.Forms.Button();
            this.lblDescClientes = new System.Windows.Forms.Label();
            this.lblCardClientes = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.panelLateral.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.panelCardEquipos.SuspendLayout();
            this.panelCardClientes.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLateral
            // 
            this.panelLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.panelLateral.Controls.Add(this.lblSubtitulo);
            this.panelLateral.Controls.Add(this.lblTitulo);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Location = new System.Drawing.Point(0, 0);
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(280, 561);
            this.panelLateral.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(215)))), ((int)(((byte)(230)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(24, 150);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(230, 90);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Sistema de control de clientes y equipos en reparación.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 40);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(240, 110);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión\r\nElectrónica";
            // 
            // panelContenido
            // 
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.panelContenido.Controls.Add(this.lblPie);
            this.panelContenido.Controls.Add(this.btnSalir);
            this.panelContenido.Controls.Add(this.panelCardEquipos);
            this.panelContenido.Controls.Add(this.panelCardClientes);
            this.panelContenido.Controls.Add(this.lblBienvenida);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(280, 0);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Padding = new System.Windows.Forms.Padding(30);
            this.panelContenido.Size = new System.Drawing.Size(704, 561);
            this.panelContenido.TabIndex = 1;
            // 
            // lblPie
            // 
            this.lblPie.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPie.AutoSize = true;
            this.lblPie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(120)))));
            this.lblPie.Location = new System.Drawing.Point(36, 520);
            this.lblPie.Name = "lblPie";
            this.lblPie.Size = new System.Drawing.Size(330, 20);
            this.lblPie.TabIndex = 4;
            this.lblPie.Text = "Seleccione un módulo para comenzar a trabajar.";
            // 
            // btnSalir
            // 
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.BackColor = System.Drawing.Color.White;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.btnSalir.Location = new System.Drawing.Point(582, 505);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(100, 38);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // panelCardEquipos
            // 
            this.panelCardEquipos.BackColor = System.Drawing.Color.White;
            this.panelCardEquipos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardEquipos.Controls.Add(this.btnEquipos);
            this.panelCardEquipos.Controls.Add(this.lblDescEquipos);
            this.panelCardEquipos.Controls.Add(this.lblCardEquipos);
            this.panelCardEquipos.Location = new System.Drawing.Point(360, 140);
            this.panelCardEquipos.Name = "panelCardEquipos";
            this.panelCardEquipos.Size = new System.Drawing.Size(290, 220);
            this.panelCardEquipos.TabIndex = 2;
            // 
            // btnEquipos
            // 
            this.btnEquipos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnEquipos.FlatAppearance.BorderSize = 0;
            this.btnEquipos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipos.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEquipos.ForeColor = System.Drawing.Color.White;
            this.btnEquipos.Location = new System.Drawing.Point(24, 150);
            this.btnEquipos.Name = "btnEquipos";
            this.btnEquipos.Size = new System.Drawing.Size(240, 42);
            this.btnEquipos.TabIndex = 2;
            this.btnEquipos.Text = "Abrir equipos";
            this.btnEquipos.UseVisualStyleBackColor = false;
            this.btnEquipos.Click += new System.EventHandler(this.btnEquipos_Click);
            // 
            // lblDescEquipos
            // 
            this.lblDescEquipos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescEquipos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(100)))), ((int)(((byte)(110)))));
            this.lblDescEquipos.Location = new System.Drawing.Point(24, 60);
            this.lblDescEquipos.Name = "lblDescEquipos";
            this.lblDescEquipos.Size = new System.Drawing.Size(240, 70);
            this.lblDescEquipos.TabIndex = 1;
            this.lblDescEquipos.Text = "Registra equipos, controla su estado, fechas y costos de reparación.";
            // 
            // lblCardEquipos
            // 
            this.lblCardEquipos.AutoSize = true;
            this.lblCardEquipos.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardEquipos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(75)))));
            this.lblCardEquipos.Location = new System.Drawing.Point(20, 18);
            this.lblCardEquipos.Name = "lblCardEquipos";
            this.lblCardEquipos.Size = new System.Drawing.Size(120, 38);
            this.lblCardEquipos.TabIndex = 0;
            this.lblCardEquipos.Text = "Equipos";
            // 
            // panelCardClientes
            // 
            this.panelCardClientes.BackColor = System.Drawing.Color.White;
            this.panelCardClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardClientes.Controls.Add(this.btnClientes);
            this.panelCardClientes.Controls.Add(this.lblDescClientes);
            this.panelCardClientes.Controls.Add(this.lblCardClientes);
            this.panelCardClientes.Location = new System.Drawing.Point(40, 140);
            this.panelCardClientes.Name = "panelCardClientes";
            this.panelCardClientes.Size = new System.Drawing.Size(290, 220);
            this.panelCardClientes.TabIndex = 1;
            // 
            // btnClientes
            // 
            this.btnClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnClientes.FlatAppearance.BorderSize = 0;
            this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClientes.ForeColor = System.Drawing.Color.White;
            this.btnClientes.Location = new System.Drawing.Point(24, 150);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(240, 42);
            this.btnClientes.TabIndex = 2;
            this.btnClientes.Text = "Abrir clientes";
            this.btnClientes.UseVisualStyleBackColor = false;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // lblDescClientes
            // 
            this.lblDescClientes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(100)))), ((int)(((byte)(110)))));
            this.lblDescClientes.Location = new System.Drawing.Point(24, 60);
            this.lblDescClientes.Name = "lblDescClientes";
            this.lblDescClientes.Size = new System.Drawing.Size(240, 70);
            this.lblDescClientes.TabIndex = 1;
            this.lblDescClientes.Text = "Registra, busca y administra los datos de los clientes del taller.";
            // 
            // lblCardClientes
            // 
            this.lblCardClientes.AutoSize = true;
            this.lblCardClientes.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardClientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(75)))));
            this.lblCardClientes.Location = new System.Drawing.Point(20, 18);
            this.lblCardClientes.Name = "lblCardClientes";
            this.lblCardClientes.Size = new System.Drawing.Size(120, 38);
            this.lblCardClientes.TabIndex = 0;
            this.lblCardClientes.Text = "Clientes";
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.lblBienvenida.Location = new System.Drawing.Point(36, 40);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(218, 50);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Bienvenido";
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelLateral);
            this.MinimumSize = new System.Drawing.Size(940, 560);
            this.Name = "FormInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión Electrónica - Inicio";
            this.panelLateral.ResumeLayout(false);
            this.panelContenido.ResumeLayout(false);
            this.panelContenido.PerformLayout();
            this.panelCardEquipos.ResumeLayout(false);
            this.panelCardEquipos.PerformLayout();
            this.panelCardClientes.ResumeLayout(false);
            this.panelCardClientes.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Panel panelCardClientes;
        private System.Windows.Forms.Label lblCardClientes;
        private System.Windows.Forms.Label lblDescClientes;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Panel panelCardEquipos;
        private System.Windows.Forms.Button btnEquipos;
        private System.Windows.Forms.Label lblDescEquipos;
        private System.Windows.Forms.Label lblCardEquipos;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblPie;
    }
}
