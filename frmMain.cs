namespace pryMetereologia
{
    public partial class frmMain : Form
    {
        // Conexion a la db de forma global en el archivo.
        clsConexion dbConnection = new clsConexion();
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            dbConnection.ConnectDb();
            dbConnection.fillTreeData(trvProvincias);
        }

        private void trvProvincias_AfterSelect_1(object sender, TreeViewEventArgs e)
        {
            dbConnection.fillDgv(dtpFecha, dgvTemp, trvProvincias.SelectedNode);
            dbConnection.updateStatusTrip(stsSeleccionado, trvProvincias.SelectedNode);
        }
    }
}
