using ScottPlot.Plottable;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ScottPlot;
using System.Diagnostics;
using ScottPlot.Plottable;
using ScottPlot.Drawing.Colormaps;

namespace STM32_UART_V3
{
    public partial class MainControl : Form
    {
        private System.Windows.Forms.Timer uartWatchdogTimer;
        private DateTime lastReceivedTime;
        private bool alreadyConnected = false;

        private SerialPort serialPort = new SerialPort();
        private bool statusConnect = false;
        private bool statusConnectSerial = false;
        private bool statusRead = false;
        private bool statusReadString = false;

        private int currentTargetSpeed = 0;

        private double[] data = new double[1000];
        private int dataIndex = 0;
        private SignalPlot signalPlot;
        private List<double> plotData = new List<double>();
        private List<double> referenceData = new List<double>();

        private System.Windows.Forms.Timer connectCheckTimer;
        private bool statusConnected = false;
        private DateTime lastReceivedOKTime = DateTime.MinValue;
        private int CouterConnect;

        public MainControl()
        {
            InitializeComponent();

            DoThi.Plot.XLabel("Time (ms)");
            DoThi.Plot.YLabel("Speed (RPM)");

            groupBox2.Visible = false;


            UpdateComPorts();
        }

        private void MainControl_Load(object sender, EventArgs e)
        {
            if (statusConnect == true)
            {
                uartWatchdogTimer = new System.Windows.Forms.Timer();
                uartWatchdogTimer.Interval = 600;
                uartWatchdogTimer.Tick += UartWatchdogTimer_Tick;
                uartWatchdogTimer.Start(); 
            }
            connectCheckTimer = new System.Windows.Forms.Timer();
            connectCheckTimer.Interval = 500; // 500ms
            connectCheckTimer.Tick += ConnectCheckTimer_Tick;
            connectCheckTimer.Start();


            lastReceivedTime = DateTime.Now;

            this.KeyPreview = true;
            this.KeyDown += MainControl_KeyDown;

        }

        private void Reset_DoThi_Click(object sender, EventArgs e)
        {
            plotData.Clear();
            referenceData.Clear();
            dataIndex = 0;

            DoThi.Plot.Clear();
            DoThi.Plot.XLabel("Time (ms)");
            DoThi.Plot.YLabel("Value (RPM)");
            DoThi.Refresh();

            statusRead = false;
            groupBox2.Visible = false;
            Start_DoThi.Text = "Start";
            Start_DoThi.BackColor = Color.LimeGreen;
        }

        private void Start_DoThi_Click(object sender, EventArgs e)
        {
            if ((statusConnectSerial == true) && (serialPort.IsOpen))
            {
                statusRead = !statusRead;
                Start_DoThi.Text = statusRead ? "Stop" : "Start";
                Start_DoThi.BackColor = statusRead ? Color.Red : Color.LimeGreen;
                if (statusRead != false)
                {
                    serialPort.Write("START\n\r");
                }
                else
                {
                    serialPort.Write("STOP\n\r");
                }

                if (currentTargetSpeed <= 0)
                {
                    currentTargetSpeed = 0;
                }
            }
            else
            {
                if (serialPort.IsOpen)
                {
                    MessageBox.Show("Lỗi kết nối ComPort hoặc BaudRate không đúng!!");
                    Connect.Text = "OPEN";
                    statusConnect = false;
                    serialPort.Close();
                    MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);
                }
                else
                {
                    MessageBox.Show("Lỗi chưa kết nối ComPort!!");
                }
            }
        }
        private void UpdateComPorts()
        {
            Reset_Serial.Visible = false;
            List<string> Baudrate = new List<string> { "9600", "115200" };
            BaudRate.DataSource = Baudrate;
            List<string> modes = new List<string> { "NONE", "PID" };
            Mode.DataSource = modes;
            Status_Connect.Text = "ERROR";
            Status_Connect.ForeColor = Color.Red;
            try
            {
                var ports = SerialPort.GetPortNames()
                    .OrderBy(p => int.Parse(System.Text.RegularExpressions.Regex.Match(p, @"\d+").Value))
                    .ToArray();

                ComPort.DataSource = ports;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi quét các cổng COM: " + ex.Message);
            }
        }

