using System.Windows.Forms;
using RMAP.Manual_Configuration.Presenter;
using RMAP.Manual_Configuration.View;
using RMAP.Packages_Configurations.Presenter;
using RMAP.Settings_Connection.Presenter;
using RMAP.Settings_Connection.View;

namespace RMAP
{
    public partial class MainView : Form, IView, IConnectionView, IManualView
    {
        private ICommandHandlerManual _cmdHandler;
        private Presenter _presenter;
        private ConnectionPresenter _connectionPresenter;
        private PortDescription _portDescription;
        private ManualConfigPresenter _manualConfigPresenter;
        private const string BAUDRATE = "115200";
        /********************************************************************************************/
        public event EventHandler CreateFileClicked;   //click button to create file
        public event EventHandler CalculeHeadCrcBtn;   //clicked button for calcule header crc
        public event EventHandler CalculeDataCrcBtn;   //clicked button for calcule data crc
        public event EventHandler CalculateCrcClicked; //click buttons to calculate CRC
        public event EventHandler ResetFormsClicked;   //handler event to reset (clear) forms
        public event EventHandler FindedDeviceClicked; //handler event for find dev
        public event EventHandler OpenPortEventHandler;   //click button open port
        public event EventHandler ClosePortEventHandler;  //click close button port
        public event EventHandler SendCmdManualConf;      //click button send command from manual config
        public event EventHandler ReadDataEventAddress;   //click Ok tu button in write address register read data

        public event EventHandler<CommandDataConfirm> ReadDataConfirm;
        /********************************************************************************************/
        public MainView()
        {
            InitializeComponent();
            PC_INPUT_INSTRUCT.ReadOnly = true;
            PC_INPUT_STATUS.ReadOnly = true;
            InitDelegates();
            EventSubscription();
            ListViewInitComPort();
            ListCmdInitManualConfig();
            _presenter = new Presenter(this);
            _connectionPresenter = new ConnectionPresenter(this);
            _portDescription = new PortDescription(this);
            _cmdHandler = new CommandHandlerManual();
            _manualConfigPresenter = new ManualConfigPresenter(this, _cmdHandler);
        }
        /// <summary>
        /// Initialization delegates
        /// </summary>
        private void InitDelegates()
        {
            CreateFileClicked = delegate { };
            CalculateCrcClicked = delegate { };
            ResetFormsClicked = delegate { };
            CalculeHeadCrcBtn = delegate { };
            CalculeDataCrcBtn = delegate { };
            FindedDeviceClicked = delegate { };
            OpenPortEventHandler = delegate { };
            SendCmdManualConf = delegate { };
        }
        /// <summary>
        /// Subscription to events 
        /// </summary>
        private void EventSubscription()
        {
            /*Subscribe to the Create File button click event*/
            if (PC_BTN_CREATE_FILE != null)
            {
                PC_BTN_CREATE_FILE.Click += (sender, e) => CreateFileClicked?.Invoke(sender, e);
            }
            /*Subscribe to the calculation Header CRC button click event*/
            if (PC_BTN_CALC_HEAD_CRC != null)
            {
                PC_BTN_CALC_HEAD_CRC.Click += (sender, e) => CalculeHeadCrcBtn?.Invoke(sender, e);
            }
            /*Subscribe to the calculation Data CRC button click event*/
            if (PC_BTN_CALC_DATA_CRC != null)
            {
                PC_BTN_CALC_DATA_CRC.Click += (sender, e) => CalculeDataCrcBtn?.Invoke(sender, e);
            }
            /*Subscribe to the find device*/
            if (SC_BTN_FIND_DEV != null)
            {
                SC_BTN_FIND_DEV.Click += (sender, e) => FindedDeviceClicked?.Invoke(sender, e);
            }
            /*Subscribe hex fields to KeyPress event for automatic uppercase conversion*/
            SubscribeHexFieldsToUpperCase();
            /*Subscribe event for open port click button*/
            if (SC_BTN_OPEN_PORT != null)
            {
                SC_BTN_OPEN_PORT.Click += (sender, e) => OpenPortEventHandler?.Invoke(sender, e);
            }
            /*Subscribe event close port*/
            if (SC_BTN_CLOSE_PORT != null)
            {
                SC_BTN_CLOSE_PORT.Click += (sender, e) => ClosePortEventHandler?.Invoke(sender, e);
            }
            /*Manual configuration: send command*/
            if (MDC_BUTTON_SEND_CMD != null)
            {
                MDC_BUTTON_SEND_CMD.Click += (sender, e) => SendCmdManualConf?.Invoke(sender, e);
            }


        }

