namespace NetProjectList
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
            button1 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            label2 = new Label();
            listView1 = new ListView();
            label3 = new Label();
            textBox2 = new TextBox();
            button4 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(14, 14);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(296, 62);
            button1.TabIndex = 0;
            button1.Text = "З'єднання з сервером";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(336, 14);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 25);
            label1.TabIndex = 1;
            label1.Text = "IP-адреса:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(336, 44);
            textBox1.Margin = new Padding(5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(296, 32);
            textBox1.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(14, 99);
            button2.Margin = new Padding(5);
            button2.Name = "button2";
            button2.Size = new Size(618, 38);
            button2.TabIndex = 3;
            button2.Text = "Отримати список процесів";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(14, 147);
            button3.Margin = new Padding(5);
            button3.Name = "button3";
            button3.Size = new Size(618, 38);
            button3.TabIndex = 4;
            button3.Text = "Завершити процес";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(244, 190);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(157, 25);
            label2.TabIndex = 5;
            label2.Text = "Активні процеси";
            // 
            // listView1
            // 
            listView1.Location = new Point(14, 220);
            listView1.Margin = new Padding(5);
            listView1.Name = "listView1";
            listView1.Size = new Size(618, 465);
            listView1.TabIndex = 6;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 690);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(259, 25);
            label3.TabIndex = 7;
            label3.Text = "Шлях до програми (процес):";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(14, 720);
            textBox2.Margin = new Padding(5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(618, 32);
            textBox2.TabIndex = 2;
            // 
            // button4
            // 
            button4.Location = new Point(14, 762);
            button4.Margin = new Padding(5);
            button4.Name = "button4";
            button4.Size = new Size(618, 38);
            button4.TabIndex = 4;
            button4.Text = "Створити новий процес";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(646, 817);
            Controls.Add(label3);
            Controls.Add(listView1);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Мережевий диспетчер задач";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBox1;
        private Button button2;
        private Button button3;
        private Label label2;
        private ListView listView1;
        private Label label3;
        private TextBox textBox2;
        private Button button4;
    }
}
