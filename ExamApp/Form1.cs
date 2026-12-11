using Lab_1;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Lab_1.Program;
namespace ExamApp
{
    public partial class Form1 : Form
    {
        public static string filePath = "exams.txt";
        private ExamList<Exam> displayExams = GetExamsFromFile(filePath);
        private object currentContainer;
        private Type currentElementType;
        private Type currentToolInterface;
        private bool pluginMode;

        public Form1()
        {
            
            AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            
            ExamTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            ExamTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Field.Items.AddRange(new object[] { "Предмет", "Преподаватель", "Длительность", "Тип" });
            Operator.Items.AddRange(new object[] {"=", "<", ">", "<=", ">=" });

            currentContainer = displayExams;
            currentToolInterface = FindToolInterface(displayExams.GetType());
            currentElementType = currentToolInterface.GetGenericArguments()[0];
            DisplayExams(displayExams);
            UpdateSortFields();

        }
        public void DisplayExams(ExamList<Exam> exams)
        {
            ExamTable.Rows.Clear();
            ExamTable.Columns.Clear();
            ExamTable.Columns.Add("Date", "Дата");
            ExamTable.Columns.Add("StartTime", "Начало");
            ExamTable.Columns.Add("Subject", "Предмет");
            ExamTable.Columns.Add("Teacher", "Преподаватель");
            ExamTable.Columns.Add("ExamType", "Тип экзамена");
            ExamTable.Columns.Add("Duration", "Длительность");
            ExamTable.Columns.Add("Students", "Студенты");

            foreach (var exam in exams)
            {
                int studentCount = exam.Students.Count();
                string examType = "Экзамен";
                switch (exam.GetType().Name)
                {
                    case "Test":
                        examType = "Тест";
                        break;
                    case "PFTest":
                        examType = "Зачет";
                        break;
                    case "SpokenExam":
                        examType = "Устный экзамен";

                        break;
                    case "Final":
                        examType = "Выпускной экзамен";                  
                        break;

                }
                int rowIndex = ExamTable.Rows.Add(exam.Date, exam.StartTime, exam.Subject, exam.Teacher, examType, exam.Duration, studentCount);
                ExamTable.Rows[rowIndex].Tag = exam;
            }
        }
        private void AddExamBtn_Click(object sender, EventArgs e)
        {
            AddExam addExamForm = new AddExam();
            if (addExamForm.ShowDialog() == DialogResult.OK)
            {
                displayExams.Add(addExamForm.CreatedExam);
                DisplayExams(displayExams);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) 
        {
            switch (Field.SelectedIndex)
            {
                case 0:
                    Value.Items.Clear();

                    foreach (Exam exam in displayExams)
                    {
                        if (!Value.Items.Contains(exam.Subject))
                        {
                            Value.Items.Add(exam.Subject);
                        }
                    }
                    break;
                case 1:
                    Value.Items.Clear();

                    foreach (Exam exam in displayExams)
                    {
                        if (!Value.Items.Contains(exam.Teacher))
                        {
                            Value.Items.Add(exam.Teacher);
                        }
                    }
                    break;
                case 2:
                    Value.Items.Clear();

                    foreach (Exam exam in displayExams)
                    {
                        if (!Value.Items.Contains(exam.Duration.ToString()))
                        {
                            Value.Items.Add(exam.Duration.ToString());
                        }
                    }
                    break;
                case 3:
                    Value.Items.Clear();

                    foreach (Exam exam in displayExams)
                    {
                        string examType = GetExamTypeName(exam);
                        if (!Value.Items.Contains(examType))
                        {
                            Value.Items.Add(examType);
                        }
                    }
                    break;
            }   
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) // TeachFilter
        {

        }

        private void TypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DuraMin_TextChanged(object sender, EventArgs e)
        {

        }

        private void DuraMax_TextChanged(object sender, EventArgs e)
        {

        }

        private void FilterButton_Click(object sender, EventArgs e)
        {
            string field = Field.Text;
            string op = Operator.Text;
            string value = Value.Text;

            ExamFilter filter = null;

            switch (field)
            {
                case "Предмет":
                    filter = exam => exam.Subject == value;
                    break;

                case "Преподаватель":
                    filter = exam => exam.Teacher.Contains(value);
                    break;

                case "Длительность":
                    if (!int.TryParse(value, out int duration))
                    {
                        MessageBox.Show("Введите целое число.");
                        return;
                    }              
                    switch (op)
                    {
                        case "=":
                            filter = exam => exam.Duration == duration;
                            break;

                        case ">":
                            filter = exam => exam.Duration > duration;
                            break;

                        case "<":
                            filter = exam => exam.Duration < duration;
                            break;
                        case ">=":
                            filter = exam => exam.Duration >= duration;
                            break;
                        case "<=":
                            filter = exam => exam.Duration <= duration;
                            break;
                    }
                    break;
                case "Тип":
                    filter = exam => string.Equals(GetExamTypeName(exam), value, StringComparison.Ordinal);
                    break;
            }

            if (filter == null)
                return;

            ExamList<Exam> result = FilterExams(displayExams, filter);

            DisplayExams(result);
        }
        private string GetExamTypeName(Exam exam)
        {
            if (exam is Test) return "Тест";
            if (exam is PFTest) return "Зачет";
            if (exam is SpokenExam) return "Устный экзамен";
            if (exam is Final) return "Выпускной экзамен";
            return "Экзамен";
        }

        private ExamList<Exam> FilterExams(ExamList<Exam> exams, ExamFilter filter)
        {
            ExamList<Exam> result = new ExamList<Exam>();

            foreach (Exam exam in exams)
            {
                if (filter(exam))
                {
                    result.Add(exam);
                }
            }

            return result;
        }

        private void Value_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ExamTable_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Exam exam = ExamTable.Rows[e.RowIndex].Tag as Exam;

            if (exam == null)
                return;

            ExamInfo examInfo = new ExamInfo(exam);
            examInfo.Show();
        }

