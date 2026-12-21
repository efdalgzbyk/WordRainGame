namespace WordRainGame.Forms
{
    partial class FormIstatistik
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            chartPuanGelisimi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartSeviyeDagilim = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dgvGecmis = new DataGridView();
            btnRaporIndir = new Button();
            ((System.ComponentModel.ISupportInitialize)chartPuanGelisimi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartSeviyeDagilim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            SuspendLayout();
            // 
            // chartPuanGelisimi
            // 
            chartArea1.Name = "ChartArea1";
            chartPuanGelisimi.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartPuanGelisimi.Legends.Add(legend1);
            chartPuanGelisimi.Location = new Point(12, 12);
            chartPuanGelisimi.Name = "chartPuanGelisimi";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartPuanGelisimi.Series.Add(series1);
            chartPuanGelisimi.Size = new Size(480, 260);
            chartPuanGelisimi.TabIndex = 0;
            chartPuanGelisimi.Text = "chart1";
            // 
            // chartSeviyeDagilim
            // 
            chartArea2.Name = "ChartArea1";
            chartSeviyeDagilim.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartSeviyeDagilim.Legends.Add(legend2);
            chartSeviyeDagilim.Location = new Point(572, 12);
            chartSeviyeDagilim.Name = "chartSeviyeDagilim";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartSeviyeDagilim.Series.Add(series2);
            chartSeviyeDagilim.Size = new Size(300, 300);
            chartSeviyeDagilim.TabIndex = 1;
            chartSeviyeDagilim.Text = "chart1";
            // 
            // dgvGecmis
            // 
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Location = new Point(12, 379);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.Size = new Size(860, 150);
            dgvGecmis.TabIndex = 2;
            // 
            // btnRaporIndir
            // 
            btnRaporIndir.Location = new Point(359, 350);
            btnRaporIndir.Name = "btnRaporIndir";
            btnRaporIndir.Size = new Size(173, 23);
            btnRaporIndir.TabIndex = 3;
            btnRaporIndir.Text = "Skorları Dışa Aktar (.csv/.txt)";
            btnRaporIndir.UseVisualStyleBackColor = true;
            // 
            // FormIstatistik
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 46);
            ClientSize = new Size(884, 541);
            Controls.Add(btnRaporIndir);
            Controls.Add(dgvGecmis);
            Controls.Add(chartSeviyeDagilim);
            Controls.Add(chartPuanGelisimi);
            Name = "FormIstatistik";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Word Rain - İstatistikler";
            ((System.ComponentModel.ISupportInitialize)chartPuanGelisimi).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartSeviyeDagilim).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartPuanGelisimi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSeviyeDagilim;
        private DataGridView dgvGecmis;
        private Button btnRaporIndir;
    }
}