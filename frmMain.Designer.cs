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
            lblDate = new ReaLTaiizor.Controls.FoxLabel();
            stsSeleccionado = new ReaLTaiizor.Controls.CrownStatusStrip();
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
            trvProvincias.Size = new Size(221, 244);
            trvProvincias.TabIndex = 21;
            trvProvincias.AfterSelect += trvProvincias_AfterSelect_1;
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
            // stsSeleccionado
            // 
            stsSeleccionado.AutoSize = false;
            stsSeleccionado.BackColor = Color.FromArgb(60, 63, 65);
            stsSeleccionado.ForeColor = Color.FromArgb(220, 220, 220);
            stsSeleccionado.ImageScalingSize = new Size(20, 20);
            stsSeleccionado.Location = new Point(0, 429);
            stsSeleccionado.Name = "stsSeleccionado";
            stsSeleccionado.Padding = new Padding(0, 5, 0, 3);
            stsSeleccionado.Size = new Size(576, 30);
            stsSeleccionado.SizingGrip = false;
            stsSeleccionado.TabIndex = 26;
            stsSeleccionado.Text = "crownStatusStrip1";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(576, 459);
            Controls.Add(stsSeleccionado);
            Controls.Add(lblDate);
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
            Load += frmMain_Load;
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
        private ReaLTaiizor.Controls.FoxLabel lblDate;
        private ReaLTaiizor.Controls.CrownStatusStrip stsSeleccionado;
    }
}
