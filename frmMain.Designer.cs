namespace pryMetereologia
{
    partial class frmMain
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
            TreeNode treeNode1 = new TreeNode("Capital");
            TreeNode treeNode2 = new TreeNode("Carlos Paz");
            TreeNode treeNode3 = new TreeNode("San Francisco");
            TreeNode treeNode4 = new TreeNode("Rio Cuarto");
            TreeNode treeNode5 = new TreeNode("Córdoba", new TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode4 });
            TreeNode treeNode6 = new TreeNode("Capital");
            TreeNode treeNode7 = new TreeNode("Monteros");
            TreeNode treeNode8 = new TreeNode("Aguilares");
            TreeNode treeNode9 = new TreeNode("Tafí del Valle");
            TreeNode treeNode10 = new TreeNode("Tucumán", new TreeNode[] { treeNode6, treeNode7, treeNode8, treeNode9 });
            TreeNode treeNode11 = new TreeNode("Salta");
            TreeNode treeNode12 = new TreeNode("La Pampa");
            TreeNode treeNode13 = new TreeNode("Mendoza");
            TreeNode treeNode14 = new TreeNode("PROVINCIAS", new TreeNode[] { treeNode5, treeNode10, treeNode11, treeNode12, treeNode13 });
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            dtpFecha = new ReaLTaiizor.Controls.PoisonDateTime();
            lblUbicaciones = new ReaLTaiizor.Controls.FoxLabel();
            trvProvincias = new ReaLTaiizor.Controls.ForeverTreeView();
            lblTemperaturas = new ReaLTaiizor.Controls.FoxLabel();
            dgvTemp = new ReaLTaiizor.Controls.PoisonDataGridView();
            minima = new DataGridViewTextBoxColumn();
            maxima = new DataGridViewTextBoxColumn();
            stsSeleccionado = new ReaLTaiizor.Controls.ForeverStatusBar();
            lblDate = new ReaLTaiizor.Controls.FoxLabel();
            ((System.ComponentModel.ISupportInitialize)dgvTemp).BeginInit();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.FontSize = ReaLTaiizor.Extension.Poison.PoisonDateTimeSize.Medium;
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(93, 14);
            dtpFecha.MinimumSize = new Size(0, 30);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(140, 30);
            dtpFecha.TabIndex = 19;
            // 
            // lblUbicaciones
            // 
            lblUbicaciones.BackColor = Color.Transparent;
            lblUbicaciones.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUbicaciones.ForeColor = Color.FromArgb(76, 88, 100);
            lblUbicaciones.Location = new Point(12, 72);
            lblUbicaciones.Name = "lblUbicaciones";
            lblUbicaciones.Size = new Size(107, 19);
            lblUbicaciones.TabIndex = 20;
            lblUbicaciones.Text = "Ubicaciones";
            // 
            // trvProvincias
            // 
            trvProvincias.BackColor = Color.LightGray;
            trvProvincias.Font = new Font("Segoe UI", 8F);
            trvProvincias.ForeColor = Color.Black;
            trvProvincias.LineColor = Color.FromArgb(25, 27, 29);
            trvProvincias.Location = new Point(12, 97);
            trvProvincias.Name = "trvProvincias";
            treeNode1.Name = "capitalCordoba";
            treeNode1.Text = "Capital";
            treeNode2.Name = "carlosPaz";
            treeNode2.Text = "Carlos Paz";
            treeNode3.Name = "sanFrancisco";
            treeNode3.Text = "San Francisco";
            treeNode4.Name = "rioCuarto";
            treeNode4.Text = "Rio Cuarto";
            treeNode5.Name = "cordoba";
            treeNode5.Text = "Córdoba";
            treeNode6.Name = "capitalTucuman";
            treeNode6.Text = "Capital";
            treeNode7.Name = "monteros";
            treeNode7.Text = "Monteros";
            treeNode8.Name = "aguilares";
            treeNode8.Text = "Aguilares";
            treeNode9.Name = "tafiDelValle";
            treeNode9.Text = "Tafí del Valle";
            treeNode10.Name = "tucuman";
            treeNode10.Text = "Tucumán";
            treeNode11.Name = "salta";
            treeNode11.Text = "Salta";
            treeNode12.Name = "laPampa";
            treeNode12.Text = "La Pampa";
            treeNode13.Name = "mendoza";
            treeNode13.Text = "Mendoza";
            treeNode14.Name = "provincias";
            treeNode14.Text = "PROVINCIAS";
            trvProvincias.Nodes.AddRange(new TreeNode[] { treeNode14 });
            trvProvincias.Size = new Size(221, 244);
            trvProvincias.TabIndex = 21;
            // 
            // lblTemperaturas
            // 
            lblTemperaturas.BackColor = Color.Transparent;
            lblTemperaturas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTemperaturas.ForeColor = Color.FromArgb(76, 88, 100);
            lblTemperaturas.Location = new Point(272, 72);
            lblTemperaturas.Name = "lblTemperaturas";
            lblTemperaturas.Size = new Size(120, 19);
            lblTemperaturas.TabIndex = 22;
            lblTemperaturas.Text = "Temperaturas";
            // 
            // dgvTemp
            // 
            dgvTemp.AllowUserToResizeRows = false;
            dgvTemp.BackgroundColor = Color.LightGray;
            dgvTemp.BorderStyle = BorderStyle.None;
            dgvTemp.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvTemp.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTemp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTemp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTemp.Columns.AddRange(new DataGridViewColumn[] { minima, maxima });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(136, 136, 136);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTemp.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTemp.EnableHeadersVisualStyles = false;
            dgvTemp.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dgvTemp.GridColor = Color.FromArgb(255, 255, 255);
            dgvTemp.Location = new Point(272, 97);
            dgvTemp.Name = "dgvTemp";
            dgvTemp.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvTemp.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvTemp.RowHeadersWidth = 51;
            dgvTemp.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvTemp.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTemp.Size = new Size(293, 148);
            dgvTemp.TabIndex = 23;
            // 
            // minima
            // 
            minima.HeaderText = "Temp. Miníma";
            minima.MinimumWidth = 6;
            minima.Name = "minima";
            minima.Width = 120;
            // 
            // maxima
            // 
            maxima.HeaderText = "Temp. Máxima";
            maxima.MinimumWidth = 6;
            maxima.Name = "maxima";
            maxima.Width = 120;
            // 
            // stsSeleccionado
            // 
            stsSeleccionado.BaseColor = Color.FromArgb(45, 47, 49);
            stsSeleccionado.Dock = DockStyle.Bottom;
            stsSeleccionado.Font = new Font("Segoe UI", 8F);
            stsSeleccionado.ForeColor = Color.White;
            stsSeleccionado.Location = new Point(0, 436);
            stsSeleccionado.Name = "stsSeleccionado";
            stsSeleccionado.RectColor = Color.DeepSkyBlue;
            stsSeleccionado.ShowTimeDate = false;
            stsSeleccionado.Size = new Size(576, 23);
            stsSeleccionado.TabIndex = 24;
            stsSeleccionado.Text = "Seleccionado:";
            stsSeleccionado.TextColor = Color.White;
            stsSeleccionado.TimeColor = Color.White;
            stsSeleccionado.TimeFormat = "dd.MM.yyyy - HH:mm:ss";
            // 
            // lblDate
            // 
            lblDate.BackColor = Color.Transparent;
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(76, 88, 100);
            lblDate.Location = new Point(12, 19);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(75, 19);
            lblDate.TabIndex = 25;
            lblDate.Text = "Fecha:";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(576, 459);
            Controls.Add(lblDate);
            Controls.Add(stsSeleccionado);
            Controls.Add(dgvTemp);
            Controls.Add(lblTemperaturas);
            Controls.Add(trvProvincias);
            Controls.Add(lblUbicaciones);
            Controls.Add(dtpFecha);
            Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Metereología";
            ((System.ComponentModel.ISupportInitialize)dgvTemp).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.MaterialLabel lblFecha;
        private ReaLTaiizor.Controls.PoisonDateTime dtpFecha;
        private ReaLTaiizor.Controls.FoxLabel lblUbicaciones;
        private ReaLTaiizor.Controls.ForeverTreeView trvProvincias;
        private ReaLTaiizor.Controls.FoxLabel lblTemperaturas;
        private ReaLTaiizor.Controls.PoisonDataGridView dgvTemp;
        private DataGridViewTextBoxColumn minima;
        private DataGridViewTextBoxColumn maxima;
        private ReaLTaiizor.Controls.ForeverStatusBar stsSeleccionado;
        private ReaLTaiizor.Controls.FoxLabel lblDate;
    }
}
