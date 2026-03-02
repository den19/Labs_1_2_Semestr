using System.Text;

namespace Task_16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string GetEvenNumbers()
        {
            var result = new StringBuilder();

            for (int i = 2; i <= 100; i += 2)
            {
                result.Append(i);

                if (i < 100)
                {
                    result.Append(", ");
                }
            }

            return result.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = GetEvenNumbers();
        }
    }
}
