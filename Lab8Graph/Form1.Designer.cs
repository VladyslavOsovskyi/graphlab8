namespace Lab8Graph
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
            picBox = new PictureBox();
            btnBeze = new Button();
            btnErmit = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picBox).BeginInit();
            SuspendLayout();
            // 
            // picBox
            // 
            picBox.Location = new Point(-2, 104);
            picBox.Name = "picBox";
            picBox.Size = new Size(801, 344);
            picBox.TabIndex = 0;
            picBox.TabStop = false;
            // 
            // btnBeze
            // 
            btnBeze.Location = new Point(673, 12);
            btnBeze.Name = "btnBeze";
            btnBeze.Size = new Size(94, 29);
            btnBeze.TabIndex = 1;
            btnBeze.Text = "DrawBeze";
            btnBeze.UseVisualStyleBackColor = true;
            btnBeze.Click += btnBeze_Click;
            // 
            // btnErmit
            // 
            btnErmit.Location = new Point(673, 47);
            btnErmit.Name = "btnErmit";
            btnErmit.Size = new Size(94, 29);
            btnErmit.TabIndex = 2;
            btnErmit.Text = "DrawErmit";
            btnErmit.UseVisualStyleBackColor = true;
            btnErmit.Click += btnErmit_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(110, 14);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(76, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(110, 60);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(76, 27);
            textBox2.TabIndex = 4;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(227, 14);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(76, 27);
            textBox3.TabIndex = 6;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(227, 60);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(76, 27);
            textBox4.TabIndex = 5;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(357, 14);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(76, 27);
            textBox5.TabIndex = 8;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(357, 60);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(76, 27);
            textBox6.TabIndex = 7;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(474, 14);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(76, 27);
            textBox7.TabIndex = 10;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(474, 60);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(76, 27);
            textBox8.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox7);
            Controls.Add(textBox8);
            Controls.Add(textBox5);
            Controls.Add(textBox6);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(btnErmit);
            Controls.Add(btnBeze);
            Controls.Add(picBox);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picBox;
        private Button btnBeze;
        private Button btnErmit;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
    }
}
