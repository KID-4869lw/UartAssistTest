namespace WindowsFormsApp2
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.serialPort = new System.IO.Ports.SerialPort(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnserial = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cbBaudRate = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbPort = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.butnClear = new System.Windows.Forms.Button();
            this.richTextBoxRecv = new System.Windows.Forms.RichTextBox();
            this.radioBtnHEX = new System.Windows.Forms.RadioButton();
            this.radioButnASCII = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radioBtnHEX_Send = new System.Windows.Forms.RadioButton();
            this.radioBtnASCII_Send = new System.Windows.Forms.RadioButton();
            this.btnSend = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxTime = new System.Windows.Forms.TextBox();
            this.checkBoxTime = new System.Windows.Forms.CheckBox();
            this.textBoxSend = new System.Windows.Forms.TextBox();
            this.sendTimer = new System.Windows.Forms.Timer(this.components);
            this.DisplayTimer = new System.Windows.Forms.Timer(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnserial);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cbBaudRate);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cbPort);
            this.groupBox1.Location = new System.Drawing.Point(70, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(659, 64);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "串口设置";
            // 
            // btnserial
            // 
            this.btnserial.Location = new System.Drawing.Point(517, 22);
            this.btnserial.Name = "btnserial";
            this.btnserial.Size = new System.Drawing.Size(136, 30);
            this.btnserial.TabIndex = 4;
            this.btnserial.Text = "打开串口";
            this.btnserial.UseVisualStyleBackColor = true;
            this.btnserial.Click += new System.EventHandler(this.btnserial_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(244, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "波特率";
            // 
            // cbBaudRate
            // 
            this.cbBaudRate.FormattingEnabled = true;
            this.cbBaudRate.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.cbBaudRate.Location = new System.Drawing.Point(302, 22);
            this.cbBaudRate.Name = "cbBaudRate";
            this.cbBaudRate.Size = new System.Drawing.Size(121, 23);
            this.cbBaudRate.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "串口号";
            // 
            // cbPort
            // 
            this.cbPort.FormattingEnabled = true;
            this.cbPort.Location = new System.Drawing.Point(76, 22);
            this.cbPort.Name = "cbPort";
            this.cbPort.Size = new System.Drawing.Size(144, 23);
            this.cbPort.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.butnClear);
            this.groupBox2.Controls.Add(this.richTextBoxRecv);
            this.groupBox2.Controls.Add(this.radioBtnHEX);
            this.groupBox2.Controls.Add(this.radioButnASCII);
            this.groupBox2.Location = new System.Drawing.Point(70, 97);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(659, 230);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "接收";
            // 
            // butnClear
            // 
            this.butnClear.Location = new System.Drawing.Point(517, 194);
            this.butnClear.Name = "butnClear";
            this.butnClear.Size = new System.Drawing.Size(136, 30);
            this.butnClear.TabIndex = 5;
            this.butnClear.Text = "清除窗口";
            this.butnClear.UseVisualStyleBackColor = true;
            this.butnClear.Click += new System.EventHandler(this.butnClear_Click);
            // 
            // richTextBoxRecv
            // 
            this.richTextBoxRecv.BackColor = System.Drawing.SystemColors.Window;
            this.richTextBoxRecv.Location = new System.Drawing.Point(21, 25);
            this.richTextBoxRecv.Name = "richTextBoxRecv";
            this.richTextBoxRecv.ReadOnly = true;
            this.richTextBoxRecv.Size = new System.Drawing.Size(632, 161);
            this.richTextBoxRecv.TabIndex = 4;
            this.richTextBoxRecv.Text = "";
            // 
            // radioBtnHEX
            // 
            this.radioBtnHEX.AutoSize = true;
            this.radioBtnHEX.Location = new System.Drawing.Point(111, 200);
            this.radioBtnHEX.Name = "radioBtnHEX";
            this.radioBtnHEX.Size = new System.Drawing.Size(52, 19);
            this.radioBtnHEX.TabIndex = 3;
            this.radioBtnHEX.TabStop = true;
            this.radioBtnHEX.Text = "HEX";
            this.radioBtnHEX.UseVisualStyleBackColor = true;
            // 
            // radioButnASCII
            // 
            this.radioButnASCII.AutoSize = true;
            this.radioButnASCII.Location = new System.Drawing.Point(21, 200);
            this.radioButnASCII.Name = "radioButnASCII";
            this.radioButnASCII.Size = new System.Drawing.Size(68, 19);
            this.radioButnASCII.TabIndex = 2;
            this.radioButnASCII.TabStop = true;
            this.radioButnASCII.Text = "ASCII";
            this.radioButnASCII.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radioBtnHEX_Send);
            this.groupBox3.Controls.Add(this.radioBtnASCII_Send);
            this.groupBox3.Controls.Add(this.btnSend);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.textBoxTime);
            this.groupBox3.Controls.Add(this.checkBoxTime);
            this.groupBox3.Controls.Add(this.textBoxSend);
            this.groupBox3.Location = new System.Drawing.Point(70, 333);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(659, 105);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "发送";
            // 
            // radioBtnHEX_Send
            // 
            this.radioBtnHEX_Send.AutoSize = true;
            this.radioBtnHEX_Send.Location = new System.Drawing.Point(111, 68);
            this.radioBtnHEX_Send.Name = "radioBtnHEX_Send";
            this.radioBtnHEX_Send.Size = new System.Drawing.Size(52, 19);
            this.radioBtnHEX_Send.TabIndex = 6;
            this.radioBtnHEX_Send.TabStop = true;
            this.radioBtnHEX_Send.Text = "HEX";
            this.radioBtnHEX_Send.UseVisualStyleBackColor = true;
            // 
            // radioBtnASCII_Send
            // 
            this.radioBtnASCII_Send.AutoSize = true;
            this.radioBtnASCII_Send.Location = new System.Drawing.Point(21, 68);
            this.radioBtnASCII_Send.Name = "radioBtnASCII_Send";
            this.radioBtnASCII_Send.Size = new System.Drawing.Size(68, 19);
            this.radioBtnASCII_Send.TabIndex = 6;
            this.radioBtnASCII_Send.TabStop = true;
            this.radioBtnASCII_Send.Text = "ASCII";
            this.radioBtnASCII_Send.UseVisualStyleBackColor = true;
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(517, 61);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(136, 30);
            this.btnSend.TabIndex = 5;
            this.btnSend.Text = "发送";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(370, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "ms";
            // 
            // textBoxTime
            // 
            this.textBoxTime.Location = new System.Drawing.Point(264, 66);
            this.textBoxTime.Name = "textBoxTime";
            this.textBoxTime.Size = new System.Drawing.Size(100, 25);
            this.textBoxTime.TabIndex = 2;
            this.textBoxTime.TextChanged += new System.EventHandler(this.textBoxTime_TextChanged);
            // 
            // checkBoxTime
            // 
            this.checkBoxTime.AutoSize = true;
            this.checkBoxTime.Location = new System.Drawing.Point(169, 69);
            this.checkBoxTime.Name = "checkBoxTime";
            this.checkBoxTime.Size = new System.Drawing.Size(89, 19);
            this.checkBoxTime.TabIndex = 1;
            this.checkBoxTime.Text = "循环周期";
            this.checkBoxTime.UseVisualStyleBackColor = true;
            // 
            // textBoxSend
            // 
            this.textBoxSend.Location = new System.Drawing.Point(21, 25);
            this.textBoxSend.Name = "textBoxSend";
            this.textBoxSend.Size = new System.Drawing.Size(632, 25);
            this.textBoxSend.TabIndex = 0;
            // 
            // sendTimer
            // 
            this.sendTimer.Tick += new System.EventHandler(this.sendTimer_Tick);
            // 
            // DisplayTimer
            // 
            this.DisplayTimer.Tick += new System.EventHandler(this.DisplayTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.IO.Ports.SerialPort serialPort;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnserial;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbBaudRate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbPort;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioBtnHEX;
        private System.Windows.Forms.RadioButton radioButnASCII;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxTime;
        private System.Windows.Forms.CheckBox checkBoxTime;
        private System.Windows.Forms.TextBox textBoxSend;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.RichTextBox richTextBoxRecv;
        private System.Windows.Forms.Button butnClear;
        private System.Windows.Forms.RadioButton radioBtnHEX_Send;
        private System.Windows.Forms.RadioButton radioBtnASCII_Send;
        private System.Windows.Forms.Timer sendTimer;
        private System.Windows.Forms.Timer DisplayTimer;
    }
}

