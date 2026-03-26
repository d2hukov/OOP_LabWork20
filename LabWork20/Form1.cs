using System;
using System.Globalization;
using System.Windows.Forms;

namespace LabWork20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Parse(txtA.Text, "a");
                double b = Parse(txtB.Text, "b");
                double c = Parse(txtC.Text, "c");

                if (a == 0)
                    throw new ArgumentException("a не може дорівнювати 0 (це не квадратне рівняння)");

                double D = b * b - 4 * a * c;

                if (D > 0)
                {
                    double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(D)) / (2 * a);

                    lblResult.Text = $"x1 = {x1}, x2 = {x2}";
                }
                else if (D == 0)
                {
                    double x = -b / (2 * a);
                    lblResult.Text = $"x = {x}";
                }
                else
                {
                    lblResult.Text = "Дійсних коренів немає";
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Помилка введення",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            lblResult.Text = "Результат:";
        }

        private double Parse(string input, string name)
        {
            input = input.Trim().Replace(',', '.');

            if (string.IsNullOrWhiteSpace(input))
                throw new FormatException($"Поле {name} порожнє");

            if (!double.TryParse(input, NumberStyles.Any,
                CultureInfo.InvariantCulture, out double value))
                throw new FormatException($"Поле {name} повинно бути числом");

            return value;
        }
    }
}