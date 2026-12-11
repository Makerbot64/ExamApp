using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab_1;
namespace ExamApp
{
    public partial class ExamInfo : Form
    {
        private Exam exam;
        public ExamInfo(Exam exam)
        {
            InitializeComponent();
            this.exam = exam;
        }

        private void ExamInfo_Load(object sender, EventArgs e)
        {
            label1.Text = exam.ToString();
        }
    }
}
