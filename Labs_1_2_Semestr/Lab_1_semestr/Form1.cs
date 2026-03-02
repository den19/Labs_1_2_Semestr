namespace Lab_1_semestr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем текст из обоих полей
                string text1 = textBox1.Text ?? string.Empty;
                string text2 = textBox2.Text ?? string.Empty;

                // Объединяем текст
                string combinedText = text1 + text2;

                // Подсчитываем символы
                int count = 0;
                foreach (char c in combinedText)
                {
                    if (c == '#' || c == '@' || c == '$')
                    {
                        count++;
                    }
                }

                // Выводим результат
                label4.Text = $"Найдено символов: {count}";
                label4.ForeColor = System.Drawing.Color.Blue;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
