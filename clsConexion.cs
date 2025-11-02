using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using static System.Runtime.InteropServices.JavaScript.JSType;
using ReaLTaiizor.Controls;

namespace pryMetereologia
{
    internal class clsConexion
    {
        string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=../../../db/Meteorologia.accdb";

        OleDbConnection dbConnection;

        OleDbCommand dbCommand;
        OleDbDataReader dataReader;
        public string dbName;

        public void ConnectDb()
        {
            // ----------------------------------------------------------------------------------------------------
            // ---------------------------------- METODO PARA CONECTARME A LA DB ----------------------------------
            // ----------------------------------------------------------------------------------------------------
            try
            {
                dbConnection = new OleDbConnection(connectionString);

                dbName = Path.GetFileName(dbConnection.DataSource);

                dbConnection.Open();

                //MessageBox.Show("Conectado a " + dbName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tiene un errorcito - " + ex.Message);
            }
        }

        // ----------------------------------------------------------------------------------------------------
        // ---------------------------------- METODO PARA LLENAR EL TREEVIEW ----------------------------------
        // ----------------------------------------------------------------------------------------------------
        public void fillTreeData(ForeverTreeView tree)
        {
            // --------------------------------- COMANDOS PARA CONECTARME A LA DB ---------------------------------
            dbCommand = new OleDbCommand();
            dbCommand.Connection = dbConnection;
            // Comando para traer las provincias de la db.
            dbCommand.CommandText = "SELECT IdProvincia, Nombre FROM Provincias";

            // Creo un diccionario para poder guardar los datos para el TreeView con el formato int: TreeNode (1: Buenos Aires).
            Dictionary<int, TreeNode> provincias = new Dictionary<int, TreeNode>();

            dataReader = dbCommand.ExecuteReader();

            // --------------------------------- RECORRO LAS PROVINCIAS QUE ME DEVUELVE LA DB ---------------------------------
            while (dataReader.Read())
            {
                // Me guardo el id y el nombre de la provincia que recibo de la db.
                Int32 idProv = Convert.ToInt32(dataReader["idProvincia"]);
                string nameProv = dataReader["Nombre"].ToString();

                // Creo un nuevo nodo para el TreeView con el id y el nombre.
                TreeNode node = new TreeNode(nameProv);
                node.Tag = idProv;

                // Agrego el nodo al TreeView y al diccionario provincias.
                tree.Nodes.Add(node);
                provincias.Add(idProv, node);
            }
            dataReader.Close();

            // Nuevo comando a ejecutar para traer las localidades de cada provincia.
            dbCommand.CommandText = "SELECT IdLocalidad, Nombre, IdProvincia FROM Localidades";
            dataReader = dbCommand.ExecuteReader();

            // --------------------------------- RECORRO LAS LOCALIDADES QUE ME DEVUELVE LA DB ---------------------------------
            while (dataReader.Read())
            {
                // De la provincia guardo el id, de la localidad el id y el nombre.
                int idProv = Convert.ToInt32(dataReader["IdProvincia"]);
                int idLoc = Convert.ToInt32(dataReader["IdLocalidad"]);
                string nameLoc = dataReader["Nombre"].ToString();

                if (provincias.ContainsKey(idProv))
                {
                    // Creo un nuevo nodo para el TreeView con el id y el nombre de la localidad.
                    TreeNode nodoLoc = new TreeNode(nameLoc);
                    nodoLoc.Tag = idLoc;
                    // Agrego el nodo de la localidad en la provincia correspondiente.
                    provincias[idProv].Nodes.Add(nodoLoc);
                }
            }
        }

        // ----------------------------------------------------------------------------------------------------
        // -------------------------------- LLENAR CON DATOS EL DATA GRID VIEW --------------------------------
        // ----------------------------------------------------------------------------------------------------
        public void fillDgv(PoisonDateTime selectedDate, PoisonDataGridView dgvTemps, TreeNode nodo)
        {
            try
            {
                dgvTemps.Rows.Clear();

                // Si se selecciono unicamente una provincia, no hago nada.
                if (nodo.Parent == null) return;

                DateTime date = selectedDate.Value.Date;
                string formattedDate = date.ToString("MM/dd/yyyy");

                dbCommand = new OleDbCommand();
                dbCommand.Connection = dbConnection;
                Int32 idLoc = Convert.ToInt32(nodo.Tag);
                dbCommand.CommandText = $"SELECT TempMin, TempMax FROM Temperaturas " +
                                $"WHERE IdLocalidad = {idLoc} AND Fecha = #{formattedDate}#";

                dataReader = dbCommand.ExecuteReader();

                if (dataReader.HasRows)
                {
                    while (dataReader.Read())
                    {
                        dgvTemps.Rows.Add(dataReader["TempMin"].ToString(), dataReader["TempMax"].ToString());
                    }
                }
                else
                {
                    MessageBox.Show("No se encontraron datos para la localidad y fecha seleccionadas.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar temperaturas: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------------------------------------------
        // ------------------------------ METODO PARA ACTUALIZAR EL STATUS STRIP ------------------------------
        // ----------------------------------------------------------------------------------------------------
        public void updateStatusTrip(CrownStatusStrip status, TreeNode nodo)
        {
            string prov = "";
            string loc = "";

            status.Items.Clear();

            if (nodo.Parent == null)
            {
                prov = nodo.Text;
                loc = "";
                status.Items.Add($"Provincia: {prov}");
            }
            else
            {
                prov = nodo.Parent.Text;
                loc = nodo.Text;
                status.Items.Add($"Provincia: {prov} - Localidad: {loc}");
            }
        }
    }
}
