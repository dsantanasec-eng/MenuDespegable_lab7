namespace MenuDespegable_lab7
{
    partial class FRM_ListarRegistros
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
            cmdMostrar = new Button();
            lstRegistros = new ListBox();
            cmdSalir = new Button();
            SuspendLayout();
            // 
            // cmdMostrar
            // 
            cmdMostrar.Location = new Point(30, 30);
            cmdMostrar.Name = "cmdMostrar";
            cmdMostrar.Size = new Size(180, 35);
            cmdMostrar.TabIndex = 0;
            cmdMostrar.Text = "Mostrar Registros";
            cmdMostrar.UseVisualStyleBackColor = true;
            // 
            // lstRegistros
            // 
            lstRegistros.FormattingEnabled = true;
            lstRegistros.Location = new Point(30, 80);
            lstRegistros.Name = "lstRegistros";
            lstRegistros.Size = new Size(430, 264);
            lstRegistros.TabIndex = 1;
            // 
            // cmdSalir
            // 
            cmdSalir.Location = new Point(360, 360);
            cmdSalir.Name = "cmdSalir";
            cmdSalir.Size = new Size(100, 35);
            cmdSalir.TabIndex = 2;
            cmdSalir.Text = "Salir";
            cmdSalir.UseVisualStyleBackColor = true;
            cmdSalir.Click += cmdSalir_Click;
            // 
            // FRM_ListarRegistros
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 420);
            ControlBox = false;
            Controls.Add(cmdMostrar);
            Controls.Add(lstRegistros);
            Controls.Add(cmdSalir);
            Name = "FRM_ListarRegistros";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frm_Listar_Registros";
            ResumeLayout(false);
        }

        #endregion

        private Button cmdMostrar;
        private ListBox lstRegistros;
        private Button cmdSalir;
    }
}