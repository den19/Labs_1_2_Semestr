namespace Lab_1_semestr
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
            textBox1 = new TextBox();
            button1 = new Button();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(47, 101);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(706, 32);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(283, 293);
            button1.Name = "button1";
            button1.Size = new Size(224, 29);
            button1.TabIndex = 1;
            button1.Text = "Количество символов #, @, $";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(47, 212);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(706, 31);
            textBox2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 62);
            label1.Name = "label1";
            label1.Size = new Size(139, 20);
            label1.TabIndex = 3;
            label1.Text = "Входные данные 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 176);
            label2.Name = "label2";
            label2.Size = new Size(139, 20);
            label2.TabIndex = 4;
            label2.Text = "Входные данные 2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 330);
            label4.Name = "label4";
            label4.Size = new Size(21, 20);
            label4.TabIndex = 6;
            label4.Text = "__";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(87, 18);
            label3.Name = "label3";
            label3.Size = new Size(641, 20);
            label3.TabIndex = 7;
            label3.Text = " Даны 2 текстовых поля и кнопка. Подсчитать общее вхождение символов #, @, $ в тексте.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Семестр 1 Задание 15";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label3;
    }
}
