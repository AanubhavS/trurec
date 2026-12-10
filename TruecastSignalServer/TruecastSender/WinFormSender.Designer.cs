namespace TruecastSender
{
    partial class WinFormSender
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
            btnstart = new Button();
            label2 = new Label();
            lstClients = new ListBox();
            btnStop = new Button();
            lblSigIP = new Label();
            txtSigIP = new TextBox();
            button1 = new Button();
            listBox1 = new ListBox();
            groupBox1 = new GroupBox();
            listBox2 = new ListBox();
            button3 = new Button();
            textBox1 = new TextBox();
            button2 = new Button();
            textBox2 = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.Chocolate;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(183, 32);
            label1.TabIndex = 0;
            label1.Text = "Truecast Sender";
            // 
            // btnstart
            // 
            btnstart.BackColor = Color.FromArgb(128, 255, 128);
            btnstart.Enabled = false;
            btnstart.Location = new Point(9, 48);
            btnstart.Name = "btnstart";
            btnstart.Size = new Size(138, 39);
            btnstart.TabIndex = 1;
            btnstart.Text = "Start ";
            btnstart.UseVisualStyleBackColor = false;
            btnstart.Click += btnstart_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(567, 80);
            label2.Name = "label2";
            label2.Size = new Size(104, 15);
            label2.TabIndex = 2;
            label2.Text = "Connected Clients";
            // 
            // lstClients
            // 
            lstClients.Enabled = false;
            lstClients.FormattingEnabled = true;
            lstClients.ItemHeight = 15;
            lstClients.Location = new Point(567, 98);
            lstClients.Name = "lstClients";
            lstClients.Size = new Size(209, 259);
            lstClients.TabIndex = 3;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.FromArgb(255, 192, 192);
            btnStop.Location = new Point(641, 398);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(135, 40);
            btnStop.TabIndex = 4;
            btnStop.Text = "Close";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // lblSigIP
            // 
            lblSigIP.AutoSize = true;
            lblSigIP.Location = new Point(439, 25);
            lblSigIP.Name = "lblSigIP";
            lblSigIP.Size = new Size(94, 15);
            lblSigIP.TabIndex = 5;
            lblSigIP.Text = "Signalling Server";
            // 
            // txtSigIP
            // 
            txtSigIP.Location = new Point(548, 20);
            txtSigIP.Name = "txtSigIP";
            txtSigIP.Size = new Size(166, 23);
            txtSigIP.TabIndex = 6;
            txtSigIP.Text = "localhost";
            // 
            // button1
            // 
            button1.Location = new Point(728, 25);
            button1.Name = "button1";
            button1.Size = new Size(60, 23);
            button1.TabIndex = 7;
            button1.Text = "Connect";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.Enabled = false;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(19, 377);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(548, 64);
            listBox1.TabIndex = 8;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(listBox2);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(383, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(161, 243);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Trigger Map";
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 15;
            listBox2.Location = new Point(14, 57);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(127, 169);
            listBox2.TabIndex = 2;
            // 
            // button3
            // 
            button3.Location = new Point(118, 28);
            button3.Name = "button3";
            button3.Size = new Size(37, 23);
            button3.TabIndex = 1;
            button3.Text = "Add";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(14, 27);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(95, 23);
            textBox1.TabIndex = 0;
            textBox1.Text = "1=RLY1";
            // 
            // button2
            // 
            button2.Location = new Point(463, 348);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 10;
            button2.Text = "Test";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(390, 346);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(49, 23);
            textBox2.TabIndex = 11;
            textBox2.Text = "1";
            // 
            // WinFormSender
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox2);
            Controls.Add(button2);
            Controls.Add(groupBox1);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(txtSigIP);
            Controls.Add(lblSigIP);
            Controls.Add(btnStop);
            Controls.Add(lstClients);
            Controls.Add(label2);
            Controls.Add(btnstart);
            Controls.Add(label1);
            Name = "WinFormSender";
            Text = "TruecastSender";
            FormClosed += WinFormSender_FormClosed;
            Load += WinFormSender_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnstart;
        private Label label2;
        private ListBox lstClients;
        private Button btnStop;
        private Label lblSigIP;
        private TextBox txtSigIP;
        private Button button1;
        private ListBox listBox1;
        private GroupBox groupBox1;
        private ListBox listBox2;
        private Button button3;
        private TextBox textBox1;
        private Button button2;
        private TextBox textBox2;
    }
}
