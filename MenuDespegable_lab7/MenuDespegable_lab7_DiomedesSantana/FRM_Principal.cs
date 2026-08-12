namespace MenuDespegable_lab7
{
    public partial class FRM_Principal : Form
    {
        public FRM_Principal()
        {
            InitializeComponent();
        }

        private void agregarNuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_AgregarNuevo frmAN = new FRM_AgregarNuevo();
            frmAN.Show();
        }

        private void modificaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_Modificacion frmM = new FRM_Modificacion();
            frmM.Show();
        }

        private void eliminaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_Eliminacion frmEli = new FRM_Eliminacion();
            frmEli.Show();
        }

        private void personalToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void listarRegistrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_ListarRegistros frmLR = new FRM_ListarRegistros();
            frmLR.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_Principal_Load(object sender, EventArgs e)
        {

        }
    }
}
