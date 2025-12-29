
using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.IO.Ports;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        // 接收数据统计
        private long totalReceivedBytes = 0;

        private bool isSending = false;

        // 接收队列（线程安全），队列元素包含接收时间戳与数据
        private sealed class ReceivedPacket
        {
            public DateTime Timestamp { get; }
            public byte[] Data { get; }

            public ReceivedPacket(DateTime timestamp, byte[] data)
            {
                Timestamp = timestamp;
                Data = data;
            }
        }

        private readonly ConcurrentQueue<ReceivedPacket> _recvQueue = new ConcurrentQueue<ReceivedPacket>();

        // 后台格式化后供 UI 追加的队列
        private readonly ConcurrentQueue<string> _uiQueue = new ConcurrentQueue<string>();

        private byte[] send_data { get; set; }
        // 后台消费者任务控制
        private CancellationTokenSource _cts;
        private Task _consumerTask;

        // 缓存显示模式，避免后台线程访问 UI 控件
        private volatile bool _displayHex = true;

        private volatile bool _sendHex = true;

        // 用于高效限制 RichTextBox 行数：维护当前行计数（只在 UI 线程访问）
        private int _currentLineCount = 0;
        
        // --- 新增字段（放到类字段区域，与其他 private 字段并列） ---
        //private CancellationTokenSource _sendCts;
        //private Task _sendTask;
        // 新增字段（类字段区）
        private CancellationTokenSource _sendCts;
        private Task _sendLoopTask;
        private readonly SemaphoreSlim _sendSemaphore = new SemaphoreSlim(1, 1);


        private readonly object _serialWriteLock = new object();
        public Form1()
        {
            InitializeComponent();

            // 初始化行计数（控件已由 InitializeComponent 创建）
            try
            {
                _currentLineCount = richTextBoxRecv.Lines.Length;
            }
            catch
            {
                _currentLineCount = 0;
            }

            RefreshSerialPortList();

            // 启动后台消费者
            StartBackgroundConsumer();

            // 订阅显示模式变更，更新缓存
            try
            {
                radioBtnHEX.CheckedChanged += RadioBtnHEX_CheckedChanged;
                _displayHex = radioBtnHEX.Checked;
            }
            catch
            {
                _displayHex = true;
            }

            try
            {
                radioBtnHEX_Send.CheckedChanged += radioBtnHEX_Send_CheckedChanged;
                _sendHex = radioBtnHEX_Send.Checked;
            }
            catch
            {
                _sendHex = true;
            }

            // 启动 DisplayTimer（确保设计器中已有 Timer 控件名为 DisplayTimer）
            try
            {
                DisplayTimer.Tick -= DisplayTimer_Tick;
                DisplayTimer.Tick += DisplayTimer_Tick;
                DisplayTimer.Interval = 50;
                DisplayTimer.Start();
            }
            catch { }
        }

        private void RadioBtnHEX_CheckedChanged(object sender, EventArgs e)
        {
            // 仅更新缓存值，不访问控件其他属性
            _displayHex = radioBtnHEX.Checked;
        }

        private void radioBtnHEX_Send_CheckedChanged(object sender, EventArgs e)
        {
            // 仅更新缓存值，不访问控件其他属性
            _sendHex = radioBtnHEX_Send.Checked;

        }
        // 刷新串口列表
        private void RefreshSerialPortList()
        {
            // 刷新可用串口
            cbPort.Items.Clear();
            cbPort.Items.AddRange(SerialPort.GetPortNames());

            // 避免重复订阅
            serialPort.DataReceived -= SerialPort_DataReceived;
            serialPort.DataReceived += SerialPort_DataReceived;

            cbBaudRate.Text = "115200";
            radioBtnHEX.Checked = true;
            radioBtnHEX_Send.Checked = true;
            textBoxTime.Text = "1000";
            sendTimer.Interval = 1000;

            // sendTimer事件订阅（保证只订一次）
            sendTimer.Tick -= sendTimer_Tick;
            sendTimer.Tick += sendTimer_Tick;
        }

        private void btnserial_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort.IsOpen)
                {
                    CloseSerialPort();
                }
                else
                {
                    OpenSerialPort();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenSerialPort()
        {
            serialPort.PortName = cbPort.Text;
            serialPort.BaudRate = int.Parse(cbBaudRate.Text);
            serialPort.Open();

            btnserial.Text = "关闭串口";
            btnserial.BackColor = Color.LightGreen;
            btnserial.ForeColor = Color.Black;

            cbPort.Enabled = false;
            cbBaudRate.Enabled = false;
        }

        private void CloseSerialPort()
        {
            try
            {
                serialPort.Close();
            }
            catch { }

            btnserial.Text = "打开串口";
            btnserial.BackColor = Color.LightGray;
            btnserial.ForeColor = Color.Black;

            cbPort.Enabled = true;
            cbBaudRate.Enabled = true;
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int bytesToRead = serialPort.BytesToRead;
                if (bytesToRead <= 0)
                    return;

                byte[] buffer = new byte[bytesToRead];
                int bytesRead = serialPort.Read(buffer, 0, bytesToRead);
                if (bytesRead <= 0)
                    return;

                Interlocked.Add(ref totalReceivedBytes, bytesRead);

                DateTime recvTime = DateTime.Now;
                byte[] data = buffer;
                if (bytesRead != buffer.Length)
                {
                    data = new byte[bytesRead];
                    Array.Copy(buffer, 0, data, 0, bytesRead);
                }

                _recvQueue.Enqueue(new ReceivedPacket(recvTime, data));
            }
            catch
            {
                // 不抛异常到串口线程
            }
        }

        // 启动后台消费者线程：从 _recvQueue 取出数据，做格式化（HEX/ASCII）并入 _uiQueue
        private void StartBackgroundConsumer()
        {
            if (_cts != null)
                return;

            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            _consumerTask = Task.Factory.StartNew(() =>
            {
                const int sleepWhenEmptyMs = 5;
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        if (_recvQueue.TryDequeue(out ReceivedPacket packet))
                        {
                            string formatted = FormatPacketForUi(packet, _displayHex);
                            // 防止 ui 队列无限增长：可根据需要在此处做丢弃或合并策略
                            _uiQueue.Enqueue(formatted);
                        }
                        else
                        {
                            Thread.Sleep(sleepWhenEmptyMs);
                        }
                    }
                    catch
                    {
                        // 忽略单次异常，确保循环继续
                    }
                }
            }, token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        private void StopBackgroundConsumer()
        {
            try
            {
                if (_cts == null)
                    return;

                _cts.Cancel();
                _consumerTask?.Wait(500);
            }
            catch { }
            finally
            {
                _consumerTask = null;
                _cts?.Dispose();
                _cts = null;
            }
        }

        // 后台构造最终要追加到 RichTextBox 的字符串（包含时间和换行）
        private string FormatPacketForUi(ReceivedPacket packet, bool useHexMode)
        {
            string timeStr = packet.Timestamp.ToString("[yyyy-MM-dd HH:mm:ss.fff]");
            string displayMode;
            string formattedData;

            if (useHexMode)
            {
                formattedData = BytesToHexString(packet.Data);
                displayMode = "HEX";
            }
            else
            {
                formattedData = BytesToAsciiString(packet.Data);
                displayMode = "ASCII";
            }

            var sb = new StringBuilder();
            sb.Append(timeStr).Append("# RECV ").Append(displayMode).Append(">\r\n");
            sb.Append("    ").Append(formattedData).Append("\r\n\r\n");
            return sb.ToString();
        }

        // UI 定时器：批量从 _uiQueue 取若干条并追加到 richTextBox（运行在 UI 线程）
        private void DisplayTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                const int maxPerTick = 50;
                int processed = 0;

                if (_uiQueue.IsEmpty)
                    return;

                var sb = new StringBuilder();
                while (processed < maxPerTick && _uiQueue.TryDequeue(out string part))
                {
                    sb.Append(part);
                    processed++;
                }

                if (sb.Length == 0)
                    return;

                string toAppend = sb.ToString();
                int newLines = CountNewLines(toAppend);

                richTextBoxRecv.SuspendLayout();
                richTextBoxRecv.SelectionStart = richTextBoxRecv.TextLength;
                richTextBoxRecv.SelectionLength = 0;

                richTextBoxRecv.AppendText(toAppend);
                richTextBoxRecv.ScrollToCaret();

                // 更新行计数并按需修剪
                _currentLineCount += newLines;
                LimitRichTextBoxLines(1000);

                richTextBoxRecv.ResumeLayout();
            }
            catch
            {
                // 保持 UI 稳定性
            }
        }

        // 计数字符串中 '\n' 的数量（用于估算新增行）
        private static int CountNewLines(string s)
        {
            if (string.IsNullOrEmpty(s))
                return 0;

            int count = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\n') count++;
            }
            return count;
        }

        // 精简版 LimitRichTextBoxLines：维护行计数，必要时一次性删除最旧若干行
        private void LimitRichTextBoxLines(int maxLines)
        {
            if (_currentLineCount <= maxLines)
                return;

            int linesToRemove = _currentLineCount - maxLines;
            // 在文本中找到第 linesToRemove 个 '\n' 的位置
            try
            {
                string text = richTextBoxRecv.Text; // 仅在需要修剪时读取一次
                int idx = -1;
                int found = 0;
                while (found < linesToRemove)
                {
                    idx = text.IndexOf('\n', idx + 1);
                    if (idx == -1)
                        break;
                    found++;
                }

                if (idx > 0)
                {
                    // 删除从 0 到 idx (包含 '\n') 的字符
                    richTextBoxRecv.Select(0, idx + 1);
                    richTextBoxRecv.SelectedText = string.Empty;
                    _currentLineCount -= found;
                }
                else
                {
                    // 如果未找到（极端情况），清空全部文本
                    richTextBoxRecv.Clear();
                    _currentLineCount = 0;
                }
            }
            catch
            {
                // 如果修剪失败，尝试保守清空
                try
                {
                    richTextBoxRecv.Clear();
                }
                catch { }
                _currentLineCount = 0;
            }
        }

        private void butnClear_Click(object sender, EventArgs e)
        {
            richTextBoxRecv.Clear();
            _currentLineCount = 0;
        }

        // 替换：btnSend_Click
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (serialPort == null || !serialPort.IsOpen)
            {
                MessageBox.Show("请先打开串口", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textBoxSend.Text.Trim()))
            {
                MessageBox.Show("发送数据不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_sendHex)
                {
                    send_data = HexStringToBytes(textBoxSend.Text.Trim());
                    if (send_data == null || send_data.Length == 0) return;
                    //lock (serialPort) { serialPort.Write(bytes, 0, bytes.Length); }
                }
                else
                {
                    send_data = Encoding.ASCII.GetBytes(textBoxSend.Text.Trim());
                    //lock (serialPort) { serialPort.Write(bytes, 0, bytes.Length); }
                }

                if (checkBoxTime.Checked)
                {
                    if (!isSending)
                        StartCycleSend();
                    else
                        StopCycleSend();
                }
                else
                {
                    lock (serialPort) { serialPort.Write(send_data, 0, send_data.Length); }
                }
            }
            catch
            {
                // 忽略或记录错误
            }

        }



        // 替换：StartCycleSend
        //private void StartCycleSend()
        //{
        //    try
        //    {
        //        // 读取并快照一次发送配置（避免每次跨线程访问 UI）
        //        if (!int.TryParse(textBoxTime.Text, out int interval) || interval <= 0)
        //            interval = 1000;
        //        sendTimer.Interval = interval;

        //        isSending = true;
        //        btnSend.Text = "停止发送";
        //        btnSend.BackColor = Color.FromArgb(255, 100, 100);
        //        btnSend.ForeColor = Color.White;

        //        checkBoxTime.Enabled = false;
        //        textBoxTime.Enabled = false;
        //        textBoxSend.Enabled = false;
        //        // 启动 UI Timer，Tick 仅触发后台发送
        //        sendTimer.Start();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"启动循环发送失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private void StartCycleSend()
        {
            if (_sendLoopTask != null)
                return; // 已在运行

            if (send_data == null || send_data.Length == 0)
            {
                MessageBox.Show("发送数据为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxTime.Text, out int interval) || interval <= 0)
                interval = 1000;

            _sendCts = new CancellationTokenSource();
            var ct = _sendCts.Token;

            // 快照包（如果希望每次读取最新内容，可把快照逻辑移入循环）
            var packet = send_data;

            _sendLoopTask = Task.Run(async () =>
            {
                try
                {
                    while (!ct.IsCancellationRequested)
                    {
                        try
                        {
                            // 等待互斥，支持取消
                            await _sendSemaphore.WaitAsync(ct).ConfigureAwait(false);
                            try
                            {
                                lock (_serialWriteLock)
                                {
                                    if (serialPort != null && serialPort.IsOpen && packet != null && packet.Length > 0)
                                        serialPort.Write(packet, 0, packet.Length); // 一次写出完整包
                                }
                            }
                            finally
                            {
                                _sendSemaphore.Release();
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                        catch
                        {
                            // 单次写失败：可以记录或在 UI 上提示，但继续循环
                        }

                        try
                        {
                            await Task.Delay(interval, ct).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }
                finally
                {
                    // 任务退出时在 UI 线程恢复按钮状态
                    if (this.IsHandleCreated)
                    {
                        this.BeginInvoke(new Action(() =>
                        {
                            isSending = false;
                            btnSend.Text = "发送";
                            btnSend.BackColor = Color.FromArgb(240, 240, 240);
                            btnSend.ForeColor = Color.Black;
                            checkBoxTime.Enabled = true;
                            textBoxTime.Enabled = true;
                            textBoxSend.Enabled = true;

                            _sendLoopTask = null;
                            _sendCts?.Dispose();
                            _sendCts = null;
                        }));
                    }
                }
            }, ct);

            // UI 更新
            isSending = true;
            btnSend.Text = "停止发送";
            btnSend.BackColor = Color.FromArgb(255, 100, 100);
            btnSend.ForeColor = Color.White;
            checkBoxTime.Enabled = false;
            textBoxTime.Enabled = false;
            textBoxSend.Enabled = false;
        }
        // 替换：StopCycleSend
        //private void StopCycleSend()
        //{
        //    try
        //    {
        //        isSending = false;
        //        btnSend.Text = "发送";
        //        btnSend.BackColor = Color.FromArgb(240, 240, 240);
        //        btnSend.ForeColor = Color.Black;

        //        checkBoxTime.Enabled = true;
        //        textBoxTime.Enabled = true;
        //        textBoxSend.Enabled = true;
        //        sendTimer.Stop();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"停止循环发送失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private void StopCycleSend()
        {
            try
            {
                _sendCts?.Cancel();
                _sendLoopTask?.Wait(500);
            }
            catch { }
            finally
            {
                _sendLoopTask = null;
                _sendCts?.Dispose();
                _sendCts = null;
            }

            isSending = false;
            btnSend.Text = "发送";
            btnSend.BackColor = Color.FromArgb(240, 240, 240);
            btnSend.ForeColor = Color.Black;
            checkBoxTime.Enabled = true;
            textBoxTime.Enabled = true;
            textBoxSend.Enabled = true;
        }

        private byte[] HexStringToBytes(string hexString)
        {
            if (string.IsNullOrWhiteSpace(hexString))
                return null;

            try
            {
                // 如果包含空白或分隔符（空格、逗号、分号、冒号、横线），按分段解析，
                // 每个段允许 1~2 个十六进制字符，单个字符前补 '0'。
                if (System.Text.RegularExpressions.Regex.IsMatch(hexString, @"\s|[,;:\-]"))
                {
                    var matches = System.Text.RegularExpressions.Regex.Matches(hexString, @"[0-9A-Fa-f]{1,2}");
                    if (matches.Count == 0)
                        return null;

                    var bytes = new byte[matches.Count];
                    for (int i = 0; i < matches.Count; i++)
                    {
                        string token = matches[i].Value;
                        if (token.Length == 1)
                            token = "0" + token;
                        bytes[i] = Convert.ToByte(token, 16);
                    }
                    return bytes;
                }

                // 否则按连续字符串解析（保留原有行为），若长度为奇数在前面补 '0'
                hexString = hexString.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                if (hexString.Length == 0)
                    return null;

                if (hexString.Length % 2 != 0)
                    hexString = "0" + hexString;

                byte[] result = new byte[hexString.Length / 2];
                for (int i = 0; i < hexString.Length; i += 2)
                {
                    result[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
                }
                return result;
            }
            catch
            {
                return null;
            }
        }


        private string BytesToHexString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            StringBuilder hexString = new StringBuilder(bytes.Length * 3);
            for (int i = 0; i < bytes.Length; i++)
            {
                hexString.Append(bytes[i].ToString("X2"));
                if (i < bytes.Length - 1)
                    hexString.Append(" ");
            }
            return hexString.ToString();
        }

        private string BytesToAsciiString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            StringBuilder asciiString = new StringBuilder(bytes.Length);
            foreach (byte b in bytes)
            {
                if (b >= 32 && b <= 126)
                    asciiString.Append((char)b);
                else
                    asciiString.Append('.');
            }
            return asciiString.ToString();
        }

        //private void sendTimer_Tick(object sender, EventArgs e)
        //{
        //    lock (serialPort) { serialPort.Write(send_data, 0, send_data.Length); }
        //}
        private void sendTimer_Tick(object sender, EventArgs e)
        {
            // 快速保护：如果上次写入仍在进行，直接跳过本次 Tick（避免积压）
            if (!_sendSemaphore.Wait(0))
                return;

            var packet = send_data;
            if (packet == null || packet.Length == 0)
            {
                _sendSemaphore.Release();
                return;
            }

            // 在线程池中写串口，写入时使用专用锁保护 serialPort
            Task.Run(() =>
            {
                try
                {
                    lock (_serialWriteLock)
                    {
                        serialPort.Write(packet, 0, packet.Length);
                    }
                }
                catch
                {
                    // 严重错误：在 UI 线程停止循环发送并恢复状态
                    if (this.IsHandleCreated)
                        this.BeginInvoke(new Action(() => StopCycleSend()));
                }
                finally
                {
                    _sendSemaphore.Release();
                }
            });
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            StopBackgroundConsumer();

            try
            {
                DisplayTimer.Stop();
            }
            catch { }
        }


        private void textBoxTime_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxTime.Text, out int interval) || interval <= 0)
            {
                MessageBox.Show("请输入有效的循环周期（大于0的整数）", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            sendTimer.Interval = interval;
        }
    }
}