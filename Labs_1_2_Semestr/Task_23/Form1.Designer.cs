namespace Task_23
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxMonth = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // textBoxMonth
            // 
            textBoxMonth.Location = new Point(153, 89);
            textBoxMonth.Name = "textBoxMonth";
            textBoxMonth.Size = new Size(111, 27);
            textBoxMonth.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(34, 152);
            button1.Name = "button1";
            button1.Size = new Size(113, 29);
            button1.TabIndex = 1;
            button1.Text = "Время года";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 28);
            label1.Name = "label1";
            label1.Size = new Size(394, 40);
            label1.TabIndex = 2;
            label1.Text = "Вывести при помощи MessageBox() название времени\r\nгода, в зависимости от введенного номера месяца\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 96);
            label2.Name = "label2";
            label2.Size = new Size(115, 20);
            label2.TabIndex = 3;
            label2.Text = "Номер месяца:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(textBoxMonth);
            Name = "Form1";
            Text = "Семестр 1 Задание 23";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxMonth;
        private Button button1;
        private Label label1;
        private Label label2;
    }
}
