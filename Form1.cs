using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Конвертер_массы
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

            // Словарь коэффициентов перевода в килограммы (1 единица = X кг)
        private readonly Dictionary<string, double> toKilograms = new Dictionary<string, double>
        {
            { "Килограмм", 1.0 },
            { "Грамм", 0.001 },
            { "Миллиграмм", 0.000001 },
            { "Центнер", 100.0 },
            { "Тонна", 1000.0 },
            { "Карат", 0.0002 },
            { "Гран", 0.00006479891 },
            { "Унция", 0.028349523125 },
            { "Фунт", 0.45359237 },
            { "Стоун", 6.35029318 },
            { "Пуд", 16.3804964 }
        };

        private void Form1_Load(object sender, EventArgs e)
        {
            // Устанавливаем значения по умолчанию:
            if (comboBox1.Items.Count > 1 && comboBox2.Items.Count > 1)
            {
                comboBox1.SelectedIndex = 0; // Килограмм
                comboBox2.SelectedIndex = 1; // Грамм
            }

            // Запрещаем ручной ввод текста в выпадающие списки 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

            // Делаем поле результата доступным только для чтения 
            textBox2.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Заменяем точку на запятую, чтобы корректно считывались дробные числа при любой раскладке
            string input = textBox1.Text.Replace('.', ',');

            // Проверяем, введено ли корректное число
            if (!double.TryParse(input, out double inputValue))
            {
                MessageBox.Show("Пожалуйста, введите корректное числовое значение.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, не отрицательное ли число
            if (inputValue < 0)
            {
                MessageBox.Show("Масса не может быть отрицательной.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fromUnit = comboBox1.SelectedItem.ToString();
            string toUnit = comboBox2.SelectedItem.ToString();

            // Переводим исходное значение в килограммы, а затем в целевую единицу
            double valueInKg = inputValue * toKilograms[fromUnit];
            double result = valueInKg / toKilograms[toUnit];

            textBox2.Text = Math.Round(result, 6).ToString();
        }
    }
}