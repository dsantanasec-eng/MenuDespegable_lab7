namespace MenuDespegable_lab7
{
    partial class FRM_AgregarNuevo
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
            button1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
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
            groupBox1.TabIndex = 0;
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
            // button1
            // 
            button1.Location = new Point(668, 409);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 11;
            button1.Text = "Cancelar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FRM_AgregarNuevo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(groupBox1);
            Controls.Add(button1);
            Name = "FRM_AgregarNuevo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FRM_AgregarNuevo";
            Load += btnCancelar_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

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
        private Button button1;
    }
}