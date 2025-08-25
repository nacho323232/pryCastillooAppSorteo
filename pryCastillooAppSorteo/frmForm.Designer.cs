namespace pryCastillooAppSorteo
{
    partial class frmForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblFecha = new Label();
            lblCantidad = new Label();
            txtNombre = new TextBox();
            txtCantidad = new TextBox();
            btnRegistrar = new Button();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 13F);
            lblNombre.Location = new Point(12, 9);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(163, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del sorteo";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 13F);
            lblFecha.Location = new Point(12, 52);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(142, 25);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha del sorteo";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 13F);
            lblCantidad.Location = new Point(12, 92);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(214, 25);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad de participantes";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 13F);
            txtNombre.Location = new Point(232, 12);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 31);
            txtNombre.TabIndex = 3;
            // 
            // txtCantidad
            // 
            txtCantidad.Font = new Font("Segoe UI", 13F);
            txtCantidad.Location = new Point(232, 92);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(200, 31);
            txtCantidad.TabIndex = 5;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 13F);
            btnRegistrar.Location = new Point(232, 156);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(110, 36);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(232, 54);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // frmForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(466, 224);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCantidad);
            Controls.Add(txtNombre);
            Controls.Add(lblCantidad);
            Controls.Add(lblFecha);
            Controls.Add(lblNombre);
            Name = "frmForm";
            Text = "AppSorteo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblFecha;
        private Label lblCantidad;
        private TextBox txtNombre;
        private TextBox txtCantidad;
        private Button btnRegistrar;
        private DateTimePicker dateTimePicker1;
    }
}