namespace MenuDespegable_lab7
{
    partial class FRM_Principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            personalToolStripMenuItem = new ToolStripMenuItem();
            agregarNuevoToolStripMenuItem = new ToolStripMenuItem();
            modificaciónToolStripMenuItem = new ToolStripMenuItem();
            eliminaciónToolStripMenuItem = new ToolStripMenuItem();
            personalToolStripMenuItem1 = new ToolStripMenuItem();
            listarRegistrosToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            lblFirma = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackgroundImage = Properties.Resources.yue_ma_uY4eLs8gfuo_unsplash;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { personalToolStripMenuItem, listarRegistrosToolStripMenuItem, salirToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1046, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // personalToolStripMenuItem
            // 
            personalToolStripMenuItem.BackgroundImage = Properties.Resources.yue_ma_uY4eLs8gfuo_unsplash;
            personalToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { agregarNuevoToolStripMenuItem, modificaciónToolStripMenuItem, eliminaciónToolStripMenuItem, personalToolStripMenuItem1 });
            personalToolStripMenuItem.Name = "personalToolStripMenuItem";
            personalToolStripMenuItem.Size = new Size(78, 24);
            personalToolStripMenuItem.Text = "Personal";
            // 
            // agregarNuevoToolStripMenuItem
            // 
            agregarNuevoToolStripMenuItem.Name = "agregarNuevoToolStripMenuItem";
            agregarNuevoToolStripMenuItem.Size = new Size(193, 26);
            agregarNuevoToolStripMenuItem.Text = "Agregar Nuevo";
            agregarNuevoToolStripMenuItem.Click += agregarNuevoToolStripMenuItem_Click;
            // 
            // modificaciónToolStripMenuItem
            // 
            modificaciónToolStripMenuItem.Name = "modificaciónToolStripMenuItem";
            modificaciónToolStripMenuItem.Size = new Size(193, 26);
            modificaciónToolStripMenuItem.Text = "Modificación";
            modificaciónToolStripMenuItem.Click += modificaciónToolStripMenuItem_Click;
            // 
            // eliminaciónToolStripMenuItem
            // 
            eliminaciónToolStripMenuItem.Name = "eliminaciónToolStripMenuItem";
            eliminaciónToolStripMenuItem.Size = new Size(193, 26);
            eliminaciónToolStripMenuItem.Text = "Eliminación";
            eliminaciónToolStripMenuItem.Click += eliminaciónToolStripMenuItem_Click;
            // 
            // personalToolStripMenuItem1
            // 
            personalToolStripMenuItem1.Name = "personalToolStripMenuItem1";
            personalToolStripMenuItem1.Size = new Size(193, 26);
            personalToolStripMenuItem1.Text = "Personal";
            personalToolStripMenuItem1.Click += personalToolStripMenuItem1_Click;
            // 
            // listarRegistrosToolStripMenuItem
            // 
            listarRegistrosToolStripMenuItem.BackgroundImage = Properties.Resources.yue_ma_uY4eLs8gfuo_unsplash;
            listarRegistrosToolStripMenuItem.Name = "listarRegistrosToolStripMenuItem";
            listarRegistrosToolStripMenuItem.Size = new Size(123, 24);
            listarRegistrosToolStripMenuItem.Text = "Listar Registros";
            listarRegistrosToolStripMenuItem.Click += listarRegistrosToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.BackgroundImage = Properties.Resources.yue_ma_uY4eLs8gfuo_unsplash;
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(52, 24);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // lblFirma
            // 
            lblFirma.AutoSize = true;
            lblFirma.Location = new Point(0, 537);
            lblFirma.Name = "lblFirma";
            lblFirma.Size = new Size(287, 20);
            lblFirma.TabIndex = 1;
            lblFirma.Text = "Diomedes Santana - Matrícula: 2025-1178";
            lblFirma.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            // 
            // FRM_Principal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1046, 566);
            ControlBox = false;
            Controls.Add(lblFirma);
            Controls.Add(menuStrip1);
            ForeColor = Color.Black;
            MainMenuStrip = menuStrip1;
            Name = "FRM_Principal";
            RightToLeft = RightToLeft.No;
            Text = "Sistema de Personal";
            WindowState = FormWindowState.Maximized;
            Load += FRM_Principal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem personalToolStripMenuItem;
        private ToolStripMenuItem agregarNuevoToolStripMenuItem;
        private ToolStripMenuItem modificaciónToolStripMenuItem;
        private ToolStripMenuItem eliminaciónToolStripMenuItem;
        private ToolStripMenuItem listarRegistrosToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem personalToolStripMenuItem1;
        private Label lblFirma;
    }
}