        /// <summary>
        /// Uppercase value in fields and modification to hex format
        /// </summary>
        private void SubscribeHexFieldsToUpperCase()
        {
            // List of all hex input fields
            TextBox[] hexFields = new TextBox[]
            {
                PC_Input_SPWR_ADDR,
                PC_INPUT_TARG_LOG_ADDR,
                PC_INPUT_PROTOCOL_ID,
                PC_INPUT_INIT_LOG_ADDR,
                PC_INPUT_KEY,
                PC_INPUT_EXT_ADDR,
                PC_INPUT_ADDR4BT,
                PC_INPUT_TRANSAC_ID2BT,
                PC_INPUT_REPLY_ADDR,
                PC_INPUT_DATALEN3BT,
                PC_INPUT_HEAD_CRC,
                PC_INPUT_DATA_CRC,
                PC_INPUT_DATA_4BYTES,
                PC_hex_cmd_input
            };

            foreach (TextBox field in hexFields)
            {
                if (field != null)
                {
                    field.KeyPress += HexField_KeyPress;
                }
            }
        }

        /// <summary>
        /// Upper character in string
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HexField_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Convert to uppercase if it's a letter
            if (char.IsLetter(e.KeyChar))
            {
                e.KeyChar = char.ToUpper(e.KeyChar);
            }
        }
        /********************************************************************************************/
        /// <summary>
        /// Package configuration fields
        /// </summary>
        public string SpwrAddress => PC_Input_SPWR_ADDR.Text.ToString();
        public string TargetLogicAddress => PC_INPUT_TARG_LOG_ADDR.Text.ToString();
        public string ProtocolId => PC_INPUT_PROTOCOL_ID.Text.ToString();
        public string InstructionField => PC_INPUT_INSTRUCT.Text.ToString();
        public bool PacketType
        {
            get
            {
                if (PC_RADIO_CMD.Checked == true)
                {
                    return true;
                }
                else if ((PC_RADIO_CMD.Checked == false) && (PC_RADIO_ANSWER.Checked == true))
                {
                    return false;
                }
                return false;
            }
        }
        public string InitiatorLogicAddress => PC_INPUT_INIT_LOG_ADDR.Text.ToString();
        public string TransactionId => PC_INPUT_TRANSAC_ID2BT.Text.ToString();
        public bool ReadWrite => PC_CHECKBOX_RW.Checked;
        public bool VerifyDataBeforeWrite => PC_CHECKBOX_VERIFU.Checked;
        public bool ReplyCheckbox => PC_CHECKBOX_REPLY.Checked;
        public bool IncrementAddress => PC_CHECKBOX_INC_ADDR.Checked;
        public string KeyField => PC_INPUT_KEY.Text.ToString();
        public string ExtendedAddress => PC_INPUT_EXT_ADDR.Text.ToString();
        public string AddressFourBytes => PC_INPUT_ADDR4BT.Text.ToString();
        public string DataLength => PC_INPUT_DATALEN3BT.Text.ToString();
        public string HeaderCrc => PC_INPUT_HEAD_CRC.Text.ToString();
        public string DataGeneral => PC_INPUT_DATA_4BYTES.Text.ToString();
        public string DataCrc => PC_INPUT_DATA_CRC.Text.ToString();
        public bool EndOfPacket
        {
            get
            {
                if (PC_RADIO_EEP.Checked == true) return true;
                else if (PC_RADIO_EOP.Checked == true) return false;
                return false;
            }

        }

