namespace SportWinFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private OpenFileDialog openFileDialog1;
        private TableLayoutPanel mainLayout;
        private Panel headerPanel;
        private TableLayoutPanel headerLayout;
        private Label fileNameLabel;
        private Label summaryLabel;
        private Label analysisLabel;
        private TableLayoutPanel statsLayout;
        private Panel intervalCard;
        private Panel longestCard;
        private Panel shortestCard;
        private Panel differenceCard;
        private Label intervalTitleLabel;
        private Label longestTitleLabel;
        private Label shortestTitleLabel;
        private Label differenceTitleLabel;
        private Label intervalCountValue;
        private Label longestDistanceValue;
        private Label shortestDistanceValue;
        private Label distanceDifferenceValue;
        private TableLayoutPanel toolbarLayout;
        private Button loadButton;
        private Label searchLabel;
        private TextBox searchBox;
        private DataGridView lapsGrid;
        private Label messageLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            openFileDialog1 = new OpenFileDialog();
            mainLayout = new TableLayoutPanel();
            headerPanel = new Panel();
            headerLayout = new TableLayoutPanel();
            fileNameLabel = new Label();
            summaryLabel = new Label();
            analysisLabel = new Label();
            statsLayout = new TableLayoutPanel();
            intervalCard = new Panel();
            longestCard = new Panel();
            shortestCard = new Panel();
            differenceCard = new Panel();
            toolbarLayout = new TableLayoutPanel();
            loadButton = new Button();
            searchLabel = new Label();
            searchBox = new TextBox();
            lapsGrid = new DataGridView();
            messageLabel = new Label();
            intervalTitleLabel = new Label();
            longestTitleLabel = new Label();
            shortestTitleLabel = new Label();
            differenceTitleLabel = new Label();
            intervalCountValue = new Label();
            longestDistanceValue = new Label();
            shortestDistanceValue = new Label();
            distanceDifferenceValue = new Label();
            mainLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            headerLayout.SuspendLayout();
            statsLayout.SuspendLayout();
            toolbarLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lapsGrid).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Файлы JSON (*.json)|*.json|Все файлы (*.*)|*.*";
            openFileDialog1.Title = "Выберите файл тренировки";
            // 
            // mainLayout
            // 
            mainLayout.BackColor = Color.FromArgb(244, 246, 249);
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(headerPanel, 0, 0);
            mainLayout.Controls.Add(statsLayout, 0, 1);
            mainLayout.Controls.Add(toolbarLayout, 0, 2);
            mainLayout.Controls.Add(lapsGrid, 0, 3);
            mainLayout.Controls.Add(messageLabel, 0, 4);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(12);
            mainLayout.RowCount = 5;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            mainLayout.Size = new Size(1080, 680);
            mainLayout.TabIndex = 1;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(headerLayout);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(12, 12);
            headerPanel.Margin = new Padding(0, 0, 0, 10);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(18, 12, 18, 12);
            headerPanel.Size = new Size(1056, 132);
            headerPanel.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.ColumnCount = 1;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.Controls.Add(fileNameLabel, 0, 0);
            headerLayout.Controls.Add(summaryLabel, 0, 1);
            headerLayout.Controls.Add(analysisLabel, 0, 2);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Location = new Point(18, 12);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 3;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            headerLayout.Size = new Size(1020, 108);
            headerLayout.TabIndex = 0;
            // 
            // fileNameLabel
            // 
            fileNameLabel.Dock = DockStyle.Fill;
            fileNameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            fileNameLabel.ForeColor = Color.FromArgb(35, 54, 82);
            fileNameLabel.Location = new Point(3, 0);
            fileNameLabel.Name = "fileNameLabel";
            fileNameLabel.Size = new Size(1014, 30);
            fileNameLabel.TabIndex = 0;
            fileNameLabel.Text = "Файл не выбран";
            fileNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // summaryLabel
            // 
            summaryLabel.Dock = DockStyle.Fill;
            summaryLabel.ForeColor = Color.FromArgb(75, 85, 99);
            summaryLabel.Location = new Point(3, 30);
            summaryLabel.Name = "summaryLabel";
            summaryLabel.Size = new Size(1014, 39);
            summaryLabel.TabIndex = 1;
            summaryLabel.Text = "Общая информация о тренировке появится здесь.";
            summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // analysisLabel
            // 
            analysisLabel.Dock = DockStyle.Fill;
            analysisLabel.ForeColor = Color.FromArgb(37, 99, 170);
            analysisLabel.Location = new Point(3, 69);
            analysisLabel.Name = "analysisLabel";
            analysisLabel.Size = new Size(1014, 39);
            analysisLabel.TabIndex = 2;
            analysisLabel.Text = "Анализ кругов появится после загрузки файла.";
            analysisLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statsLayout
            // 
            statsLayout.ColumnCount = 4;
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.Controls.Add(intervalCard, 0, 0);
            statsLayout.Controls.Add(longestCard, 1, 0);
            statsLayout.Controls.Add(shortestCard, 2, 0);
            statsLayout.Controls.Add(differenceCard, 3, 0);
            statsLayout.Dock = DockStyle.Fill;
            statsLayout.Location = new Point(12, 154);
            statsLayout.Margin = new Padding(0, 0, 0, 10);
            statsLayout.Name = "statsLayout";
            statsLayout.RowCount = 1;
            statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statsLayout.Size = new Size(1056, 72);
            statsLayout.TabIndex = 1;
            // 
            // intervalCard
            // 
            intervalCard.Location = new Point(3, 3);
            intervalCard.Name = "intervalCard";
            intervalCard.Size = new Size(200, 66);
            intervalCard.TabIndex = 0;
            // 
            // longestCard
            // 
            longestCard.Location = new Point(267, 3);
            longestCard.Name = "longestCard";
            longestCard.Size = new Size(200, 66);
            longestCard.TabIndex = 1;
            // 
            // shortestCard
            // 
            shortestCard.Location = new Point(531, 3);
            shortestCard.Name = "shortestCard";
            shortestCard.Size = new Size(200, 66);
            shortestCard.TabIndex = 2;
            // 
            // differenceCard
            // 
            differenceCard.Location = new Point(795, 3);
            differenceCard.Name = "differenceCard";
            differenceCard.Size = new Size(200, 66);
            differenceCard.TabIndex = 3;
            // 
            // toolbarLayout
            // 
            toolbarLayout.BackColor = Color.White;
            toolbarLayout.ColumnCount = 3;
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            toolbarLayout.Controls.Add(loadButton, 0, 0);
            toolbarLayout.Controls.Add(searchLabel, 1, 0);
            toolbarLayout.Controls.Add(searchBox, 2, 0);
            toolbarLayout.Dock = DockStyle.Fill;
            toolbarLayout.Location = new Point(12, 236);
            toolbarLayout.Margin = new Padding(0, 0, 0, 10);
            toolbarLayout.Name = "toolbarLayout";
            toolbarLayout.Padding = new Padding(10, 4, 10, 4);
            toolbarLayout.RowCount = 1;
            toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            toolbarLayout.Size = new Size(1056, 36);
            toolbarLayout.TabIndex = 2;
            // 
            // loadButton
            // 
            loadButton.BackColor = Color.FromArgb(37, 99, 170);
            loadButton.Cursor = Cursors.Hand;
            loadButton.Dock = DockStyle.Fill;
            loadButton.FlatAppearance.BorderSize = 0;
            loadButton.FlatStyle = FlatStyle.Flat;
            loadButton.ForeColor = Color.White;
            loadButton.Location = new Point(10, 4);
            loadButton.Margin = new Padding(0, 0, 12, 0);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(168, 28);
            loadButton.TabIndex = 0;
            loadButton.Text = "Загрузить тренировку";
            loadButton.UseVisualStyleBackColor = false;
            // 
            // searchLabel
            // 
            searchLabel.Dock = DockStyle.Fill;
            searchLabel.ForeColor = Color.FromArgb(75, 85, 99);
            searchLabel.Location = new Point(190, 4);
            searchLabel.Margin = new Padding(0, 0, 8, 0);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(60, 28);
            searchLabel.TabIndex = 1;
            searchLabel.Text = "Поиск:";
            searchLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // searchBox
            // 
            searchBox.Dock = DockStyle.Fill;
            searchBox.Location = new Point(258, 6);
            searchBox.Margin = new Padding(0, 2, 0, 2);
            searchBox.Name = "searchBox";
            searchBox.PlaceholderText = "Тип интервала или дистанция";
            searchBox.Size = new Size(788, 23);
            searchBox.TabIndex = 2;
            // 
            // lapsGrid
            // 
            lapsGrid.AllowUserToAddRows = false;
            lapsGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            lapsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            lapsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lapsGrid.BackgroundColor = Color.White;
            lapsGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 240, 247);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 57, 75);
            dataGridViewCellStyle2.Padding = new Padding(6, 3, 6, 3);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            lapsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            lapsGrid.ColumnHeadersHeight = 38;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle3.Padding = new Padding(6, 3, 6, 3);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 235, 252);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            lapsGrid.DefaultCellStyle = dataGridViewCellStyle3;
            lapsGrid.Dock = DockStyle.Fill;
            lapsGrid.EnableHeadersVisualStyles = false;
            lapsGrid.GridColor = Color.FromArgb(229, 233, 239);
            lapsGrid.Location = new Point(12, 282);
            lapsGrid.Margin = new Padding(0, 0, 0, 10);
            lapsGrid.Name = "lapsGrid";
            lapsGrid.ReadOnly = true;
            lapsGrid.RowHeadersVisible = false;
            lapsGrid.RowTemplate.Height = 34;
            lapsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lapsGrid.Size = new Size(1056, 336);
            lapsGrid.TabIndex = 3;
            // 
            // messageLabel
            // 
            messageLabel.BackColor = Color.White;
            messageLabel.Dock = DockStyle.Fill;
            messageLabel.ForeColor = Color.FromArgb(100, 110, 125);
            messageLabel.Location = new Point(15, 628);
            messageLabel.Name = "messageLabel";
            messageLabel.Padding = new Padding(12, 0, 12, 0);
            messageLabel.Size = new Size(1050, 40);
            messageLabel.TabIndex = 4;
            messageLabel.Text = "Выберите файл JSON с данными тренировки.";
            messageLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // intervalTitleLabel
            // 
            intervalTitleLabel.Location = new Point(0, 0);
            intervalTitleLabel.Name = "intervalTitleLabel";
            intervalTitleLabel.Size = new Size(100, 23);
            intervalTitleLabel.TabIndex = 0;
            // 
            // longestTitleLabel
            // 
            longestTitleLabel.Location = new Point(0, 0);
            longestTitleLabel.Name = "longestTitleLabel";
            longestTitleLabel.Size = new Size(100, 23);
            longestTitleLabel.TabIndex = 0;
            // 
            // shortestTitleLabel
            // 
            shortestTitleLabel.Location = new Point(0, 0);
            shortestTitleLabel.Name = "shortestTitleLabel";
            shortestTitleLabel.Size = new Size(100, 23);
            shortestTitleLabel.TabIndex = 0;
            // 
            // differenceTitleLabel
            // 
            differenceTitleLabel.Location = new Point(0, 0);
            differenceTitleLabel.Name = "differenceTitleLabel";
            differenceTitleLabel.Size = new Size(100, 23);
            differenceTitleLabel.TabIndex = 0;
            // 
            // intervalCountValue
            // 
            intervalCountValue.Location = new Point(0, 0);
            intervalCountValue.Name = "intervalCountValue";
            intervalCountValue.Size = new Size(100, 23);
            intervalCountValue.TabIndex = 0;
            // 
            // longestDistanceValue
            // 
            longestDistanceValue.Location = new Point(0, 0);
            longestDistanceValue.Name = "longestDistanceValue";
            longestDistanceValue.Size = new Size(100, 23);
            longestDistanceValue.TabIndex = 0;
            // 
            // shortestDistanceValue
            // 
            shortestDistanceValue.Location = new Point(0, 0);
            shortestDistanceValue.Name = "shortestDistanceValue";
            shortestDistanceValue.Size = new Size(100, 23);
            shortestDistanceValue.TabIndex = 0;
            // 
            // distanceDifferenceValue
            // 
            distanceDifferenceValue.Location = new Point(0, 0);
            distanceDifferenceValue.Name = "distanceDifferenceValue";
            distanceDifferenceValue.Size = new Size(100, 23);
            distanceDifferenceValue.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1080, 680);
            Controls.Add(mainLayout);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Анализ дистанции по кругам";
            mainLayout.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            statsLayout.ResumeLayout(false);
            toolbarLayout.ResumeLayout(false);
            toolbarLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lapsGrid).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureCard(Panel card, Label titleLabel, Label valueLabel, string title)
        {
            card.BackColor = Color.White;
            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 10, 0);
            card.Padding = new Padding(12, 8, 12, 6);
            titleLabel.Dock = DockStyle.Top;
            titleLabel.ForeColor = Color.FromArgb(100, 110, 125);
            titleLabel.Height = 22;
            titleLabel.Text = title;
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(35, 54, 82);
            valueLabel.Text = "—";
        }

        #endregion
    }
}
