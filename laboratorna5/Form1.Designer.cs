namespace laboratorna5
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
            groupBox1 = new GroupBox();
            btnG = new Button();
            groupBox2 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            lbS = new ListBox();
            lbP = new ListBox();
            groupBox3 = new GroupBox();
            tbK = new TextBox();
            label3 = new Label();
            groupBox4 = new GroupBox();
            btnP = new Button();
            btnB = new Button();
            groupBox5 = new GroupBox();
            lbResult = new Label();
            label4 = new Label();
            groupBox6 = new GroupBox();
            btnS = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnG);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(303, 78);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Генерація масиву";
            // 
            // btnG
            // 
            btnG.Location = new Point(6, 28);
            btnG.Name = "btnG";
            btnG.Size = new Size(291, 32);
            btnG.TabIndex = 0;
            btnG.Text = "Згенерувати масив";
            btnG.UseVisualStyleBackColor = true;
            btnG.Click += btnG_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(lbS);
            groupBox2.Controls.Add(lbP);
            groupBox2.Location = new Point(321, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(372, 519);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(201, 19);
            label2.Name = "label2";
            label2.Size = new Size(163, 21);
            label2.TabIndex = 3;
            label2.Text = "Відсортований масив";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 19);
            label1.Name = "label1";
            label1.Size = new Size(144, 21);
            label1.TabIndex = 2;
            label1.Text = "Початковий масив";
            // 
            // lbS
            // 
            lbS.FormattingEnabled = true;
            lbS.ItemHeight = 21;
            lbS.Location = new Point(197, 43);
            lbS.Name = "lbS";
            lbS.Size = new Size(169, 466);
            lbS.TabIndex = 1;
            // 
            // lbP
            // 
            lbP.FormattingEnabled = true;
            lbP.ItemHeight = 21;
            lbP.Location = new Point(6, 43);
            lbP.Name = "lbP";
            lbP.Size = new Size(169, 466);
            lbP.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(tbK);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(12, 180);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(303, 100);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // tbK
            // 
            tbK.Location = new Point(6, 49);
            tbK.Name = "tbK";
            tbK.Size = new Size(291, 29);
            tbK.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 25);
            label3.Name = "label3";
            label3.Size = new Size(204, 21);
            label3.TabIndex = 0;
            label3.Text = "Введіть ключове значення:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnP);
            groupBox4.Controls.Add(btnB);
            groupBox4.Location = new Point(12, 286);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(303, 119);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            // 
            // btnP
            // 
            btnP.Location = new Point(6, 66);
            btnP.Name = "btnP";
            btnP.Size = new Size(291, 32);
            btnP.TabIndex = 1;
            btnP.Text = "Послідовний пошук";
            btnP.UseVisualStyleBackColor = true;
            btnP.Click += btnP_Click;
            // 
            // btnB
            // 
            btnB.Location = new Point(6, 28);
            btnB.Name = "btnB";
            btnB.Size = new Size(291, 32);
            btnB.TabIndex = 0;
            btnB.Text = "Бінарний пошук";
            btnB.UseVisualStyleBackColor = true;
            btnB.Click += btnB_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(lbResult);
            groupBox5.Controls.Add(label4);
            groupBox5.Location = new Point(12, 411);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(303, 120);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            // 
            // lbResult
            // 
            lbResult.AutoSize = true;
            lbResult.Location = new Point(6, 47);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(0, 21);
            lbResult.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 16);
            label4.Name = "label4";
            label4.Size = new Size(83, 21);
            label4.TabIndex = 0;
            label4.Text = "Результат:";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(btnS);
            groupBox6.Location = new Point(12, 96);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(303, 78);
            groupBox6.TabIndex = 5;
            groupBox6.TabStop = false;
            // 
            // btnS
            // 
            btnS.Location = new Point(6, 28);
            btnS.Name = "btnS";
            btnS.Size = new Size(291, 32);
            btnS.TabIndex = 0;
            btnS.Text = "Сортувати вибором";
            btnS.UseVisualStyleBackColor = true;
            btnS.Click += btnS_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 541);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Лабораторна робота №8. Варіант №2.";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnG;
        private GroupBox groupBox2;
        private ListBox lbP;
        private Label label2;
        private Label label1;
        private ListBox lbS;
        private GroupBox groupBox3;
        private TextBox tbK;
        private Label label3;
        private GroupBox groupBox4;
        private Button btnP;
        private Button btnB;
        private GroupBox groupBox5;
        private Label lbResult;
        private Label label4;
        private GroupBox groupBox6;
        private Button btnS;
    }
}
