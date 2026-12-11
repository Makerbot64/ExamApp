namespace ExamApp
{
    partial class AddExam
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
            this.ExamType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.OKBtn = new System.Windows.Forms.Button();
            this.DateTimeSelect = new System.Windows.Forms.DateTimePicker();
            this.Subject = new System.Windows.Forms.ComboBox();
            this.Teacher = new System.Windows.Forms.ComboBox();
            this.Duration = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.percLabel = new System.Windows.Forms.Label();
            this.Percentage = new System.Windows.Forms.TextBox();
            this.pointLabel = new System.Windows.Forms.Label();
            this.MaxPoints = new System.Windows.Forms.TextBox();
            this.TestPanel = new System.Windows.Forms.Panel();
            this.PFSpokPanel = new System.Windows.Forms.Panel();
            this.QCount = new System.Windows.Forms.TextBox();
            this.Minscore = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SpokenPanel = new System.Windows.Forms.Panel();
            this.ATime = new System.Windows.Forms.TextBox();
            this.PTime = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.FinalPanel = new System.Windows.Forms.Panel();
            this.att = new System.Windows.Forms.TextBox();
            this.yr = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.Minutes = new System.Windows.Forms.TextBox();
            this.Hours = new System.Windows.Forms.TextBox();
            this.TestPanel.SuspendLayout();
            this.PFSpokPanel.SuspendLayout();
            this.SpokenPanel.SuspendLayout();
            this.FinalPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ExamType
            // 
            this.ExamType.FormattingEnabled = true;
            this.ExamType.Location = new System.Drawing.Point(20, 79);
            this.ExamType.Name = "ExamType";
            this.ExamType.Size = new System.Drawing.Size(200, 24);
            this.ExamType.TabIndex = 0;
            this.ExamType.Text = "Тип";
            this.ExamType.SelectedIndexChanged += new System.EventHandler(this.ExamType_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Montserrat", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(351, 46);
            this.label1.TabIndex = 1;
            this.label1.Text = "Добавить экзамен";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // OKBtn
            // 
            this.OKBtn.Font = new System.Drawing.Font("Montserrat SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OKBtn.Location = new System.Drawing.Point(354, 388);
            this.OKBtn.Name = "OKBtn";
            this.OKBtn.Size = new System.Drawing.Size(158, 45);
            this.OKBtn.TabIndex = 2;
            this.OKBtn.Text = "Добавить";
            this.OKBtn.UseVisualStyleBackColor = true;
            this.OKBtn.Click += new System.EventHandler(this.OKBtn_Click);
            // 
            // DateTimeSelect
            // 
            this.DateTimeSelect.Location = new System.Drawing.Point(20, 109);
            this.DateTimeSelect.Name = "DateTimeSelect";
            this.DateTimeSelect.Size = new System.Drawing.Size(200, 22);
            this.DateTimeSelect.TabIndex = 3;
            this.DateTimeSelect.ValueChanged += new System.EventHandler(this.DateTimeSelect_ValueChanged);
            // 
            // Subject
            // 
            this.Subject.FormattingEnabled = true;
            this.Subject.Location = new System.Drawing.Point(20, 166);
            this.Subject.Name = "Subject";
            this.Subject.Size = new System.Drawing.Size(200, 24);
            this.Subject.TabIndex = 4;
            this.Subject.Text = "Предмет";
            this.Subject.SelectedIndexChanged += new System.EventHandler(this.Subject_SelectedIndexChanged);
            // 
            // Teacher
            // 
            this.Teacher.FormattingEnabled = true;
            this.Teacher.Location = new System.Drawing.Point(20, 196);
            this.Teacher.Name = "Teacher";
            this.Teacher.Size = new System.Drawing.Size(200, 24);
            this.Teacher.TabIndex = 5;
            this.Teacher.Text = "Преподаватель";
            this.Teacher.SelectedIndexChanged += new System.EventHandler(this.Teacher_SelectedIndexChanged);
            // 
            // Duration
            // 
            this.Duration.Location = new System.Drawing.Point(133, 226);
            this.Duration.MaxLength = 3;
            this.Duration.Name = "Duration";
            this.Duration.Size = new System.Drawing.Size(87, 22);
            this.Duration.TabIndex = 6;
            this.Duration.TextChanged += new System.EventHandler(this.Duration_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(20, 226);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label2.Size = new System.Drawing.Size(107, 22);
            this.label2.TabIndex = 7;
            this.label2.Text = "Длительность";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Window;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(20, 254);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label3.Size = new System.Drawing.Size(79, 22);
            this.label3.TabIndex = 9;
            this.label3.Text = "Студенты";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBox1
            // 
            this.textBox1.AcceptsReturn = true;
            this.textBox1.Location = new System.Drawing.Point(20, 282);
            this.textBox1.MaxLength = 4096;
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBox1.Size = new System.Drawing.Size(200, 82);
            this.textBox1.TabIndex = 8;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // percLabel
            // 
            this.percLabel.AutoSize = true;
            this.percLabel.BackColor = System.Drawing.SystemColors.Window;
            this.percLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.percLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.percLabel.Location = new System.Drawing.Point(14, 14);
            this.percLabel.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.percLabel.Name = "percLabel";
            this.percLabel.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.percLabel.Size = new System.Drawing.Size(105, 22);
            this.percLabel.TabIndex = 11;
            this.percLabel.Text = "Мин. Процент";
            this.percLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Percentage
            // 
            this.Percentage.Location = new System.Drawing.Point(127, 14);
            this.Percentage.MaxLength = 3;
            this.Percentage.Name = "Percentage";
            this.Percentage.Size = new System.Drawing.Size(90, 22);
            this.Percentage.TabIndex = 10;
            this.Percentage.TextChanged += new System.EventHandler(this.Percentage_TextChanged);
            // 
            // pointLabel
            // 
            this.pointLabel.AutoSize = true;
            this.pointLabel.BackColor = System.Drawing.SystemColors.Window;
            this.pointLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pointLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pointLabel.Location = new System.Drawing.Point(14, 50);
            this.pointLabel.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.pointLabel.Name = "pointLabel";
            this.pointLabel.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pointLabel.Size = new System.Drawing.Size(95, 22);
            this.pointLabel.TabIndex = 13;
            this.pointLabel.Text = "Макс. баллы";
            this.pointLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MaxPoints
            // 
            this.MaxPoints.Location = new System.Drawing.Point(127, 50);
            this.MaxPoints.MaxLength = 3;
            this.MaxPoints.Name = "MaxPoints";
            this.MaxPoints.Size = new System.Drawing.Size(90, 22);
            this.MaxPoints.TabIndex = 12;
            this.MaxPoints.TextChanged += new System.EventHandler(this.MaxPoints_TextChanged);
            // 
            // TestPanel
            // 
            this.TestPanel.Controls.Add(this.percLabel);
            this.TestPanel.Controls.Add(this.pointLabel);
            this.TestPanel.Controls.Add(this.Percentage);
            this.TestPanel.Controls.Add(this.MaxPoints);
            this.TestPanel.Location = new System.Drawing.Point(280, 79);
            this.TestPanel.Name = "TestPanel";
            this.TestPanel.Size = new System.Drawing.Size(232, 91);
            this.TestPanel.TabIndex = 14;
            this.TestPanel.Visible = false;
            // 
            // PFSpokPanel
            // 
            this.PFSpokPanel.Controls.Add(this.QCount);
            this.PFSpokPanel.Controls.Add(this.Minscore);
            this.PFSpokPanel.Controls.Add(this.label4);
            this.PFSpokPanel.Controls.Add(this.label5);
            this.PFSpokPanel.Location = new System.Drawing.Point(280, 79);
            this.PFSpokPanel.Name = "PFSpokPanel";
            this.PFSpokPanel.Size = new System.Drawing.Size(232, 91);
            this.PFSpokPanel.TabIndex = 14;
            this.PFSpokPanel.Visible = false;
            // 
            // QCount
            // 
            this.QCount.Location = new System.Drawing.Point(142, 50);
            this.QCount.Name = "QCount";
            this.QCount.Size = new System.Drawing.Size(75, 22);
            this.QCount.TabIndex = 15;
            this.QCount.TextChanged += new System.EventHandler(this.QCount_TextChanged);
            // 
            // Minscore
            // 
            this.Minscore.Location = new System.Drawing.Point(142, 13);
            this.Minscore.Name = "Minscore";
            this.Minscore.Size = new System.Drawing.Size(75, 22);
            this.Minscore.TabIndex = 14;
            this.Minscore.TextChanged += new System.EventHandler(this.Minscore_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Window;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(14, 14);
            this.label4.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label4.Size = new System.Drawing.Size(122, 22);
            this.label4.TabIndex = 11;
            this.label4.Text = "Проходной балл";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.Window;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label5.Location = new System.Drawing.Point(14, 50);
            this.label5.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label5.Size = new System.Drawing.Size(125, 22);
            this.label5.TabIndex = 13;
            this.label5.Text = "Кол-во вопросов";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SpokenPanel
            // 
            this.SpokenPanel.Controls.Add(this.ATime);
            this.SpokenPanel.Controls.Add(this.PTime);
            this.SpokenPanel.Controls.Add(this.label6);
            this.SpokenPanel.Controls.Add(this.label7);
            this.SpokenPanel.Location = new System.Drawing.Point(280, 176);
            this.SpokenPanel.Name = "SpokenPanel";
            this.SpokenPanel.Size = new System.Drawing.Size(232, 91);
            this.SpokenPanel.TabIndex = 14;
            this.SpokenPanel.Visible = false;
            // 
            // ATime
            // 
            this.ATime.Location = new System.Drawing.Point(127, 50);
            this.ATime.Name = "ATime";
            this.ATime.Size = new System.Drawing.Size(90, 22);
            this.ATime.TabIndex = 17;
            this.ATime.TextChanged += new System.EventHandler(this.ATime_TextChanged);
            // 
            // PTime
            // 
            this.PTime.Location = new System.Drawing.Point(155, 14);
            this.PTime.Name = "PTime";
            this.PTime.Size = new System.Drawing.Size(62, 22);
            this.PTime.TabIndex = 16;
            this.PTime.TextChanged += new System.EventHandler(this.PTime_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.Window;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(14, 14);
            this.label6.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label6.Size = new System.Drawing.Size(135, 22);
            this.label6.TabIndex = 11;
            this.label6.Text = "Время подготовки";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.Window;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label7.Location = new System.Drawing.Point(14, 50);
            this.label7.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label7.Size = new System.Drawing.Size(105, 22);
            this.label7.TabIndex = 13;
            this.label7.Text = "Время ответа";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FinalPanel
            // 
            this.FinalPanel.Controls.Add(this.att);
            this.FinalPanel.Controls.Add(this.yr);
            this.FinalPanel.Controls.Add(this.label8);
            this.FinalPanel.Controls.Add(this.label9);
            this.FinalPanel.Location = new System.Drawing.Point(280, 273);
            this.FinalPanel.Name = "FinalPanel";
            this.FinalPanel.Size = new System.Drawing.Size(232, 91);
            this.FinalPanel.TabIndex = 14;
            this.FinalPanel.Visible = false;
            // 
            // att
            // 
            this.att.Location = new System.Drawing.Point(127, 49);
            this.att.Name = "att";
            this.att.Size = new System.Drawing.Size(90, 22);
            this.att.TabIndex = 19;
            this.att.TextChanged += new System.EventHandler(this.att_TextChanged);
            // 
            // yr
            // 
            this.yr.Location = new System.Drawing.Point(127, 14);
            this.yr.Name = "yr";
            this.yr.Size = new System.Drawing.Size(90, 22);
            this.yr.TabIndex = 18;
            this.yr.TextChanged += new System.EventHandler(this.yr_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.Window;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label8.Location = new System.Drawing.Point(14, 14);
            this.label8.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label8.Size = new System.Drawing.Size(104, 22);
            this.label8.TabIndex = 11;
            this.label8.Text = "Год обучения";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.SystemColors.Window;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label9.Location = new System.Drawing.Point(14, 50);
            this.label9.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label9.Size = new System.Drawing.Size(72, 22);
            this.label9.TabIndex = 13;
            this.label9.Text = "Попытка";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.SystemColors.Window;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label10.Location = new System.Drawing.Point(20, 138);
            this.label10.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label10.Size = new System.Drawing.Size(56, 22);
            this.label10.TabIndex = 11;
            this.label10.Text = "Время";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Minutes
            // 
            this.Minutes.Location = new System.Drawing.Point(178, 138);
            this.Minutes.MaxLength = 2;
            this.Minutes.Name = "Minutes";
            this.Minutes.Size = new System.Drawing.Size(42, 22);
            this.Minutes.TabIndex = 15;
            this.Minutes.TextChanged += new System.EventHandler(this.Minutes_TextChanged);
            // 
            // Hours
            // 
            this.Hours.Location = new System.Drawing.Point(130, 138);
            this.Hours.MaxLength = 2;
            this.Hours.Name = "Hours";
            this.Hours.Size = new System.Drawing.Size(42, 22);
            this.Hours.TabIndex = 16;
            this.Hours.TextChanged += new System.EventHandler(this.Hours_TextChanged);
            // 
            // AddExam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 453);
            this.Controls.Add(this.PFSpokPanel);
            this.Controls.Add(this.Hours);
            this.Controls.Add(this.Minutes);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.FinalPanel);
            this.Controls.Add(this.SpokenPanel);
            this.Controls.Add(this.TestPanel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Duration);
            this.Controls.Add(this.Teacher);
            this.Controls.Add(this.Subject);
            this.Controls.Add(this.DateTimeSelect);
            this.Controls.Add(this.OKBtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ExamType);
            this.Name = "AddExam";
            this.Text = "AddExam";
            this.TestPanel.ResumeLayout(false);
            this.TestPanel.PerformLayout();
            this.PFSpokPanel.ResumeLayout(false);
            this.PFSpokPanel.PerformLayout();
            this.SpokenPanel.ResumeLayout(false);
            this.SpokenPanel.PerformLayout();
            this.FinalPanel.ResumeLayout(false);
            this.FinalPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ExamType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button OKBtn;
        private System.Windows.Forms.DateTimePicker DateTimeSelect;
        private System.Windows.Forms.ComboBox Subject;
        private System.Windows.Forms.ComboBox Teacher;
        private System.Windows.Forms.TextBox Duration;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label percLabel;
        private System.Windows.Forms.TextBox Percentage;
        private System.Windows.Forms.Label pointLabel;
        private System.Windows.Forms.TextBox MaxPoints;
        private System.Windows.Forms.Panel TestPanel;
        private System.Windows.Forms.Panel PFSpokPanel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel SpokenPanel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel FinalPanel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox Minscore;
        private System.Windows.Forms.TextBox QCount;
        private System.Windows.Forms.TextBox ATime;
        private System.Windows.Forms.TextBox PTime;
        private System.Windows.Forms.TextBox yr;
        private System.Windows.Forms.TextBox att;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox Minutes;
        private System.Windows.Forms.TextBox Hours;
    }
}