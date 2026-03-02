namespace Task_23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string GetSeason(int month)
        {
            switch (month)
            {
                case 12:
                case 1:
                case 2:
                    return "Зима";
                case 3:
                case 4:
                case 5:
                    return "Весна";
                case 6:
                case 7:
                case 8:
                    return "Лето";
                case 9:
                case 10:
                case 11:
                    return "Осень";
                default:
                    return null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(textBoxMonth.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер месяца!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Попытка преобразования в число
            if (int.TryParse(textBoxMonth.Text, out int month))
            {
                string season = GetSeason(month);

                if (season != null)
                {
                    MessageBox.Show($"Время года: {season}", "Результат",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Некорректный номер месяца. Введите число от 1 до 12.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите корректное число!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
