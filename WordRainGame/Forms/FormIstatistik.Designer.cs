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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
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
            chartArea5.Name = "ChartArea1";
            chartPuanGelisimi.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            chartPuanGelisimi.Legends.Add(legend5);
            chartPuanGelisimi.Location = new Point(12, 12);
            chartPuanGelisimi.Name = "chartPuanGelisimi";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            chartPuanGelisimi.Series.Add(series5);
            chartPuanGelisimi.Size = new Size(480, 260);
            chartPuanGelisimi.TabIndex = 0;
            chartPuanGelisimi.Text = "chart1";
            // 
            // chartSeviyeDagilim
            // 
            chartArea6.Name = "ChartArea1";
            chartSeviyeDagilim.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            chartSeviyeDagilim.Legends.Add(legend6);
            chartSeviyeDagilim.Location = new Point(572, 12);
            chartSeviyeDagilim.Name = "chartSeviyeDagilim";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            chartSeviyeDagilim.Series.Add(series6);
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
            btnRaporIndir.Click += btnRaporIndir_Click;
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
            Load += FormIstatistik_Load;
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