        public bool TxtFormat => PC_CHECKBOX_TXT_FORM.Checked;
        public bool BinFormat => PC_CHECKBOX_BIN_FORM.Checked;

        public string ReplyAddress => PC_INPUT_REPLY_ADDR.Text.ToString();
        public int NumberReplyAddress
        {
            get
            {
                if (PC_RADIO_NUM0.Checked) return 0;
                if (PC_RADIO_NUM4.Checked) return 4;
                if (PC_RADIO_NUM8.Checked) return 8;
                if (PC_RADIO_NUM12.Checked) return 12;
                return 0;
            }
        }
        public string FieldAddressSpWrReply => PC_Input_SPWR_ADDR.Text.ToString();

        public string StatusField => PC_INPUT_STATUS.Text.ToString();
        /********************************************************************************************/

        public void SetHexFieldTest(string txt)
        {
            PC_hex_cmd_input.Text = txt;
        }
        /// <summary>
        /// Set value to field CRC header
        /// </summary>
        /// <param name="value"></param>
        public void HeaderCrcSet(string value)
        {
            PC_INPUT_HEAD_CRC.Text = value;
        }
        /// <summary>
        /// Set value to field CRC Data
        /// </summary>
        /// <param name="value"></param>
        public void DataCrcSet(string value)
        {
            PC_INPUT_DATA_CRC.Text = value;
        }
        /// <summary>
        /// Set value to Instruction field
        /// </summary>
        /// <param name="value"></param>
        public void IntsrutctionFieldSet(string value)
        {
            PC_INPUT_INSTRUCT.Text = value;
        }
        /// <summary>
        /// Clear all field to package configuration field
        /// </summary>
        public void ClearAllFields()
        {
            PC_Input_SPWR_ADDR.Clear();
            PC_INPUT_ADDR4BT.Clear();
            PC_INPUT_DATALEN3BT.Clear();
            PC_INPUT_DATA_4BYTES.Clear();
            PC_INPUT_DATA_CRC.Clear();
            PC_INPUT_EXT_ADDR.Clear();
            PC_INPUT_HEAD_CRC.Clear();
            PC_INPUT_INIT_LOG_ADDR.Clear();
            PC_INPUT_INSTRUCT.Clear();
            PC_INPUT_KEY.Clear();
            PC_INPUT_PROTOCOL_ID.Clear();
            PC_INPUT_REPLY_ADDR.Clear();
            PC_INPUT_STATUS.Clear();
            PC_INPUT_TRANSAC_ID2BT.Clear();
            PC_INPUT_TARG_LOG_ADDR.Clear();
            PC_CHECKBOX_BIN_FORM.Checked = false;
            PC_CHECKBOX_TXT_FORM.Checked = false;
            PC_CHECKBOX_REPLY.Checked = false;
            PC_CHECKBOX_RW.Checked = false;
            PC_CHECKBOX_INC_ADDR.Checked = false;
            PC_CHECKBOX_VERIFU.Checked = false;
            PC_RADIO_ANSWER.Checked = false;
            PC_RADIO_CMD.Checked = false;
            PC_RADIO_EEP.Checked = false;
            PC_RADIO_EOP.Checked = false;
            PC_RADIO_NUM0.Checked = false;
            PC_RADIO_NUM4.Checked = false;
            PC_RADIO_NUM8.Checked = false;
            PC_RADIO_NUM12.Checked = false;
            PC_LOGOUT_TEXTBOX.Clear();
        }
        /// <summary>
        /// Set message to logoout window package configuraiton
        /// </summary>
        /// <param name="message"></param>
        public void SetStatusMessage(string message)
        {
            if (string.IsNullOrEmpty(PC_LOGOUT_TEXTBOX.Text))
            {
                PC_LOGOUT_TEXTBOX.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
            }
            else
            {
                PC_LOGOUT_TEXTBOX.AppendText(Environment.NewLine + $"[{DateTime.Now:HH:mm:ss}] {message}");
            }

            PC_LOGOUT_TEXTBOX.SelectionStart = PC_LOGOUT_TEXTBOX.Text.Length;
            PC_LOGOUT_TEXTBOX.ScrollToCaret();
        }
        /// <summary>
        /// Clear logoout window
        /// </summary>
        public void ClearStatusMessage()
        {
            PC_LOGOUT_TEXTBOX.Clear();
        }
        /// <summary>
        /// Check and fill field HEX CMD
        /// </summary>
        /// <param name="command"></param>
        public void UpdateCommandHex(string command)
        {
            PC_hex_cmd_input.Text = command;
        }
        /// <summary>
        /// Check changed TXT format writing to file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckBoxHandlerTxt(object sender, EventArgs e)
        {
            if (PC_CHECKBOX_TXT_FORM.Checked == true)
            {
                PC_CHECKBOX_BIN_FORM.Enabled = false;
            }
            else
            {
                PC_CHECKBOX_BIN_FORM.Enabled = true;
            }
        }
        /// <summary>
        /// Check changed BIN format writing to file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckBoxHandlerBin(object sender, EventArgs e)
        {
            if (PC_CHECKBOX_BIN_FORM.Checked == true)
            {
                PC_CHECKBOX_TXT_FORM.Enabled = false;
            }
            else
            {
                PC_CHECKBOX_TXT_FORM.Enabled = true;
            }
        }
        /// <summary>
        /// Listing ports in a listview
        /// </summary>
        /// <param name="portList"></param>
        public void SetPortsDevices(string[] portList)
        {
            SC_LISTVIEW_COM_DEV.Items.Clear();
            SC_LISTVIEW_COM_DEV.View = View.List;
            foreach (string port in portList)
            {
                SC_LISTVIEW_COM_DEV.Items.Add(port);
                SetConnectionLogoutMessage("Port finded: " + port);
            }
        }
        /// <summary>
        /// Enter data logout information 
        /// </summary>
        /// <param name="message"></param>
        public void SetConnectionLogoutMessage(string message)
        {
            if (string.IsNullOrEmpty(SC_LOGOUT_WINDOW.Text))
            {
                SC_LOGOUT_WINDOW.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
            }
            else
            {
                SC_LOGOUT_WINDOW.AppendText(Environment.NewLine + $"[{DateTime.Now:HH:mm:ss}] {message}");
            }

            SC_LOGOUT_WINDOW.SelectionStart = SC_LOGOUT_WINDOW.Text.Length;
            SC_LOGOUT_WINDOW.ScrollToCaret();
            //SC_LOGOUT_WINDOW.Text = message;    
        }
        /// <summary>
        /// ListView information outpuit configuration
        /// </summary>
        private void ListViewInitComPort()
        {

            SC_LISTVIEW_COM_DEV.View = View.Details;
            SC_LISTVIEW_COM_DEV.FullRowSelect = true;
            SC_LISTVIEW_COM_DEV.MultiSelect = false;
            SC_LISTVIEW_COM_DEV.GridLines = true;
            SC_LISTVIEW_COM_DEV.SelectedIndexChanged += ListViewPorts_SelIndexChanged;
            SC_LISTVIEW_COM_DEV.DoubleClick += ListViewPorts_DoubleClick;

        }
        /// <summary>
        /// Event change COM port
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ListViewPorts_SelIndexChanged(object sender, EventArgs e)
        {
            if (SC_LISTVIEW_COM_DEV.SelectedItems.Count > 0)
            {
                try
                {
                    if (SC_LISTVIEW_COM_DEV == null || SC_LISTVIEW_COM_DEV.SelectedItems.Count == 0)
                    {
                        return;
                    }
                    ListViewItem selectedItem = SC_LISTVIEW_COM_DEV.SelectedItems[0];
                    string selectedPort = selectedItem.Text;
                    _portDescription.PortName = selectedPort;
                    _portDescription.PortBaudrate = BAUDRATE;
                    _connectionPresenter.SetPortDescription(_portDescription);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error in ListView Ports: {ex.Message}\n", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetConnectionLogoutMessage($"[ERROR]: {ex.Message}");
                }

            }
        }
        /// <summary>
        /// Event click to name COM port
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ListViewPorts_DoubleClick(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Init Commands List to Manual Configuration in tabView component
        /// </summary>
        private void ListCmdInitManualConfig()
        {
            MDC_LIST_CMD.View = View.Details;
            //MDC_LIST_CMD.View = View.Tile;
            MDC_LIST_CMD.GridLines = true;
            MDC_LIST_CMD.FullRowSelect = true;
            MDC_LIST_CMD.Columns.Add("Commands list", 200);

            MDC_LIST_CMD.Items.Add("CONNECT");

            MDC_LIST_CMD.Items.Add("SET_PARAM");
            MDC_LIST_CMD.Items.Add("RESET");
            MDC_LIST_CMD.Items.Add("WRITE_DATA");
            MDC_LIST_CMD.Items.Add("READ_DATA");
        }
        /// <summary>
        /// Get value commands from List View Manual Configuration 
        /// </summary>
        public string GetValueCmdView()
        {
            if (MDC_LIST_CMD.SelectedItems.Count > 0)
            {

                ListViewItem selectedItem = MDC_LIST_CMD.SelectedItems[0];
                string command = selectedItem.Text;

                SetLogoutMessageManualConfig($"Changed command: {command}");
                return command;

            }
            else
            {
                MessageBox.Show("Please, change command from List View", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetLogoutMessageManualConfig($"Please, change command from List View");
                return string.Empty;
            }
        }
        /// <summary>
        /// Set message to logout window in Manual configuration module
        /// </summary>
        /// <param name="message"></param>
        public void SetLogoutMessageManualConfig(string message)
        {
            if (string.IsNullOrEmpty(MDC_LOGOUT_MSG.Text))
            {
                MDC_LOGOUT_MSG.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
            }
            else
            {
                MDC_LOGOUT_MSG.AppendText(Environment.NewLine + $"[{DateTime.Now:HH:mm:ss}] {message}");
            }

            MDC_LOGOUT_MSG.SelectionStart = MDC_LOGOUT_MSG.Text.Length;
            MDC_LOGOUT_MSG.ScrollToCaret();
        }
        /// <summary>
        /// Blocked button send command manul config for wait receive ack byte
        /// </summary>
        /// <param name="enable"></param>
        public void SendCommandBtnEnable(bool enable)
        {
            MDC_BUTTON_SEND_CMD.Enabled = enable;
        }
        /// <summary>
        /// Blocked all buttons while waiting ACK from target
        /// </summary>
        /// <param name="state"></param>
        public void AllBtnBlocked(bool state)
        {
            PC_BTN_CALC_DATA_CRC.Enabled = state;
            PC_BTN_CALC_HEAD_CRC.Enabled = state;
            PC_BTN_CREATE_FILE.Enabled = state;
            SC_BTN_CLOSE_PORT.Enabled = state;
            SC_BTN_FIND_DEV.Enabled = state;
            SC_BTN_OPEN_PORT.Enabled = state;
            MDC_BUTTON_SEND_CMD.Enabled = state;

        }
        public void ShowEnterAddrDataLen(string cmd)
        {
        //    var newForm = new Form();

        //    if (cmd == "READ_DATA")
        //    {
        //        newForm.Text = "Enter data for read data from target device";
        //        newForm.StartPosition = FormStartPosition.CenterParent;
        //        newForm.FormBorderStyle = FormBorderStyle.FixedDialog;
        //        newForm.MaximizeBox = false;
        //        newForm.MinimizeBox = false;
        //        newForm.Size = new Size(350, 200);

        //        var lbAddress = new Label
        //        {
        //            Text = "Register address:",
        //            Location = new Point(20, 20),
        //            Size = new Size(100, 25)
        //        };

        //        var txbAddress = new TextBox
        //        {
        //            Location = new Point(130, 20),
        //            Size = new Size(150, 25)
        //        };

        //        var btnOk = new Button
        //        {
        //            Text = "Ok",
        //            Location = new Point(130, 100),
        //            Size = new Size(70, 30)
        //        };

        //        var btnCancel = new Button
        //        {
        //            Text = "Cancel",
        //            Location = new Point(210, 100),
        //            Size = new Size(70, 30)
        //        };
        //        btnOk.Click += (s, e) =>
        //        {
        //            if (!string.IsNullOrEmpty(txbAddress.Text))
        //            {
        //                CommandDataConfirm data = new CommandDataConfirm();
        //                data._AddressRegister = txbAddress.Text;
        //                data._DataLength = "";
        //                data._DataGeneral = "";
        //                ReadDataConfirm?.Invoke(this, data);
        //                newForm.Close();
        //            }
        //            else
        //            {
        //                MessageBox.Show("Enter address!", "Warning",
        //                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            }
        //        };

        //        btnCancel.Click += (s, e) => newForm.Close();

        //        newForm.Controls.AddRange(new Control[] {
        //    lbAddress, txbAddress, btnOk, btnCancel
        //});

        //        newForm.ShowDialog(this);
        //    }
        }
        private void MDC_BTN_READ_CLICK(object sender, EventArgs e)
        {
            var newForm = new Form();
            newForm.Text = "Enter data for read data from target device";
            newForm.StartPosition = FormStartPosition.CenterParent;
            newForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            newForm.MaximizeBox = false;
            newForm.MinimizeBox = false;
            newForm.Size = new Size(600, 250);
            newForm.Padding = new Padding(10);

            var tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(0),
                AutoSize = false
            };

            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 150));

            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            

