namespace MenuDespegable_lab7
{
    partial class FRM_Modificacion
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
            btnCancelar = new Button();
            groupBox1 = new GroupBox();
            lblId = new Label();
            txtId = new TextBox();
            cmdBuscar = new Button();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblEdad = new Label();
            txtEdad = new TextBox();
            cmdGuardar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(668, 409);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblId);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(cmdBuscar);
            groupBox1.Controls.Add(lblNombre);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(lblDireccion);
            groupBox1.Controls.Add(txtDireccion);
            groupBox1.Controls.Add(lblEdad);
            groupBox1.Controls.Add(txtEdad);
            groupBox1.Controls.Add(cmdGuardar);
            groupBox1.Location = new Point(20, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(740, 230);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // lblId
            // 
            lblId.BorderStyle = BorderStyle.Fixed3D;
            lblId.Location = new Point(30, 30);
            lblId.Name = "lblId";
            lblId.Size = new Size(90, 23);
            lblId.TabIndex = 1;
            lblId.Text = "Id:";
            // 
            // txtId
            // 
            txtId.Location = new Point(130, 27);
            txtId.Name = "txtId";
            txtId.Size = new Size(150, 27);
            txtId.TabIndex = 2;
            // 
            // cmdBuscar
            // 
            cmdBuscar.Location = new Point(300, 25);
            cmdBuscar.Name = "cmdBuscar";
            cmdBuscar.Size = new Size(90, 27);
            cmdBuscar.TabIndex = 3;
            cmdBuscar.Text = "Buscar";
            cmdBuscar.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.BorderStyle = BorderStyle.Fixed3D;
            lblNombre.Location = new Point(30, 75);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(90, 23);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(130, 72);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(400, 27);
            txtNombre.TabIndex = 5;
            // 
            // lblDireccion
            // 
            lblDireccion.BorderStyle = BorderStyle.Fixed3D;
            lblDireccion.Location = new Point(30, 118);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(90, 23);
            lblDireccion.TabIndex = 6;
            lblDireccion.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(130, 115);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(400, 27);
            txtDireccion.TabIndex = 7;
            // 
            // lblEdad
            // 
            lblEdad.BorderStyle = BorderStyle.Fixed3D;
            lblEdad.Location = new Point(30, 161);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(90, 23);
            lblEdad.TabIndex = 8;
            lblEdad.Text = "Edad:";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(130, 158);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(80, 27);
            txtEdad.TabIndex = 9;
            // 
            // cmdGuardar
            // 
            cmdGuardar.Location = new Point(130, 190);
            cmdGuardar.Name = "cmdGuardar";
            cmdGuardar.Size = new Size(90, 27);
            cmdGuardar.TabIndex = 10;
            cmdGuardar.Text = "Guardar";
            cmdGuardar.UseVisualStyleBackColor = true;
            // 
            // FRM_Modificacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(groupBox1);
            Controls.Add(btnCancelar);
            Name = "FRM_Modificacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FRM_Modificacion";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCancelar;
        private GroupBox groupBox1;
        private Label lblId;
        private TextBox txtId;
        private Button cmdBuscar;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Label lblEdad;
        private TextBox txtEdad;
        private Button cmdGuardar;
    }
}