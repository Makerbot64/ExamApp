using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab_1;
namespace ExamApp
{
    public partial class AddExam : Form
    {
        string date;
        string startH;
        string startM;
        string subject;
        string teacher;
        int duration;
        string[] students;
        int percentage;
        int maxPoints;  
        int passingScore;
        int questionCount;
        int preptime;
        int answerTime;
        int year;
        int attempt;
        public Exam CreatedExam { get; private set; }
        public AddExam()
        {
            InitializeComponent();
            AddExam_Load(this);
            SubjectLoad(this);
            TeacherLoad(this);
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void SubjectLoad(object sender)
        {
            Subject.Items.AddRange(new string[] { "Алгебра", "Геометрия", "Мат.Анализ", "Физика", "Химия", "Языки программирования" });            
        }
        private void TeacherLoad(object sender)
        {
            Teacher.Items.AddRange(new string[] { "Иванов И.И.", "Петров П.П.", "Сидоров С.С.", "Кузнецов К.К.", "Смирнов С.С." });
        }
        private void AddExam_Load(object sender)
        {
            ExamType.Items.Add("Тест");
            ExamType.Items.Add("Зачет");
            ExamType.Items.Add("Устный экзамен");
            ExamType.Items.Add("Выпускной экзамен");
        }
        private void ExamType_SelectedIndexChanged(object sender, EventArgs e)
        {
            TestPanel.Visible = false;
            FinalPanel.Visible = false;
            PFSpokPanel.Visible = false;
            SpokenPanel.Visible = false;
            switch (ExamType.SelectedIndex)
            {
                case (0):
                    TestPanel.Visible = true;
                    Exam test = new Test();
                    return;
                case (1):
                    PFSpokPanel.Visible = true;
                    Exam pftest = new PFTest();
                    return;
                case (2):
                    PFSpokPanel.Visible = true;
                    SpokenPanel.Visible = true;
                    Exam spokenExam = new SpokenExam();
                    return;
                case (3):
                    PFSpokPanel.Visible = true;
                    SpokenPanel.Visible = true;
                    FinalPanel.Visible = true;
                    Exam finalExam = new Final();
                    return;

            }
        }

        private void DateTimeSelect_ValueChanged(object sender, EventArgs e)
        {
            date = DateTimeSelect.Value.ToString("dd.MM.yyyy");
        }
        private void Subject_SelectedIndexChanged(object sender, EventArgs e)
        {
            subject = Subject.Text;
        }
        private void Teacher_SelectedIndexChanged(object sender, EventArgs e)
        {
            teacher = Teacher.Text;       
        }
        private void Duration_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(Duration.Text, out int dur))
            {
                dur = int.Parse(Duration.Text);
                duration = dur;

            }
            else if (Duration.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение длительности");        
            }


        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            students = textBox1.Text.Split(new char[] { ',', ';', ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            
        }
        private void Percentage_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(Percentage.Text, out int perc) && perc >= 0 && perc <= 100)
            {
                perc = int.Parse(Percentage.Text);
                percentage = perc;
            }
            else if (Percentage.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите процентное значение");         
            }

        }
        private void MaxPoints_TextChanged(object sender, EventArgs e)
        {

            if (int.TryParse(MaxPoints.Text, out int maxP))
            {
                maxP = int.Parse(MaxPoints.Text);
                maxPoints = maxP;
            }
            else if (MaxPoints.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение максимальных баллов");
            }
        }
        private void Minscore_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(Minscore.Text, out int minS))
            {
                minS = int.Parse(Minscore.Text);
                passingScore = minS;
            }
            else if (Minscore.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение минимального балла");
            }

        }

        private void QCount_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(QCount.Text, out int qCount))
            {
                questionCount = qCount;
            }
            else if (QCount.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение количества вопросов");
            }

        }

        private void PTime_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(PTime.Text, out int pTime))
            {
                pTime = int.Parse(PTime.Text);
                preptime = pTime;
            }
            else if (PTime.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение времени подготовки");
            }
        }

        private void ATime_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ATime.Text, out int aTime))
            {
                aTime = int.Parse(ATime.Text);
                answerTime = aTime;
            }
            else if (ATime.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение времени ответа");
            }

        }

        private void yr_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(yr.Text, out int y) && y >= 1 && y <= 5)
            {
                y = int.Parse(yr.Text);
                year = y;
            }
            else if (yr.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите курс обучения (1-5)");
            }
        }

        private void att_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(att.Text, out int at) && at >= 1 && at <= 3)
            {
                at = int.Parse(att.Text);
                attempt = at;
            }
            else if (att.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите попытку выполнения (1-3)");
            }
        }
        private void Hours_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(Hours.Text, out int hours) && hours >= 0 && hours <= 23)
            {
                hours = int.Parse(Hours.Text);
                startH = hours.ToString();
            }
            else if (Hours.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение часов");
            }
        }

        private void Minutes_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(Minutes.Text, out int minutes) && minutes >= 0 && minutes <= 59)
            {
                minutes = int.Parse(Minutes.Text);
                startM = minutes.ToString();

            }
            else if (Minutes.Text == "")
            {
                return;
            }
            else
            {
                MessageBox.Show("Введите корректное значение минут");
            }
        }

        private void OKBtn_Click(object sender, EventArgs e)
        {
            subject = Subject.Text;
            int type = ExamType.SelectedIndex;
            string startTime = $"{startH}:{startM}";
            switch (type)
            {
                case (0):
                    CreatedExam = new Test(date, startTime, teacher, students, subject, duration, percentage, maxPoints);
                    break;
                case (1):
                    CreatedExam = new PFTest(date, startTime, teacher, students, subject, duration, passingScore, questionCount);
                    break;
                case (2):
                    CreatedExam = new SpokenExam(date, startTime, teacher, students, subject, duration, questionCount, preptime, answerTime,  passingScore);
                    break;
                case(3):
                    CreatedExam = new Final(date, startTime, teacher, students, subject, duration, questionCount, preptime, answerTime, passingScore, year, attempt);
                    break;
            }
            DialogResult = DialogResult.OK;
            Close();
            
        }


    }
}