            var lbDataLen = new Label { Text = "Data length:", 
                                        Anchor = AnchorStyles.Left | AnchorStyles.Right,
                                        AutoSize = true,
                                        TextAlign = ContentAlignment.MiddleLeft,
                                        Font = new Font("Segoe UI", 9F),
                                        Margin = new Padding(0,0,0,5)
                                        /*Padding = new Padding(0,0,0,0)*/};


            var txbDataLen = new TextBox { Dock = DockStyle.Fill };

            var lbData = new Label { Text = "Data:", Anchor = AnchorStyles.Left };
            var txbData = new TextBox { Dock = DockStyle.Fill };

            tableLayout.Controls.Add(lbDataLen, 0, 0);
            tableLayout.Controls.Add(txbDataLen, 1, 0);
            tableLayout.Controls.Add(lbData, 0, 1);
            tableLayout.Controls.Add(txbData, 1, 1);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 10, 0, 0)
            };

            var btnOk = new Button { Text = "Ok", Size = new Size(70, 30) };
            var btnCancel = new Button { Text = "Cancel", Size = new Size(80, 30) };

            btnOk.Click += (s, e) =>
            {
                if ((!string.IsNullOrEmpty(txbDataLen.Text)) && (!string.IsNullOrEmpty(txbData.Text)) )
                {
                    CommandDataConfirm data = new CommandDataConfirm(MDC_BTN_READ.Text,txbDataLen.Text, txbData.Text);
                    ReadDataConfirm?.Invoke(this, data);
                    newForm.Close();
                }
                else
                {
                    MessageBox.Show("Enter data length or data!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnCancel.Click += (s, e) => newForm.Close();

            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOk);

            tableLayout.Controls.Add(buttonPanel, 1, 2);

            newForm.Controls.Add(tableLayout);

            newForm.ShowDialog(this);

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Package_Configuration_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void vScrollBar2_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void radioButton11_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox20_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton20_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Manual_data_configuration_Click(object sender, EventArgs e)
        {

        }

        private void SC_BTN_ACCEPT_BAUD_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void MDC_LIST_CMD_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MDC_BUTTON_SEND_CMD_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
