namespace TruecastReciever
{
    partial class WinFormTrigger
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            cmbComPort = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            texton = new TextBox();
            textoff = new TextBox();
            label4 = new Label();
            textduration = new TextBox();
            label5 = new Label();
            lblPresetId = new Label();
            label6 = new Label();
            textpreset = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 52);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "Com Port";
            // 
            // cmbComPort
            // 
            cmbComPort.FormattingEnabled = true;
            cmbComPort.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8" });
            cmbComPort.Location = new Point(108, 44);
            cmbComPort.Name = "cmbComPort";
            cmbComPort.Size = new Size(121, 23);
            cmbComPort.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 87);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 2;
            label2.Text = "Trigger On";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 119);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 3;
            label3.Text = "Trigger Off";
            // 
            // texton
            // 
            texton.Location = new Point(108, 79);
            texton.Name = "texton";
            texton.Size = new Size(118, 23);
            texton.TabIndex = 4;
            // 
            // textoff
            // 
            textoff.Location = new Point(107, 116);
            textoff.Name = "textoff";
            textoff.Size = new Size(119, 23);
            textoff.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 151);
            label4.Name = "label4";
            label4.Size = new Size(80, 15);
            label4.TabIndex = 6;
            label4.Text = "Duration (ms)";
            // 
            // textduration
            // 
            textduration.Location = new Point(113, 151);
            textduration.Name = "textduration";
            textduration.Size = new Size(113, 23);
            textduration.TabIndex = 7;
            textduration.TextChanged += textBox3_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 13);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 8;
            label5.Text = "Preset ID";
            // 
            // lblPresetId
            // 
            lblPresetId.AutoSize = true;
            lblPresetId.Location = new Point(108, 10);
            lblPresetId.Name = "lblPresetId";
            lblPresetId.Size = new Size(38, 15);
            lblPresetId.TabIndex = 9;
            lblPresetId.Text = "label6";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(24, 191);
            label6.Name = "label6";
            label6.Size = new Size(39, 15);
            label6.TabIndex = 10;
            label6.Text = "Preset";
            // 
            // textpreset
            // 
            textpreset.Location = new Point(107, 187);
            textpreset.Name = "textpreset";
            textpreset.Size = new Size(119, 23);
            textpreset.TabIndex = 11;
            // 
            // WinFormTrigger
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(511, 278);
            Controls.Add(textpreset);
            Controls.Add(label6);
            Controls.Add(lblPresetId);
            Controls.Add(label5);
            Controls.Add(textduration);
            Controls.Add(label4);
            Controls.Add(textoff);
            Controls.Add(texton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbComPort);
            Controls.Add(label1);
            Name = "WinFormTrigger";
            Text = "Trigger Config";
            Load += WinFormTrigger_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbComPort;
        private Label label2;
        private Label label3;
        private TextBox texton;
        private TextBox textoff;
        private Label label4;
        private TextBox textduration;
        private Label label5;
        private Label lblPresetId;
        private Label label6;
        private TextBox textpreset;
    }
}