        private void FromFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
                displayExams = GetExamsFromFile(filePath);
                DisplayExams(displayExams);
            }
        }
        private void UpdateSortFields()
        {
            Field.Items.Clear();
            SortField.Items.Clear();

            if (currentElementType == null)
                return;

            var properties = currentElementType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0);

            foreach (PropertyInfo property in properties)
            {
                if (property.PropertyType == typeof(int) ||
                    property.PropertyType == typeof(string))
                {
                    Field.Items.Add(property.Name);
                }

                if (property.PropertyType == typeof(int) ||
                    property.PropertyType == typeof(string))
                {
                    SortField.Items.Add(property.Name);
                }
            }

            if (Field.Items.Count > 0)
                Field.SelectedIndex = 0;

            if (SortField.Items.Count > 0)
                SortField.SelectedIndex = 0;
        }
        private static Type FindToolInterface(Type containerType)
        {
            return containerType.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IListTool<>));
        }

        private void LoadLibraryButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Библиотеки классов (*.dll)|*.dll|Все файлы (*.*)|*.*";
                dialog.Title = "Выберите библиотеку с реализацией IListTool<T>";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    Assembly assembly = Assembly.LoadFrom(dialog.FileName);

                    Type[] types;
                    try
                    {
                        types = assembly.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        types = ex.Types.Where(t => t != null).ToArray();
                    }

                    Type containerType = types.FirstOrDefault(t =>
                        t != null &&
                        t.IsClass &&
                        !t.IsAbstract &&
                        !t.ContainsGenericParameters &&
                        FindToolInterface(t) != null &&
                        typeof(IEnumerable).IsAssignableFrom(t) &&
                        t.GetConstructor(Type.EmptyTypes) != null);

                    if (containerType == null)
                    {
                        MessageBox.Show(
                            "В выбранной DLL не найден подходящий класс.\n\n" +
                            "Класс должен реализовывать IListTool<T>, " +
                            "IEnumerable и иметь публичный конструктор без параметров.",
                            "Ошибка загрузки",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    object newContainer = Activator.CreateInstance(containerType);
                    Type newInterface = FindToolInterface(containerType);

                    currentContainer = newContainer;
                    currentToolInterface = newInterface;
                    currentElementType = newInterface.GetGenericArguments()[0];
                    pluginMode = true;

                    AddExamBtn.Visible= false;
                    FromFile.Visible = false;
                    Field.Visible = false;
                    Operator.Visible = false;
                    Value.Visible = false;
                    SortField.Visible = true;

                    UpdateSortFields();
                    DisplayGenericContainer();

                    MessageBox.Show(
                        "Библиотека успешно загружена.\nКонтейнер: " + containerType.FullName +
                        "\nТип элементов: " + currentElementType.FullName,
                        "Загрузка завершена",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Не удалось загрузить библиотеку:\n" + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        private void DisplayGenericContainer()
        {
            if (currentContainer == null || !(currentContainer is IEnumerable items))
                return;

            ExamTable.Rows.Clear();
            ExamTable.Columns.Clear();

            PropertyInfo[] properties = currentElementType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                .ToArray();

            foreach (PropertyInfo property in properties)
                ExamTable.Columns.Add(property.Name, property.Name);

            foreach (object item in items)
            {
                object[] values = properties
                    .Select(p => FormatCellValue(p.GetValue(item)))
                    .ToArray();

                int rowIndex = ExamTable.Rows.Add(values);
                ExamTable.Rows[rowIndex].Tag = item;
            }
        }
        private static object FormatCellValue(object value)
        {
            if (value == null)
                return string.Empty;

            if (value is string)
                return value;

            if (value is IEnumerable enumerable)
            {
                var parts = new List<string>();
                foreach (object element in enumerable)
                    parts.Add(element?.ToString() ?? string.Empty);

                return string.Join(", ", parts);
            }

            return value;
        }

        private void SortButton_Click(object sender, EventArgs e)
        {
            if (currentContainer == null || currentToolInterface == null)
                return;

            if (SortField.SelectedItem == null)
            {
                MessageBox.Show("Выберите поле для сортировки.");
                return;
            }

            string propertyName = SortField.SelectedItem.ToString();
            PropertyInfo property = currentElementType.GetProperty(propertyName);

            if (property == null)
            {
                MessageBox.Show("Не удалось найти выбранное поле.");
                return;
            }

            if (property.PropertyType != typeof(int) &&
                property.PropertyType != typeof(string))
            {
                MessageBox.Show("Сортировка поддерживается только для полей int и string.");
                return;
            }

            try
            {
                ParameterExpression itemParameter =
                    Expression.Parameter(currentElementType, "item");

                Expression propertyAccess =
                    Expression.Property(itemParameter, property);

                Delegate selector = Expression.Lambda(
                    typeof(Func<,>).MakeGenericType(currentElementType, property.PropertyType),
                    propertyAccess,
                    itemParameter).Compile();

                string methodName = property.PropertyType == typeof(int)
                    ? "SortByNumber"
                    : "SortByString";

                MethodInfo sortMethod =
                    currentToolInterface.GetMethod(methodName);

                sortMethod.Invoke(currentContainer, new object[] { selector });

                if (pluginMode)
                    DisplayGenericContainer();
                else
                    DisplayExams(displayExams);
            }
            catch (TargetInvocationException ex)
            {
                MessageBox.Show(
                    "Ошибка сортировки: " +
                    (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
    delegate bool ExamFilter(Exam exam);

}
