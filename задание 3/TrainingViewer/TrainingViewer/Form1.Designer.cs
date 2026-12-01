namespace TrainingViewer
{
    partial class Form1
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

        private void InitializeComponent()
        {
            this.dgvWorkouts = new System.Windows.Forms.DataGridView();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.lblActivityText = new System.Windows.Forms.Label();
            this.lblDateTimeText = new System.Windows.Forms.Label();
            this.lblDistanceText = new System.Windows.Forms.Label();
            this.lblDurationText = new System.Windows.Forms.Label();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.btnSaveToDb = new System.Windows.Forms.Button();
            this.cmbWorkouts = new System.Windows.Forms.ComboBox();
            this.btnLoadFromDb = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.dgvAltitude = new System.Windows.Forms.DataGridView();
            this.lblError = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkouts)).BeginInit();
            this.groupBoxInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAltitude)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvWorkouts
            // 
            this.dgvWorkouts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWorkouts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWorkouts.Location = new System.Drawing.Point(12, 12);
            this.dgvWorkouts.MultiSelect = false;
            this.dgvWorkouts.Name = "dgvWorkouts";
            this.dgvWorkouts.ReadOnly = true;
            this.dgvWorkouts.RowHeadersWidth = 82;
            this.dgvWorkouts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWorkouts.Size = new System.Drawing.Size(450, 150);
            this.dgvWorkouts.TabIndex = 0;
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.lblActivityText);
            this.groupBoxInfo.Controls.Add(this.lblDateTimeText);
            this.groupBoxInfo.Controls.Add(this.lblDistanceText);
            this.groupBoxInfo.Controls.Add(this.lblDurationText);
            this.groupBoxInfo.Location = new System.Drawing.Point(470, 12);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(300, 150);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Общая информация";
            // 
            // lblActivityText
            // 
            this.lblActivityText.AutoSize = true;
            this.lblActivityText.Location = new System.Drawing.Point(15, 25);
            this.lblActivityText.Name = "lblActivityText";
            this.lblActivityText.Size = new System.Drawing.Size(188, 25);
            this.lblActivityText.TabIndex = 0;
            this.lblActivityText.Text = "Вид активности: -";
            this.lblActivityText.Click += new System.EventHandler(this.lblActivityText_Click);
            // 
            // lblDateTimeText
            // 
            this.lblDateTimeText.AutoSize = true;
            this.lblDateTimeText.Location = new System.Drawing.Point(15, 55);
            this.lblDateTimeText.Name = "lblDateTimeText";
            this.lblDateTimeText.Size = new System.Drawing.Size(166, 25);
            this.lblDateTimeText.TabIndex = 1;
            this.lblDateTimeText.Text = "Дата и время: -";
            this.lblDateTimeText.Click += new System.EventHandler(this.lblDateTimeText_Click);
            // 
            // lblDistanceText
            // 
            this.lblDistanceText.AutoSize = true;
            this.lblDistanceText.Location = new System.Drawing.Point(15, 85);
            this.lblDistanceText.Name = "lblDistanceText";
            this.lblDistanceText.Size = new System.Drawing.Size(139, 25);
            this.lblDistanceText.TabIndex = 2;
            this.lblDistanceText.Text = "Дистанция: -";
            this.lblDistanceText.Click += new System.EventHandler(this.lblDistanceText_Click);
            // 
            // lblDurationText
            // 
            this.lblDurationText.AutoSize = true;
            this.lblDurationText.Location = new System.Drawing.Point(15, 115);
            this.lblDurationText.Name = "lblDurationText";
            this.lblDurationText.Size = new System.Drawing.Size(172, 25);
            this.lblDurationText.TabIndex = 3;
            this.lblDurationText.Text = "Длительность: -";
            this.lblDurationText.Click += new System.EventHandler(this.lblDurationText_Click);
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(12, 180);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(187, 34);
            this.btnSelectFile.TabIndex = 2;
            this.btnSelectFile.Text = "Выбор файла...";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(212, 180);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.ReadOnly = true;
            this.txtFileName.Size = new System.Drawing.Size(250, 31);
            this.txtFileName.TabIndex = 3;
            // 
            // btnSaveToDb
            // 
            this.btnSaveToDb.Location = new System.Drawing.Point(518, 180);
            this.btnSaveToDb.Name = "btnSaveToDb";
            this.btnSaveToDb.Size = new System.Drawing.Size(263, 34);
            this.btnSaveToDb.TabIndex = 4;
            this.btnSaveToDb.Text = "Сохранить в БД";
            this.btnSaveToDb.UseVisualStyleBackColor = true;
            this.btnSaveToDb.Click += new System.EventHandler(this.btnSaveToDb_Click);
            // 
            // cmbWorkouts
            // 
            this.cmbWorkouts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWorkouts.FormattingEnabled = true;
            this.cmbWorkouts.Location = new System.Drawing.Point(12, 220);
            this.cmbWorkouts.Name = "cmbWorkouts";
            this.cmbWorkouts.Size = new System.Drawing.Size(200, 33);
            this.cmbWorkouts.TabIndex = 5;
            // 
            // btnLoadFromDb
            // 
            this.btnLoadFromDb.Location = new System.Drawing.Point(220, 218);
            this.btnLoadFromDb.Name = "btnLoadFromDb";
            this.btnLoadFromDb.Size = new System.Drawing.Size(217, 35);
            this.btnLoadFromDb.TabIndex = 6;
            this.btnLoadFromDb.Text = "Загрузить из БД";
            this.btnLoadFromDb.UseVisualStyleBackColor = true;
            this.btnLoadFromDb.Click += new System.EventHandler(this.btnLoadFromDb_Click);
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(505, 218);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(323, 35);
            this.btnFilter.TabIndex = 7;
            this.btnFilter.Text = "Фильтр (Высота > 275)";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // dgvAltitude
            // 
            this.dgvAltitude.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAltitude.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAltitude.Location = new System.Drawing.Point(18, 284);
            this.dgvAltitude.Name = "dgvAltitude";
            this.dgvAltitude.RowHeadersWidth = 82;
            this.dgvAltitude.Size = new System.Drawing.Size(924, 296);
            this.dgvAltitude.TabIndex = 8;
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(12, 520);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(0, 25);
            this.lblError.TabIndex = 9;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1014, 592);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.dgvAltitude);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.btnLoadFromDb);
            this.Controls.Add(this.cmbWorkouts);
            this.Controls.Add(this.btnSaveToDb);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.btnSelectFile);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.dgvWorkouts);
            this.Name = "Form1";
            this.Text = "Просмотр тренировок";
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkouts)).EndInit();
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAltitude)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvWorkouts;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label lblActivityText;
        private System.Windows.Forms.Label lblDateTimeText;
        private System.Windows.Forms.Label lblDistanceText;
        private System.Windows.Forms.Label lblDurationText;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Button btnSaveToDb;
        private System.Windows.Forms.ComboBox cmbWorkouts;
        private System.Windows.Forms.Button btnLoadFromDb;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.DataGridView dgvAltitude;
        private System.Windows.Forms.Label lblError;
    }
}