        private void Reset_Serial_Click(object sender, EventArgs e)
        {
            if (statusConnect)
            {
                statusConnect = false;
                groupBox2.Visible = false;
                serialPort.Close();
                Connect.Text = "OPEN";
                Status_Connect.Text = "ERROR";
                Status_Connect.ForeColor = Color.Red;
                MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);

            }

            statusRead = false;
            Start_DoThi.Text = "Start";
            Start_DoThi.BackColor = Color.LimeGreen;

            ComPort.DataSource = null;
            UpdateComPorts();
        }

        private void Connect_Click(object sender, EventArgs e)
        {
            if (statusConnect == true)
            {
                statusConnect = false;
                serialPort.Close();
                Connect.Text = "OPEN";
                groupBox2.Visible = false;
                MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);

                Status_Connect.Text = "ERROR";
                Status_Connect.ForeColor = Color.Red;
                statusRead = false;
                Start_DoThi.Text = "Start";
                Start_DoThi.BackColor = Color.LimeGreen;
            }
            else
            {
                try
                {
                    serialPort.PortName = ComPort.SelectedItem.ToString();
                    serialPort.BaudRate = int.Parse(BaudRate.SelectedItem.ToString());
                    serialPort.Parity = Parity.None;
                    serialPort.DataBits = 8;
                    serialPort.StopBits = StopBits.One;
                    serialPort.Open();
                    serialPort.DataReceived += SerialPort_DataReceived;

                    serialPort.Write("CONNECT\n\r");
                    groupBox2.Visible = true;
                    statusConnect = true;
                    statusConnectSerial = true;
                    if (statusConnectSerial == true)
                    {
                        Connect.Text = "CLONE";
                        Status_Connect.Text = "OK";
                        Status_Connect.ForeColor = Color.LimeGreen;
                        MessageBox.Show("Đã kết nối " + serialPort.PortName);
                    }
                }
                catch (Exception ex)
                {
                    UpdateComPorts();
                    statusConnect = false;
                    serialPort.Close();
                    Connect.Text = "OPEN";
                    Status_Connect.Text = "ERROR";
                    //Status_Connect.ForeColor = Color.Red;
                    MessageBox.Show("Lỗi kết nối: " + ex.Message);
                }
            }
        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string line = serialPort.ReadLine();
                string trimmedLine = line.Trim();

                //if ((trimmedLine == "OK") && (alreadyConnected == false))
                //{
                //    alreadyConnected = true;
                //    statusConnect = true;
                //    statusConnectSerial = true;

                //    if (statusConnectSerial == true)
                //    {
                //        Connect.Text = "CLONE";
                //        Status_Connect.Text = "OK";
                //        Status_Connect.ForeColor = Color.LimeGreen;
                //        MessageBox.Show("Đã kết nối " + serialPort.PortName);
                //    }
                //    string dataToSend = currentTargetSpeed.ToString() + "\r\n";
                //    byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                //    serialPort.Write(buffer, 0, buffer.Length);

                //    return;
                //}
                string[] parts = trimmedLine.Split(' ');
                if (parts.Length == 3 &&
                    double.TryParse(parts[0], out double val1) &&
                    double.TryParse(parts[1], out double val2) &&
                    double.TryParse(parts[2], out double val3))
                {
                    Kpp.Text = val1.ToString("F3");
                    Kii.Text = val2.ToString("F3");
                    Kdd.Text = val3.ToString("F3");
                }

                if (double.TryParse(line.Trim(), out double temp))
                {
                    lastReceivedTime = DateTime.Now;

                    this.Invoke((MethodInvoker)delegate
                    {
                        TextRead.Text = temp.ToString() + Environment.NewLine;

                        if (statusRead)
                        {
                            if (int.TryParse(Text_Speed.Text, out int speed))
                            {
                                string dataToSend = speed.ToString() + "\r\n";
                                byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                                serialPort.Write(buffer, 0, buffer.Length);
                            }

                            plotData.Add(temp);
                            //if (plotData.Count > 50)
                            //    plotData.RemoveAt(0);

                            // Dữ liệu tham chiếu từ TextBox
                            referenceData.Add(currentTargetSpeed);
                            //if (referenceData.Count > 50)
                            //{ 
                            //    referenceData.RemoveAt(0); 
                            //}

                            dataIndex++;
                            double[] xs = Enumerable.Range(dataIndex - plotData.Count + 1, plotData.Count).Select(i => (double)i).ToArray();

                            double[] ys_uart = plotData.ToArray();
                            double[] ys_ref = referenceData.ToArray();

                            DoThi.Plot.Clear();

                            DoThi.Plot.AddScatter(xs, ys_uart, color: Color.Blue, label: "UART");

                            if (ys_ref.Length == xs.Length)
                            { 
                                DoThi.Plot.AddScatter(xs, ys_ref, color: Color.OrangeRed, lineStyle: LineStyle.Dash, label: "Target Speed"); 
                            }

                            DoThi.Plot.Legend(true, Alignment.UpperRight);
                            DoThi.Plot.XLabel("Time (ms)");
                            DoThi.Plot.YLabel("Speed (RPM)");
                            DoThi.Plot.SetAxisLimits(xMin: xs.First(), xMax: xs.Last() + 1);
                            DoThi.Refresh();
                            statusConnected = true;
                            //statusConnectSerial = true;
                        }

                    });
                }
            }
            catch
            {
                // ignore lỗi
            }
        }

        private void UartWatchdogTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan timeSinceLastReceive = DateTime.Now - lastReceivedTime;
            statusConnected = false;

            if (timeSinceLastReceive.TotalSeconds > 1)
            {
                Status_Connect.Text = "ERROR";
                Status_Connect.ForeColor = Color.Red;
                if ((statusConnectSerial == true) && (!serialPort.IsOpen))
                {
                    statusConnectSerial = false;
                    Connect.Text = "OPEN";
                    statusConnect = false;
                    serialPort.Close();

                    //currentTargetSpeed = 0;
                    Text_Speed.Text = "";

                    statusRead = false;
                    Start_DoThi.Text = "Start";
                    Start_DoThi.BackColor = Color.LimeGreen;

                    ComPort.DataSource = null;
                    UpdateComPorts();
                    MessageBox.Show("Lỗi kết nối với " + serialPort.PortName);
                }
                if (statusConnected != true)
                {
                    statusConnectSerial = false;
                    Connect.Text = "OPEN";
                    statusConnect = false;
                    serialPort.Close();

                    //currentTargetSpeed = 0;
                    Text_Speed.Text = "";

                    statusRead = false;
                    Start_DoThi.Text = "Start";
                    Start_DoThi.BackColor = Color.LimeGreen;

                    ComPort.DataSource = null;
                    UpdateComPorts();
                    MessageBox.Show("Lỗi kết nối với " + serialPort.PortName);
                }
            }
        }

        private void Send_Click(object sender, EventArgs e)
        {
            //if (int.TryParse(Text_Speed.Text, out int speed))
            //{
            //    currentTargetSpeed = speed;
            //    //MessageBox.Show("Đã cập nhật tốc độ tham chiếu: " + speed.ToString());
            //}
            //else
            //{
            //    MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ.");
            //}
            if ((statusConnectSerial == true) && (serialPort.IsOpen))
            {
                if (int.TryParse(Text_Speed.Text, out int speed))
                {
                    if (statusRead == false)
                    {
                        currentTargetSpeed = speed;
                        string dataToSend = speed.ToString() + "\r\n";
                        byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                        serialPort.Write(buffer, 0, buffer.Length);
                        MessageBox.Show("Đã cập nhật tốc độ tham chiếu: " + speed.ToString());
                    }
                    else
                    {
                        currentTargetSpeed = speed;
                        string dataToSend = speed.ToString() + "\r\n";
                        byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                        serialPort.Write(buffer, 0, buffer.Length);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ.");
                    Text_Speed.Text = "";
                }
            }
            else
            {
                if (serialPort.IsOpen)
                {
                    MessageBox.Show("Lỗi kết nối ComPort hoặc BaudRate không đúng!!");
                    Connect.Text = "OPEN";
                    statusConnect = false;
                    groupBox2.Visible = false;
                    serialPort.Close();
                    MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);
                }
                else
                {
                    MessageBox.Show("Lỗi chưa kết nối ComPort!!");
                }
            }
        }

        private void Text_Speed_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void Text_Speed_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                if ((statusConnectSerial == true) && (serialPort.IsOpen))
                {
                    if (int.TryParse(Text_Speed.Text, out int speed))
                    {
                        if (statusRead == false)
                        {
                            currentTargetSpeed = speed;
                            string dataToSend = speed.ToString() + "\r\n";
                            byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                            serialPort.Write(buffer, 0, buffer.Length);
                            MessageBox.Show("Đã cập nhật tốc độ tham chiếu: " + speed.ToString());
                        }
                        else
                        {
                            currentTargetSpeed = speed;
                            string dataToSend = speed.ToString() + "\r\n";
                            byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                            serialPort.Write(buffer, 0, buffer.Length);
                        }
                }
                    else
                    {
                        MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ.");
                        Text_Speed.Text = "";
                    }
                }
                else
                {
                    if (serialPort.IsOpen)
                    {
                        MessageBox.Show("Lỗi kết nối ComPort hoặc BaudRate không đúng!!");
                        Connect.Text = "OPEN";
                        statusConnect = false;
                        groupBox2.Visible = false;
                        serialPort.Close();
                        MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi chưa kết nối ComPort!!");
                    }
                }
            }
        }

        private void Btn_Set_Click(object sender, EventArgs e)
        {
            //if ((statusConnectSerial == true) && (serialPort.IsOpen))
            //{
            //    MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ.");
            //}
            //else
            //{
            //    if (serialPort.IsOpen)
            //    {
            //        MessageBox.Show("Lỗi kết nối ComPort hoặc BaudRate không đúng!!");
            //        Connect.Text = "OPEN";
            //        statusConnect = false;
            //        serialPort.Close();
            //        MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Lỗi chưa kết nối ComPort!!");
            //    }
            //}
            if ((statusConnectSerial == true) && (serialPort.IsOpen))
            {
                if (statusRead == false)
                {
                    if (float.TryParse(Kpp.Text, out float kpp) &&
                        float.TryParse(Kii.Text, out float kii) &&
                        float.TryParse(Kdd.Text, out float kdd))
                    {
                        string dataToSend = $"{kpp} {kii} {kdd}\r\n";
                        byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                        serialPort.Write(buffer, 0, buffer.Length);

                        MessageBox.Show("Đã gửi giá trị PID: " + dataToSend);
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ và hợp lệ 3 giá trị Kpp, Kii, Kdd (số thực).");
                    }
                }
                else
                {
                    if (float.TryParse(Kpp.Text, out float kpp) &&
                        float.TryParse(Kii.Text, out float kii) &&
                        float.TryParse(Kdd.Text, out float kdd))
                    {
                        string dataToSend = $"{kpp} {kii} {kdd}\r\n";
                        byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                        serialPort.Write(buffer, 0, buffer.Length);

                        //MessageBox.Show("Đã gửi giá trị PID: " + dataToSend);
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ và hợp lệ 3 giá trị Kpp, Kii, Kdd (số thực).");
                    }
                }
            }
            else
            {
                if (serialPort.IsOpen)
                {
                    MessageBox.Show("Lỗi kết nối ComPort hoặc BaudRate không đúng!!");
                    Connect.Text = "OPEN";
                    statusConnect = false;
                    groupBox2.Visible = false;
                    serialPort.Close();
                    MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);
                }
                else
                {
                    MessageBox.Show("Lỗi chưa kết nối ComPort!!");
                }
            }
        }


        private void ConnectCheckTimer_Tick(object sender, EventArgs e)
        {
            if (statusConnected)
            {
                try
                {
                    if (serialPort != null && serialPort.IsOpen)
                    {
                        serialPort.WriteLine("CONNECT\n\r");
                    }
                }
                catch
                {
                    // Nếu lỗi khi gửi cũng có thể xử lý mất kết nối
                }

                //if ((DateTime.Now - lastReceivedOKTime).TotalSeconds > 2)
                //{

                //    this.Invoke((MethodInvoker)delegate
                //    {
                //        CouterConnect++;
                //        if (CouterConnect >= 2)
                //        {
                //            CouterConnect = 0;
                //            statusConnected = false;
                //            Status_Connect.Text = "ERROR";
                //            Status_Connect.ForeColor = Color.Red;
                //        }
                //    });
                //}
            }
        }


        private void ComPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        private void ComPort_DropDown(object sender, EventArgs e)
        {
            ComPort.DataSource = null;
            UpdateComPorts();
        }
        private void MainControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Q)
            {
                Application.Exit();
            }
        }

        private void ENTER_PID(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                if ((statusConnectSerial == true) && (serialPort.IsOpen))
                {
                    if (statusRead == false)
                    {
                        if (float.TryParse(Kpp.Text, out float kpp) &&
                            float.TryParse(Kii.Text, out float kii) &&
                            float.TryParse(Kdd.Text, out float kdd))
                        {
                            string dataToSend = $"{kpp} {kii} {kdd}\r\n";
                            byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                            serialPort.Write(buffer, 0, buffer.Length);

                            MessageBox.Show("Đã gửi giá trị PID: " + dataToSend);
                        }
                        else
                        {
                            MessageBox.Show("Vui lòng nhập đầy đủ và hợp lệ 3 giá trị Kpp, Kii, Kdd (số thực).");
                        }
                    }
                    else
                    {
                        if (float.TryParse(Kpp.Text, out float kpp) &&
                            float.TryParse(Kii.Text, out float kii) &&
                            float.TryParse(Kdd.Text, out float kdd))
                        {
                            string dataToSend = $"{kpp} {kii} {kdd}\r\n";
                            byte[] buffer = Encoding.ASCII.GetBytes(dataToSend);
                            serialPort.Write(buffer, 0, buffer.Length);

                        }
                        else
                        {
                            MessageBox.Show("Vui lòng nhập đầy đủ và hợp lệ 3 giá trị Kpp, Kii, Kdd (số thực).");
                        }
                    }
                }
                else
                {
                    if (serialPort.IsOpen)
                    {
                        MessageBox.Show("Lỗi kết nối ComPort hoặc BaudRate không đúng!!");
                        Connect.Text = "OPEN";
                        statusConnect = false;
                        groupBox2.Visible = false;
                        serialPort.Close();
                        MessageBox.Show("Đã ngắt kết nối " + serialPort.PortName);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi chưa kết nối ComPort!!");
                    }
                }
            }
        }

        private void Btn_FW_Click(object sender, EventArgs e)
        {
            if ((statusConnectSerial == true) && (serialPort.IsOpen))
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.WriteLine("FW\r\n");
                }
            }
        }

        private void Btn_RW_Click(object sender, EventArgs e)
        {
            if ((statusConnectSerial == true) && (serialPort.IsOpen))
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.WriteLine("RW\r\n");
                }
            }
        }

        private void Btn_Stop_Click(object sender, EventArgs e)
        {
            if ((statusConnectSerial == true) && (serialPort.IsOpen))
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.WriteLine("STOP\r\n");
                }
            }
        }
    }
}
