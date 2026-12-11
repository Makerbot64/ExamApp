namespace ExamApp
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ExamTable = new System.Windows.Forms.DataGridView();
            this.AddExamBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LoadLibraryButton = new System.Windows.Forms.Button();
            this.FromFile = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Value = new System.Windows.Forms.ComboBox();
            this.FilterButton = new System.Windows.Forms.Button();
            this.Operator = new System.Windows.Forms.ComboBox();
            this.Field = new System.Windows.Forms.ComboBox();
            this.SortButton = new System.Windows.Forms.Button();
            this.SortField = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.ExamTable)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ExamTable
            // 
            this.ExamTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ExamTable.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ExamTable.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Montserrat Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ExamTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ExamTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ExamTable.DefaultCellStyle = dataGridViewCellStyle2;
            this.ExamTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ExamTable.Location = new System.Drawing.Point(0, 133);
            this.ExamTable.Name = "ExamTable";
            this.ExamTable.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ExamTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ExamTable.RowHeadersWidth = 51;
            this.ExamTable.RowTemplate.Height = 24;
            this.ExamTable.Size = new System.Drawing.Size(1388, 442);
            this.ExamTable.TabIndex = 0;
            this.ExamTable.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ExamTable_CellDoubleClick);
            // 
            // AddExamBtn
            // 
            this.AddExamBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkCyan;
            this.AddExamBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumTurquoise;
            this.AddExamBtn.Font = new System.Drawing.Font("Montserrat SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddExamBtn.Location = new System.Drawing.Point(38, 27);
            this.AddExamBtn.Name = "AddExamBtn";
            this.AddExamBtn.Size = new System.Drawing.Size(158, 45);
            this.AddExamBtn.TabIndex = 1;
            this.AddExamBtn.Text = "Добавить";
            this.AddExamBtn.UseVisualStyleBackColor = true;
            this.AddExamBtn.Click += new System.EventHandler(this.AddExamBtn_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.LoadLibraryButton);
            this.panel1.Controls.Add(this.FromFile);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.AddExamBtn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1388, 133);
            this.panel1.TabIndex = 2;
            // 
            // LoadLibraryButton
            // 
            this.LoadLibraryButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkCyan;
            this.LoadLibraryButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumTurquoise;
            this.LoadLibraryButton.Font = new System.Drawing.Font("Montserrat SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LoadLibraryButton.Location = new System.Drawing.Point(1001, 51);
            this.LoadLibraryButton.Name = "LoadLibraryButton";
            this.LoadLibraryButton.Size = new System.Drawing.Size(198, 45);
            this.LoadLibraryButton.TabIndex = 4;
            this.LoadLibraryButton.Text = "Добавить  .dll";
            this.LoadLibraryButton.UseVisualStyleBackColor = true;
            this.LoadLibraryButton.Click += new System.EventHandler(this.LoadLibraryButton_Click);
            // 
            // FromFile
            // 
            this.FromFile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkCyan;
            this.FromFile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumTurquoise;
            this.FromFile.Font = new System.Drawing.Font("Montserrat SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FromFile.Location = new System.Drawing.Point(38, 78);
            this.FromFile.Name = "FromFile";
            this.FromFile.Size = new System.Drawing.Size(158, 45);
            this.FromFile.TabIndex = 3;
            this.FromFile.Text = "Из файла";
            this.FromFile.UseVisualStyleBackColor = true;
            this.FromFile.Click += new System.EventHandler(this.FromFile_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.SortField);
            this.groupBox1.Controls.Add(this.SortButton);
            this.groupBox1.Controls.Add(this.Value);
            this.groupBox1.Controls.Add(this.FilterButton);
            this.groupBox1.Controls.Add(this.Operator);
            this.groupBox1.Controls.Add(this.Field);
            this.groupBox1.Font = new System.Drawing.Font("Montserrat SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(265, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(691, 121);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Фильтрация";
            // 
            // Value
            // 
            this.Value.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Value.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Value.FormattingEnabled = true;
            this.Value.Location = new System.Drawing.Point(285, 45);
            this.Value.Name = "Value";
            this.Value.Size = new System.Drawing.Size(130, 35);
            this.Value.TabIndex = 4;
            this.Value.Text = "Значение";
            this.Value.SelectedIndexChanged += new System.EventHandler(this.Value_SelectedIndexChanged);
            // 
            // FilterButton
            // 
            this.FilterButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkCyan;
            this.FilterButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumTurquoise;
            this.FilterButton.Font = new System.Drawing.Font("Montserrat SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FilterButton.Location = new System.Drawing.Point(454, 39);
            this.FilterButton.Name = "FilterButton";
            this.FilterButton.Size = new System.Drawing.Size(198, 45);
            this.FilterButton.TabIndex = 3;
            this.FilterButton.Text = "Отфильтровать";
            this.FilterButton.UseVisualStyleBackColor = true;
            this.FilterButton.Click += new System.EventHandler(this.FilterButton_Click);
            // 
            // Operator
            // 
            this.Operator.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Operator.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Operator.FormattingEnabled = true;
            this.Operator.Location = new System.Drawing.Point(149, 45);
            this.Operator.Name = "Operator";
            this.Operator.Size = new System.Drawing.Size(130, 35);
            this.Operator.TabIndex = 0;
            this.Operator.Text = "Оператор";
            this.Operator.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // Field
            // 
            this.Field.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Field.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Field.FormattingEnabled = true;
            this.Field.Location = new System.Drawing.Point(6, 45);
            this.Field.Name = "Field";
            this.Field.Size = new System.Drawing.Size(137, 35);
            this.Field.TabIndex = 0;
            this.Field.Text = "Поле";
            this.Field.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // SortButton
            // 
            this.SortButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkCyan;
            this.SortButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumTurquoise;
            this.SortButton.Font = new System.Drawing.Font("Montserrat SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SortButton.Location = new System.Drawing.Point(454, 39);
            this.SortButton.Name = "SortButton";
            this.SortButton.Size = new System.Drawing.Size(198, 45);
            this.SortButton.TabIndex = 5;
            this.SortButton.Text = "Cортировать";
            this.SortButton.UseVisualStyleBackColor = true;
            this.SortButton.Click += new System.EventHandler(this.SortButton_Click);
            // 
            // SortField
            // 
            this.SortField.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SortField.ForeColor = System.Drawing.SystemColors.ControlText;
            this.SortField.FormattingEnabled = true;
            this.SortField.Location = new System.Drawing.Point(6, 45);
            this.SortField.Name = "SortField";
            this.SortField.Size = new System.Drawing.Size(137, 35);
            this.SortField.TabIndex = 6;
            this.SortField.Text = "Поле";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1388, 575);
            this.Controls.Add(this.ExamTable);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(1406, 622);
            this.Name = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.ExamTable)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView ExamTable;
        private System.Windows.Forms.Button AddExamBtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox Operator;
        private System.Windows.Forms.ComboBox Field;
        private System.Windows.Forms.Button FilterButton;
        private System.Windows.Forms.ComboBox Value;
        private System.Windows.Forms.Button FromFile;
        private System.Windows.Forms.Button LoadLibraryButton;
        private System.Windows.Forms.Button SortButton;
        private System.Windows.Forms.ComboBox SortField;
    }
}

