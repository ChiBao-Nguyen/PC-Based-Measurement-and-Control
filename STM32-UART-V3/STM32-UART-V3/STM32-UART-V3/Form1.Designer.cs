namespace STM32_UART_V3
{
    partial class MainControl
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainControl));
            this.DoThi = new ScottPlot.FormsPlot();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.TextRead = new System.Windows.Forms.TextBox();
            this.Status_Connect = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.Reset_Serial = new System.Windows.Forms.Button();
            this.Connect = new System.Windows.Forms.Button();
            this.BaudRate = new System.Windows.Forms.ComboBox();
            this.ComPort = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Btn_Set = new System.Windows.Forms.Button();
            this.Send = new System.Windows.Forms.Button();
            this.Text_Speed = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.Status_Div = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.Btn_Stop = new System.Windows.Forms.Button();
            this.Btn_RW = new System.Windows.Forms.Button();
            this.Btn_FW = new System.Windows.Forms.Button();
            this.Reset_DoThi = new System.Windows.Forms.Button();
            this.Start_DoThi = new System.Windows.Forms.Button();
            this.Kdd = new System.Windows.Forms.TextBox();
            this.Kii = new System.Windows.Forms.TextBox();
            this.Kpp = new System.Windows.Forms.TextBox();
            this.Mode = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // DoThi
            // 
            this.DoThi.BackColor = System.Drawing.Color.Transparent;
            this.DoThi.Location = new System.Drawing.Point(0, 94);
            this.DoThi.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.DoThi.Name = "DoThi";
            this.DoThi.Size = new System.Drawing.Size(1476, 914);
            this.DoThi.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(645, 46);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(583, 47);
            this.label1.TabIndex = 1;
            this.label1.Text = "ĐIỀU KHIỂN TỐC ĐỘ STM32";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.TextRead);
            this.groupBox1.Controls.Add(this.Status_Connect);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.Reset_Serial);
            this.groupBox1.Controls.Add(this.Connect);
            this.groupBox1.Controls.Add(this.BaudRate);
            this.groupBox1.Controls.Add(this.ComPort);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(1503, 18);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(375, 268);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Serial Port";
            // 
            // TextRead
            // 
            this.TextRead.Enabled = false;
            this.TextRead.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextRead.Location = new System.Drawing.Point(14, 205);
            this.TextRead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TextRead.Name = "TextRead";
            this.TextRead.Size = new System.Drawing.Size(148, 26);
            this.TextRead.TabIndex = 8;
            // 
            // Status_Connect
            // 
            this.Status_Connect.AutoSize = true;
            this.Status_Connect.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Status_Connect.ForeColor = System.Drawing.Color.LimeGreen;
            this.Status_Connect.Location = new System.Drawing.Point(86, 169);
            this.Status_Connect.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Status_Connect.Name = "Status_Connect";
            this.Status_Connect.Size = new System.Drawing.Size(40, 24);
            this.Status_Connect.TabIndex = 7;
            this.Status_Connect.Text = "OK";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(9, 169);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 24);
            this.label9.TabIndex = 6;
            this.label9.Text = "Status:";
            // 
            // Reset_Serial
            // 
            this.Reset_Serial.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Reset_Serial.Location = new System.Drawing.Point(208, 212);
            this.Reset_Serial.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Reset_Serial.Name = "Reset_Serial";
            this.Reset_Serial.Size = new System.Drawing.Size(112, 35);
            this.Reset_Serial.TabIndex = 5;
            this.Reset_Serial.Text = "Reset";
            this.Reset_Serial.UseVisualStyleBackColor = true;
            this.Reset_Serial.Click += new System.EventHandler(this.Reset_Serial_Click);
            // 
            // Connect
            // 
            this.Connect.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Connect.Location = new System.Drawing.Point(174, 165);
            this.Connect.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Connect.Name = "Connect";
            this.Connect.Size = new System.Drawing.Size(182, 35);
            this.Connect.TabIndex = 4;
            this.Connect.Text = "OPEN";
            this.Connect.UseVisualStyleBackColor = true;
            this.Connect.Click += new System.EventHandler(this.Connect_Click);
            // 
            // BaudRate
            // 
            this.BaudRate.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BaudRate.FormattingEnabled = true;
            this.BaudRate.Location = new System.Drawing.Point(174, 105);
            this.BaudRate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BaudRate.Name = "BaudRate";
            this.BaudRate.Size = new System.Drawing.Size(180, 32);
            this.BaudRate.TabIndex = 3;
            // 
            // ComPort
            // 
            this.ComPort.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComPort.FormattingEnabled = true;
            this.ComPort.Location = new System.Drawing.Point(174, 40);
            this.ComPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ComPort.Name = "ComPort";
            this.ComPort.Size = new System.Drawing.Size(180, 32);
            this.ComPort.TabIndex = 2;
            this.ComPort.DropDown += new System.EventHandler(this.ComPort_DropDown);
            this.ComPort.SelectedIndexChanged += new System.EventHandler(this.ComPort_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(9, 111);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 24);
            this.label3.TabIndex = 1;
            this.label3.Text = "BaudRate";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 46);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 24);
            this.label2.TabIndex = 0;
            this.label2.Text = "Port";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.Btn_Set);
            this.groupBox2.Controls.Add(this.Send);
            this.groupBox2.Controls.Add(this.Text_Speed);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.Reset_DoThi);
            this.groupBox2.Controls.Add(this.Start_DoThi);
            this.groupBox2.Controls.Add(this.Kdd);
            this.groupBox2.Controls.Add(this.Kii);
            this.groupBox2.Controls.Add(this.Kpp);
            this.groupBox2.Controls.Add(this.Mode);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(1503, 295);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(375, 734);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Control";
            // 
            // Btn_Set
            // 
            this.Btn_Set.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Set.Location = new System.Drawing.Point(174, 292);
            this.Btn_Set.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Btn_Set.Name = "Btn_Set";
            this.Btn_Set.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Btn_Set.Size = new System.Drawing.Size(182, 35);
            this.Btn_Set.TabIndex = 15;
            this.Btn_Set.Text = "Set";
            this.Btn_Set.UseVisualStyleBackColor = true;
            this.Btn_Set.Click += new System.EventHandler(this.Btn_Set_Click);
            // 
            // Send
            // 
            this.Send.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Send.Location = new System.Drawing.Point(243, 420);
            this.Send.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Send.Name = "Send";
            this.Send.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Send.Size = new System.Drawing.Size(112, 35);
            this.Send.TabIndex = 14;
            this.Send.Text = "Send";
            this.Send.UseVisualStyleBackColor = true;
            this.Send.Click += new System.EventHandler(this.Send_Click);
            // 
            // Text_Speed
            // 
            this.Text_Speed.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Text_Speed.Location = new System.Drawing.Point(174, 368);
            this.Text_Speed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Text_Speed.Name = "Text_Speed";
            this.Text_Speed.Size = new System.Drawing.Size(180, 35);
            this.Text_Speed.TabIndex = 13;
            this.Text_Speed.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Text_Speed.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Text_Speed_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 375);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 24);
            this.label5.TabIndex = 12;
            this.label5.Text = "Speed";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.Status_Div);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.Btn_Stop);
            this.groupBox3.Controls.Add(this.Btn_RW);
            this.groupBox3.Controls.Add(this.Btn_FW);
            this.groupBox3.Location = new System.Drawing.Point(14, 458);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox3.Size = new System.Drawing.Size(352, 146);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Div";
            // 
            // Status_Div
            // 
            this.Status_Div.AutoSize = true;
            this.Status_Div.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Status_Div.ForeColor = System.Drawing.Color.LimeGreen;
            this.Status_Div.Location = new System.Drawing.Point(86, 43);
            this.Status_Div.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Status_Div.Name = "Status_Div";
            this.Status_Div.Size = new System.Drawing.Size(41, 24);
            this.Status_Div.TabIndex = 9;
            this.Status_Div.Text = "FW";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(9, 43);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(78, 24);
            this.label11.TabIndex = 8;
            this.label11.Text = "Status:";
            // 
            // Btn_Stop
            // 
            this.Btn_Stop.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Stop.Location = new System.Drawing.Point(237, 82);
            this.Btn_Stop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Btn_Stop.Name = "Btn_Stop";
            this.Btn_Stop.Size = new System.Drawing.Size(112, 35);
            this.Btn_Stop.TabIndex = 2;
            this.Btn_Stop.Text = "STOP";
            this.Btn_Stop.UseVisualStyleBackColor = true;
            this.Btn_Stop.Click += new System.EventHandler(this.Btn_Stop_Click);
            // 
            // Btn_RW
            // 
            this.Btn_RW.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_RW.Location = new System.Drawing.Point(122, 82);
            this.Btn_RW.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Btn_RW.Name = "Btn_RW";
            this.Btn_RW.Size = new System.Drawing.Size(112, 35);
            this.Btn_RW.TabIndex = 1;
            this.Btn_RW.Text = "RW";
            this.Btn_RW.UseVisualStyleBackColor = true;
            this.Btn_RW.Click += new System.EventHandler(this.Btn_RW_Click);
            // 
            // Btn_FW
            // 
            this.Btn_FW.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_FW.Location = new System.Drawing.Point(3, 82);
            this.Btn_FW.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Btn_FW.Name = "Btn_FW";
            this.Btn_FW.Size = new System.Drawing.Size(112, 35);
            this.Btn_FW.TabIndex = 0;
            this.Btn_FW.Text = "FW";
            this.Btn_FW.UseVisualStyleBackColor = true;
            this.Btn_FW.Click += new System.EventHandler(this.Btn_FW_Click);
            // 
            // Reset_DoThi
            // 
            this.Reset_DoThi.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Reset_DoThi.Location = new System.Drawing.Point(190, 651);
            this.Reset_DoThi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Reset_DoThi.Name = "Reset_DoThi";
            this.Reset_DoThi.Size = new System.Drawing.Size(165, 62);
            this.Reset_DoThi.TabIndex = 10;
            this.Reset_DoThi.Text = "Reset";
            this.Reset_DoThi.UseVisualStyleBackColor = true;
            this.Reset_DoThi.Click += new System.EventHandler(this.Reset_DoThi_Click);
            // 
            // Start_DoThi
            // 
            this.Start_DoThi.BackColor = System.Drawing.Color.LimeGreen;
            this.Start_DoThi.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Start_DoThi.ForeColor = System.Drawing.Color.White;
            this.Start_DoThi.Location = new System.Drawing.Point(15, 651);
            this.Start_DoThi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Start_DoThi.Name = "Start_DoThi";
            this.Start_DoThi.Size = new System.Drawing.Size(165, 62);
            this.Start_DoThi.TabIndex = 9;
            this.Start_DoThi.Text = "Start";
            this.Start_DoThi.UseVisualStyleBackColor = false;
            this.Start_DoThi.Click += new System.EventHandler(this.Start_DoThi_Click);
            // 
            // Kdd
            // 
            this.Kdd.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Kdd.Location = new System.Drawing.Point(174, 240);
            this.Kdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Kdd.Name = "Kdd";
            this.Kdd.Size = new System.Drawing.Size(180, 35);
            this.Kdd.TabIndex = 8;
            this.Kdd.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Kdd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ENTER_PID);
            // 
            // Kii
            // 
            this.Kii.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Kii.Location = new System.Drawing.Point(174, 171);
            this.Kii.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Kii.Name = "Kii";
            this.Kii.Size = new System.Drawing.Size(180, 35);
            this.Kii.TabIndex = 7;
            this.Kii.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Kii.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ENTER_PID);
            // 
            // Kpp
            // 
            this.Kpp.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Kpp.Location = new System.Drawing.Point(174, 102);
            this.Kpp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Kpp.Name = "Kpp";
            this.Kpp.Size = new System.Drawing.Size(180, 35);
            this.Kpp.TabIndex = 6;
            this.Kpp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Kpp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ENTER_PID);
            // 
            // Mode
            // 
            this.Mode.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mode.FormattingEnabled = true;
            this.Mode.Location = new System.Drawing.Point(174, 32);
            this.Mode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Mode.Name = "Mode";
            this.Mode.Size = new System.Drawing.Size(180, 37);
            this.Mode.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(9, 248);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 24);
            this.label8.TabIndex = 4;
            this.label8.Text = "Kd";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(9, 178);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 24);
            this.label7.TabIndex = 3;
            this.label7.Text = "Ki";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 109);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 24);
            this.label6.TabIndex = 2;
            this.label6.Text = "Kp";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(9, 40);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "Mode";
            // 
            // MainControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1896, 1048);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DoThi);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainControl";
            this.Text = "Control";
            this.Load += new System.EventHandler(this.MainControl_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ScottPlot.FormsPlot DoThi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox BaudRate;
        private System.Windows.Forms.ComboBox ComPort;
        private System.Windows.Forms.TextBox Kdd;
        private System.Windows.Forms.TextBox Kii;
        private System.Windows.Forms.TextBox Kpp;
        private System.Windows.Forms.ComboBox Mode;
        private System.Windows.Forms.Button Start_DoThi;
        private System.Windows.Forms.Button Reset_Serial;
        private System.Windows.Forms.Button Connect;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button Reset_DoThi;
        private System.Windows.Forms.Button Send;
        private System.Windows.Forms.TextBox Text_Speed;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button Btn_Stop;
        private System.Windows.Forms.Button Btn_RW;
        private System.Windows.Forms.Button Btn_FW;
        private System.Windows.Forms.Label Status_Connect;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label Status_Div;
        private System.Windows.Forms.Label label11;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button Btn_Set;
        private System.Windows.Forms.TextBox TextRead;
    }
}

