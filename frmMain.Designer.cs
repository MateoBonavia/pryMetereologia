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
            TreeNode treeNode29 = new TreeNode("Capital");
            TreeNode treeNode30 = new TreeNode("Carlos Paz");
            TreeNode treeNode31 = new TreeNode("San Francisco");
            TreeNode treeNode32 = new TreeNode("Rio Cuarto");
            TreeNode treeNode33 = new TreeNode("Córdoba", new TreeNode[] { treeNode29, treeNode30, treeNode31, treeNode32 });
            TreeNode treeNode34 = new TreeNode("Capital");
            TreeNode treeNode35 = new TreeNode("Monteros");
            TreeNode treeNode36 = new TreeNode("Aguilares");
            TreeNode treeNode37 = new TreeNode("Tafí del Valle");
            TreeNode treeNode38 = new TreeNode("Tucumán", new TreeNode[] { treeNode34, treeNode35, treeNode36, treeNode37 });
            TreeNode treeNode39 = new TreeNode("Salta");
            TreeNode treeNode40 = new TreeNode("La Pampa");
            TreeNode treeNode41 = new TreeNode("Mendoza");
            TreeNode treeNode42 = new TreeNode("PROVINCIAS", new TreeNode[] { treeNode33, treeNode38, treeNode39, treeNode40, treeNode41 });
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            dtpFecha = new ReaLTaiizor.Controls.PoisonDateTime();
            lblUbicaciones = new ReaLTaiizor.Controls.FoxLabel();
            trvProvincias = new ReaLTaiizor.Controls.ForeverTreeView();
            lblTemperaturas = new ReaLTaiizor.Controls.FoxLabel();
            poisonDataGridView1 = new ReaLTaiizor.Controls.PoisonDataGridView();
            minima = new DataGridViewTextBoxColumn();
            maxima = new DataGridViewTextBoxColumn();
            stsSeleccionado = new ReaLTaiizor.Controls.ForeverStatusBar();
            ((System.ComponentModel.ISupportInitialize)poisonDataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.FontSize = ReaLTaiizor.Extension.Poison.PoisonDateTimeSize.Medium;
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(78, 18);
            dtpFecha.MinimumSize = new Size(0, 29);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(140, 29);
            dtpFecha.TabIndex = 19;
            // 
            // lblUbicaciones
            // 
            lblUbicaciones.BackColor = Color.Transparent;
            lblUbicaciones.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUbicaciones.ForeColor = Color.FromArgb(76, 88, 100);
            lblUbicaciones.Location = new Point(12, 72);
            lblUbicaciones.Name = "lblUbicaciones";
            lblUbicaciones.Size = new Size(88, 19);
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
            treeNode29.Name = "capitalCordoba";
            treeNode29.Text = "Capital";
            treeNode30.Name = "carlosPaz";
            treeNode30.Text = "Carlos Paz";
            treeNode31.Name = "sanFrancisco";
            treeNode31.Text = "San Francisco";
            treeNode32.Name = "rioCuarto";
            treeNode32.Text = "Rio Cuarto";
            treeNode33.Name = "cordoba";
            treeNode33.Text = "Córdoba";
            treeNode34.Name = "capitalTucuman";
            treeNode34.Text = "Capital";
            treeNode35.Name = "monteros";
            treeNode35.Text = "Monteros";
            treeNode36.Name = "aguilares";
            treeNode36.Text = "Aguilares";
            treeNode37.Name = "tafiDelValle";
            treeNode37.Text = "Tafí del Valle";
            treeNode38.Name = "tucuman";
            treeNode38.Text = "Tucumán";
            treeNode39.Name = "salta";
            treeNode39.Text = "Salta";
            treeNode40.Name = "laPampa";
            treeNode40.Text = "La Pampa";
            treeNode41.Name = "mendoza";
            treeNode41.Text = "Mendoza";
            treeNode42.Name = "provincias";
            treeNode42.Text = "PROVINCIAS";
            trvProvincias.Nodes.AddRange(new TreeNode[] { treeNode42 });
            trvProvincias.Size = new Size(206, 244);
            trvProvincias.TabIndex = 21;
            // 
            // lblTemperaturas
            // 
            lblTemperaturas.BackColor = Color.Transparent;
            lblTemperaturas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTemperaturas.ForeColor = Color.FromArgb(76, 88, 100);
            lblTemperaturas.Location = new Point(267, 72);
            lblTemperaturas.Name = "lblTemperaturas";
            lblTemperaturas.Size = new Size(100, 19);
            lblTemperaturas.TabIndex = 22;
            lblTemperaturas.Text = "Temperaturas";
            // 
            // poisonDataGridView1
            // 
            poisonDataGridView1.AllowUserToResizeRows = false;
            poisonDataGridView1.BackgroundColor = Color.LightGray;
            poisonDataGridView1.BorderStyle = BorderStyle.None;
            poisonDataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            poisonDataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            poisonDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            poisonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            poisonDataGridView1.Columns.AddRange(new DataGridViewColumn[] { minima, maxima });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(136, 136, 136);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            poisonDataGridView1.DefaultCellStyle = dataGridViewCellStyle8;
            poisonDataGridView1.EnableHeadersVisualStyles = false;
            poisonDataGridView1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            poisonDataGridView1.GridColor = Color.FromArgb(255, 255, 255);
            poisonDataGridView1.Location = new Point(267, 97);
            poisonDataGridView1.Name = "poisonDataGridView1";
            poisonDataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            poisonDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            poisonDataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            poisonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            poisonDataGridView1.Size = new Size(282, 121);
            poisonDataGridView1.TabIndex = 23;
            // 
            // minima
            // 
            minima.HeaderText = "Temp. Miníma";
            minima.Name = "minima";
            minima.Width = 120;
            // 
            // maxima
            // 
            maxima.HeaderText = "Temp. Máxima";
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
            stsSeleccionado.Size = new Size(563, 23);
            stsSeleccionado.TabIndex = 24;
            stsSeleccionado.Text = "Seleccionado:";
            stsSeleccionado.TextColor = Color.White;
            stsSeleccionado.TimeColor = Color.White;
            stsSeleccionado.TimeFormat = "dd.MM.yyyy - HH:mm:ss";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(563, 459);
            Controls.Add(stsSeleccionado);
            Controls.Add(poisonDataGridView1);
            Controls.Add(lblTemperaturas);
            Controls.Add(trvProvincias);
            Controls.Add(lblUbicaciones);
            Controls.Add(dtpFecha);
            Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Metereología";
            ((System.ComponentModel.ISupportInitialize)poisonDataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ReaLTaiizor.Controls.MaterialLabel lblFecha;
        private ReaLTaiizor.Controls.PoisonDateTime dtpFecha;
        private ReaLTaiizor.Controls.FoxLabel lblUbicaciones;
        private ReaLTaiizor.Controls.ForeverTreeView trvProvincias;
        private ReaLTaiizor.Controls.FoxLabel lblTemperaturas;
        private ReaLTaiizor.Controls.PoisonDataGridView poisonDataGridView1;
        private DataGridViewTextBoxColumn minima;
        private DataGridViewTextBoxColumn maxima;
        private ReaLTaiizor.Controls.ForeverStatusBar stsSeleccionado;
    }
}
