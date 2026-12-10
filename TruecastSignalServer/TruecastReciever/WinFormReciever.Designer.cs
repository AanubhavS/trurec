namespace TruecastReciever
{
    partial class WinFormReciever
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
            label1 = new Label();
            btnStart = new Button();
            btnStop = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            grpPreset = new GroupBox();
            panel1 = new Panel();
            button3 = new Button();
            button2 = new Button();
            grpPreset.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(0, 0, 192);
            label1.Location = new Point(16, 15);
            label1.Name = "label1";
            label1.Size = new Size(197, 32);
            label1.TabIndex = 0;
            label1.Text = "Truecast Reciever";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(128, 255, 128);
            btnStart.Location = new Point(16, 94);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 1;
            btnStart.Text = "Sart";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.FromArgb(255, 192, 192);
            btnStop.Location = new Point(119, 94);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 2;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(419, 32);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 3;
            label2.Text = "Signalling Server";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(529, 29);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(135, 23);
            textBox1.TabIndex = 4;
            textBox1.Text = "localhost";
            // 
            // button1
            // 
            button1.Location = new Point(670, 29);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "Connect";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // grpPreset
            // 
            grpPreset.Controls.Add(panel1);
            grpPreset.Location = new Point(453, 94);
            grpPreset.Name = "grpPreset";
            grpPreset.Size = new Size(335, 75);
            grpPreset.TabIndex = 6;
            grpPreset.TabStop = false;
            grpPreset.Text = "Trigger Preset";
            grpPreset.Enter += grpPreset_Enter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(11, 23);
            panel1.Name = "panel1";
            panel1.Size = new Size(315, 38);
            panel1.TabIndex = 0;
            // 
            // button3
            // 
            button3.Location = new Point(55, 3);
            button3.Name = "button3";
            button3.Size = new Size(46, 30);
            button3.TabIndex = 1;
            button3.Text = "2";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button2_Click;
            // 
            // button2
            // 
            button2.Location = new Point(3, 3);
            button2.Name = "button2";
            button2.Size = new Size(46, 30);
            button2.TabIndex = 0;
            button2.Text = "1";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // WinFormReciever
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpPreset);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(label1);
            Name = "WinFormReciever";
            Text = "Truecast Reciever";
            FormClosing += WinFormReciever_FormClosing;
            Load += WinFormReciever_Load;
            grpPreset.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnStart;
        private Button btnStop;
        private Label label2;
        private TextBox textBox1;
        private Button button1;
        private GroupBox grpPreset;
        private Panel panel1;
        private Button button2;
        private Button button3;
    }
}
