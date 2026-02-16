//using RMAP.Packages_Configurations.View;
//using RMAP.Packages_Configurations;
//using RMAP;
namespace RMAP
{
    partial class MainView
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
            components = new System.ComponentModel.Container();
            tabControl1 = new TabControl();
            Package_Configuration = new TabPage();
            groupBox13 = new GroupBox();
            PC_BTN_CREATE_FILE = new Button();
            PC_CHECKBOX_TXT_FORM = new CheckBox();
            PC_CHECKBOX_BIN_FORM = new CheckBox();
            vScrollBar1 = new VScrollBar();
            PC_LABEL_LOG_INF = new Label();
            PC_LOGOUT_TEXTBOX = new RichTextBox();
            PC_INPUT_DATA_4BYTES = new TextBox();
            PC_LABEL_DATA_4BYTES = new Label();
            groupBox6 = new GroupBox();
            PC_RADIO_EEP = new RadioButton();
            PC_RADIO_EOP = new RadioButton();
            PC_BTN_CALC_DATA_CRC = new Button();
            PC_BTN_CALC_HEAD_CRC = new Button();
            PC_INPUT_DATA_CRC = new TextBox();
            PC_INPUT_HEAD_CRC = new TextBox();
            PC_LABEL_DATA_CRC = new Label();
            PC_LABEL_HEAD_CRC = new Label();
            PC_INPUT_DATALEN3BT = new TextBox();
            PC_LABEL_DATA_LEN3BYTES = new Label();
            PC_INPUT_REPLY_ADDR = new TextBox();
            PC_LABEL_REPLY_ADDR = new Label();
            PC_INPUT_TRANSAC_ID2BT = new TextBox();
            PC_INPUT_ADDR4BT = new TextBox();
            PC_INPUT_EXT_ADDR = new TextBox();
            PC_LABEL_TRANSAC_ID = new Label();
            PC_LABEL_ADR4BYTES = new Label();
            PC_LABEL_EXT_ADDR = new Label();
            PC_INPUT_STATUS = new TextBox();
            PC_LABEL_STATUS = new Label();
            PC_INPUT_KEY = new TextBox();
            PC_LABEL_KEY = new Label();
            PC_GROUPBOX_INSTRUCTION = new GroupBox();
            PC_GROUPBOX_NUMB_REPLY_ADDR = new GroupBox();
            PC_RADIO_NUM12 = new RadioButton();
            PC_RADIO_NUM8 = new RadioButton();
            PC_RADIO_NUM4 = new RadioButton();
            PC_RADIO_NUM0 = new RadioButton();
            PC_GROUPBOX_CODE_CMD = new GroupBox();
            PC_CHECKBOX_INC_ADDR = new CheckBox();
            PC_CHECKBOX_REPLY = new CheckBox();
            PC_CHECKBOX_VERIFU = new CheckBox();
            PC_CHECKBOX_RW = new CheckBox();
            PC_GROUPBOX_PACK_TYPE = new GroupBox();
            PC_RADIO_CMD = new RadioButton();
            PC_RADIO_ANSWER = new RadioButton();
            PC_INPUT_INSTRUCT = new TextBox();
            PC_GROUPBOX_KEY_FIELDS = new GroupBox();
            PC_LABEL_TATG_LOGICK_ADDR = new Label();
            PC_INPUT_TARG_LOG_ADDR = new TextBox();
            PC_INPUT_INIT_LOG_ADDR = new TextBox();
            PC_LABEL_INITIAT_PROTOCOL_ADDR = new Label();
            PC_INPUT_PROTOCOL_ID = new TextBox();
            PC_LABEL_PROTOCOL_ID = new Label();
            PC_Input_SPWR_ADDR = new TextBox();
            PC_Label_SPWR_ADDR = new Label();
            PC_hex_cmd_input = new TextBox();
            PC_hex_label = new Label();
            Setting_Connection = new TabPage();
            label2 = new Label();
            label1 = new Label();
            SC_BTN_CLOSE_PORT = new Button();
            SC_BTN_OPEN_PORT = new Button();
            vScrollBar3 = new VScrollBar();
            label20 = new Label();
            SC_LOGOUT_WINDOW = new RichTextBox();
            groupBox7 = new GroupBox();
            SC_BTN_FIND_DEV = new Button();
            vScrollBar2 = new VScrollBar();
            label18 = new Label();
            SC_LISTVIEW_COM_DEV = new ListView();
            Manual_data_configuration = new TabPage();
            MDC_LIST_CMD = new ListView();
            button1 = new Button();
            button17 = new Button();
            button14 = new Button();
            MDC_BUTTON_SEND_CMD = new Button();
            vScrollBar4 = new VScrollBar();
            label29 = new Label();
            MDC_LOGOUT_MSG = new RichTextBox();
            Automatic_data_configuration = new TabPage();
            groupBox15 = new GroupBox();
            vScrollBar6 = new VScrollBar();
            listView2 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            button20 = new Button();
            button18 = new Button();
            button19 = new Button();
            button16 = new Button();
            vScrollBar5 = new VScrollBar();
            label34 = new Label();
            richTextBox4 = new RichTextBox();
            toolTip1 = new ToolTip(components);
            printDialog1 = new PrintDialog();
            MDC_BTN_READ = new Button();
            MDC_BTN_WRITE = new Button();
            MDC_BTN_RES = new Button();
            MDC_GB_TYPEOP = new GroupBox();
            tabControl1.SuspendLayout();
            Package_Configuration.SuspendLayout();
            groupBox13.SuspendLayout();
            groupBox6.SuspendLayout();
            PC_GROUPBOX_INSTRUCTION.SuspendLayout();
            PC_GROUPBOX_NUMB_REPLY_ADDR.SuspendLayout();
            PC_GROUPBOX_CODE_CMD.SuspendLayout();
            PC_GROUPBOX_PACK_TYPE.SuspendLayout();
            PC_GROUPBOX_KEY_FIELDS.SuspendLayout();
            Setting_Connection.SuspendLayout();
            groupBox7.SuspendLayout();
            Manual_data_configuration.SuspendLayout();
            Automatic_data_configuration.SuspendLayout();
            groupBox15.SuspendLayout();
            MDC_GB_TYPEOP.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Package_Configuration);
            tabControl1.Controls.Add(Setting_Connection);
            tabControl1.Controls.Add(Manual_data_configuration);
            tabControl1.Controls.Add(Automatic_data_configuration);
            tabControl1.Location = new Point(0, 1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.ShowToolTips = true;
            tabControl1.Size = new Size(1677, 1642);
            tabControl1.TabIndex = 0;
            // 
            // Package_Configuration
            // 
            Package_Configuration.Controls.Add(groupBox13);
            Package_Configuration.Controls.Add(vScrollBar1);
            Package_Configuration.Controls.Add(PC_LABEL_LOG_INF);
            Package_Configuration.Controls.Add(PC_LOGOUT_TEXTBOX);
            Package_Configuration.Controls.Add(PC_INPUT_DATA_4BYTES);
            Package_Configuration.Controls.Add(PC_LABEL_DATA_4BYTES);
            Package_Configuration.Controls.Add(groupBox6);
            Package_Configuration.Controls.Add(PC_BTN_CALC_DATA_CRC);
            Package_Configuration.Controls.Add(PC_BTN_CALC_HEAD_CRC);
            Package_Configuration.Controls.Add(PC_INPUT_DATA_CRC);
            Package_Configuration.Controls.Add(PC_INPUT_HEAD_CRC);
            Package_Configuration.Controls.Add(PC_LABEL_DATA_CRC);
            Package_Configuration.Controls.Add(PC_LABEL_HEAD_CRC);
            Package_Configuration.Controls.Add(PC_INPUT_DATALEN3BT);
            Package_Configuration.Controls.Add(PC_LABEL_DATA_LEN3BYTES);
            Package_Configuration.Controls.Add(PC_INPUT_REPLY_ADDR);
            Package_Configuration.Controls.Add(PC_LABEL_REPLY_ADDR);
            Package_Configuration.Controls.Add(PC_INPUT_TRANSAC_ID2BT);
            Package_Configuration.Controls.Add(PC_INPUT_ADDR4BT);
            Package_Configuration.Controls.Add(PC_INPUT_EXT_ADDR);
            Package_Configuration.Controls.Add(PC_LABEL_TRANSAC_ID);
            Package_Configuration.Controls.Add(PC_LABEL_ADR4BYTES);
            Package_Configuration.Controls.Add(PC_LABEL_EXT_ADDR);
            Package_Configuration.Controls.Add(PC_INPUT_STATUS);
            Package_Configuration.Controls.Add(PC_LABEL_STATUS);
            Package_Configuration.Controls.Add(PC_INPUT_KEY);
            Package_Configuration.Controls.Add(PC_LABEL_KEY);
            Package_Configuration.Controls.Add(PC_GROUPBOX_INSTRUCTION);
            Package_Configuration.Controls.Add(PC_GROUPBOX_KEY_FIELDS);
            Package_Configuration.Controls.Add(PC_Input_SPWR_ADDR);
            Package_Configuration.Controls.Add(PC_Label_SPWR_ADDR);
            Package_Configuration.Controls.Add(PC_hex_cmd_input);
            Package_Configuration.Controls.Add(PC_hex_label);
            Package_Configuration.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Package_Configuration.Location = new Point(4, 34);
            Package_Configuration.Name = "Package_Configuration";
            Package_Configuration.Padding = new Padding(3);
            Package_Configuration.Size = new Size(1669, 1604);
            Package_Configuration.TabIndex = 0;
            Package_Configuration.Text = "Package Configuration";
            Package_Configuration.ToolTipText = "Конфигурация пакетов данных";
            Package_Configuration.UseVisualStyleBackColor = true;
            Package_Configuration.Click += Package_Configuration_Click;
            // 
            // groupBox13
            // 
            groupBox13.Controls.Add(PC_BTN_CREATE_FILE);
            groupBox13.Controls.Add(PC_CHECKBOX_TXT_FORM);
            groupBox13.Controls.Add(PC_CHECKBOX_BIN_FORM);
            groupBox13.Location = new Point(912, 784);
            groupBox13.Name = "groupBox13";
            groupBox13.Size = new Size(436, 117);
            groupBox13.TabIndex = 40;
            groupBox13.TabStop = false;
            groupBox13.Text = "Create packet file";
            toolTip1.SetToolTip(groupBox13, "Создание пакетного файла");
            // 
            // PC_BTN_CREATE_FILE
            // 
            PC_BTN_CREATE_FILE.Location = new Point(246, 44);
            PC_BTN_CREATE_FILE.Name = "PC_BTN_CREATE_FILE";
            PC_BTN_CREATE_FILE.Size = new Size(184, 63);
            PC_BTN_CREATE_FILE.TabIndex = 45;
            PC_BTN_CREATE_FILE.Text = "Create";
            toolTip1.SetToolTip(PC_BTN_CREATE_FILE, "Создать");
            PC_BTN_CREATE_FILE.UseVisualStyleBackColor = true;
            // 
            // PC_CHECKBOX_TXT_FORM
            // 
            PC_CHECKBOX_TXT_FORM.AutoSize = true;
            PC_CHECKBOX_TXT_FORM.Location = new Point(17, 73);
            PC_CHECKBOX_TXT_FORM.Name = "PC_CHECKBOX_TXT_FORM";
            PC_CHECKBOX_TXT_FORM.Size = new Size(182, 42);
            PC_CHECKBOX_TXT_FORM.TabIndex = 44;
            PC_CHECKBOX_TXT_FORM.Text = "Text format";
            toolTip1.SetToolTip(PC_CHECKBOX_TXT_FORM, "Текстовый формат");
            PC_CHECKBOX_TXT_FORM.UseVisualStyleBackColor = true;
            PC_CHECKBOX_TXT_FORM.Click += CheckBoxHandlerTxt;
            // 
            // PC_CHECKBOX_BIN_FORM
            // 
            PC_CHECKBOX_BIN_FORM.AutoSize = true;
            PC_CHECKBOX_BIN_FORM.Location = new Point(17, 34);
            PC_CHECKBOX_BIN_FORM.Name = "PC_CHECKBOX_BIN_FORM";
            PC_CHECKBOX_BIN_FORM.Size = new Size(210, 42);
            PC_CHECKBOX_BIN_FORM.TabIndex = 0;
            PC_CHECKBOX_BIN_FORM.Text = "Binary format";
            toolTip1.SetToolTip(PC_CHECKBOX_BIN_FORM, "Бинарный формат");
            PC_CHECKBOX_BIN_FORM.UseVisualStyleBackColor = true;
            PC_CHECKBOX_BIN_FORM.Click += CheckBoxHandlerBin;
            // 
            // vScrollBar1
            // 
            vScrollBar1.Location = new Point(1615, 1072);
            vScrollBar1.Name = "vScrollBar1";
            vScrollBar1.Size = new Size(39, 525);
            vScrollBar1.TabIndex = 43;
            // 
            // PC_LABEL_LOG_INF
            // 
            PC_LABEL_LOG_INF.AutoSize = true;
            PC_LABEL_LOG_INF.Location = new Point(19, 1031);
            PC_LABEL_LOG_INF.Name = "PC_LABEL_LOG_INF";
            PC_LABEL_LOG_INF.Size = new Size(371, 38);
            PC_LABEL_LOG_INF.TabIndex = 42;
            PC_LABEL_LOG_INF.Text = "Logging process information";
            toolTip1.SetToolTip(PC_LABEL_LOG_INF, "Логгирование информации о процессе");
            // 
            // PC_LOGOUT_TEXTBOX
            // 
            PC_LOGOUT_TEXTBOX.Location = new Point(8, 1072);
            PC_LOGOUT_TEXTBOX.Name = "PC_LOGOUT_TEXTBOX";
            PC_LOGOUT_TEXTBOX.Size = new Size(1646, 525);
            PC_LOGOUT_TEXTBOX.TabIndex = 41;
            PC_LOGOUT_TEXTBOX.Text = "";
            // 
            // PC_INPUT_DATA_4BYTES
            // 
            PC_INPUT_DATA_4BYTES.Location = new Point(8, 953);
            PC_INPUT_DATA_4BYTES.Name = "PC_INPUT_DATA_4BYTES";
            PC_INPUT_DATA_4BYTES.Size = new Size(1646, 45);
            PC_INPUT_DATA_4BYTES.TabIndex = 40;
            // 
            // PC_LABEL_DATA_4BYTES
            // 
            PC_LABEL_DATA_4BYTES.AutoSize = true;
            PC_LABEL_DATA_4BYTES.Location = new Point(14, 912);
            PC_LABEL_DATA_4BYTES.Name = "PC_LABEL_DATA_4BYTES";
            PC_LABEL_DATA_4BYTES.Size = new Size(187, 38);
            PC_LABEL_DATA_4BYTES.TabIndex = 39;
            PC_LABEL_DATA_4BYTES.Text = "Data (4 bytes)";
            toolTip1.SetToolTip(PC_LABEL_DATA_4BYTES, "Данные по 4 байта");
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(PC_RADIO_EEP);
            groupBox6.Controls.Add(PC_RADIO_EOP);
            groupBox6.Location = new Point(1354, 784);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(300, 117);
            groupBox6.TabIndex = 38;
            groupBox6.TabStop = false;
            groupBox6.Text = "End-Of-Packet Symbol";
            toolTip1.SetToolTip(groupBox6, "Символ конца пакета");
            // 
            // PC_RADIO_EEP
            // 
            PC_RADIO_EEP.AutoSize = true;
            PC_RADIO_EEP.Location = new Point(203, 72);
            PC_RADIO_EEP.Name = "PC_RADIO_EEP";
            PC_RADIO_EEP.Size = new Size(86, 42);
            PC_RADIO_EEP.TabIndex = 39;
            PC_RADIO_EEP.TabStop = true;
            PC_RADIO_EEP.Text = "EEP";
            toolTip1.SetToolTip(PC_RADIO_EEP, "Символ конца файла");
            PC_RADIO_EEP.UseVisualStyleBackColor = true;
            // 
            // PC_RADIO_EOP
            // 
            PC_RADIO_EOP.AutoSize = true;
            PC_RADIO_EOP.Location = new Point(15, 73);
            PC_RADIO_EOP.Name = "PC_RADIO_EOP";
            PC_RADIO_EOP.Size = new Size(93, 42);
            PC_RADIO_EOP.TabIndex = 0;
            PC_RADIO_EOP.TabStop = true;
            PC_RADIO_EOP.Text = "EOP";
            toolTip1.SetToolTip(PC_RADIO_EOP, "Символ конца программы");
            PC_RADIO_EOP.UseVisualStyleBackColor = true;
            // 
            // PC_BTN_CALC_DATA_CRC
            // 
            PC_BTN_CALC_DATA_CRC.Location = new Point(766, 856);
            PC_BTN_CALC_DATA_CRC.Name = "PC_BTN_CALC_DATA_CRC";
            PC_BTN_CALC_DATA_CRC.Size = new Size(140, 45);
            PC_BTN_CALC_DATA_CRC.TabIndex = 37;
            PC_BTN_CALC_DATA_CRC.Text = "Calculate";
            toolTip1.SetToolTip(PC_BTN_CALC_DATA_CRC, "Рассчитать");
            PC_BTN_CALC_DATA_CRC.UseVisualStyleBackColor = true;
            // 
            // PC_BTN_CALC_HEAD_CRC
            // 
            PC_BTN_CALC_HEAD_CRC.Location = new Point(766, 805);
            PC_BTN_CALC_HEAD_CRC.Name = "PC_BTN_CALC_HEAD_CRC";
            PC_BTN_CALC_HEAD_CRC.Size = new Size(140, 45);
            PC_BTN_CALC_HEAD_CRC.TabIndex = 36;
            PC_BTN_CALC_HEAD_CRC.Text = "Calculate";
            toolTip1.SetToolTip(PC_BTN_CALC_HEAD_CRC, "Рассчитать");
            PC_BTN_CALC_HEAD_CRC.UseVisualStyleBackColor = true;
            // 
            // PC_INPUT_DATA_CRC
            // 
            PC_INPUT_DATA_CRC.Location = new Point(610, 856);
            PC_INPUT_DATA_CRC.Name = "PC_INPUT_DATA_CRC";
            PC_INPUT_DATA_CRC.Size = new Size(150, 45);
            PC_INPUT_DATA_CRC.TabIndex = 35;
            // 
            // PC_INPUT_HEAD_CRC
            // 
            PC_INPUT_HEAD_CRC.Location = new Point(610, 805);
            PC_INPUT_HEAD_CRC.Name = "PC_INPUT_HEAD_CRC";
            PC_INPUT_HEAD_CRC.Size = new Size(150, 45);
            PC_INPUT_HEAD_CRC.TabIndex = 34;
            // 
            // PC_LABEL_DATA_CRC
            // 
            PC_LABEL_DATA_CRC.AutoSize = true;
            PC_LABEL_DATA_CRC.Location = new Point(471, 853);
            PC_LABEL_DATA_CRC.Name = "PC_LABEL_DATA_CRC";
            PC_LABEL_DATA_CRC.Size = new Size(133, 38);
            PC_LABEL_DATA_CRC.TabIndex = 33;
            PC_LABEL_DATA_CRC.Text = "Data CRC";
            toolTip1.SetToolTip(PC_LABEL_DATA_CRC, "Данные контрольной суммы");
            PC_LABEL_DATA_CRC.Click += label14_Click;
            // 
            // PC_LABEL_HEAD_CRC
            // 
            PC_LABEL_HEAD_CRC.AutoSize = true;
            PC_LABEL_HEAD_CRC.Location = new Point(438, 805);
            PC_LABEL_HEAD_CRC.Name = "PC_LABEL_HEAD_CRC";
            PC_LABEL_HEAD_CRC.Size = new Size(166, 38);
            PC_LABEL_HEAD_CRC.TabIndex = 32;
            PC_LABEL_HEAD_CRC.Text = "Header CRC";
            toolTip1.SetToolTip(PC_LABEL_HEAD_CRC, "Заголовое контрольной суммы");
            // 
            // PC_INPUT_DATALEN3BT
            // 
            PC_INPUT_DATALEN3BT.Location = new Point(8, 846);
            PC_INPUT_DATALEN3BT.Name = "PC_INPUT_DATALEN3BT";
            PC_INPUT_DATALEN3BT.Size = new Size(286, 45);
            PC_INPUT_DATALEN3BT.TabIndex = 31;
            // 
            // PC_LABEL_DATA_LEN3BYTES
            // 
            PC_LABEL_DATA_LEN3BYTES.AutoSize = true;
            PC_LABEL_DATA_LEN3BYTES.Location = new Point(14, 805);
            PC_LABEL_DATA_LEN3BYTES.Name = "PC_LABEL_DATA_LEN3BYTES";
            PC_LABEL_DATA_LEN3BYTES.Size = new Size(280, 38);
            PC_LABEL_DATA_LEN3BYTES.TabIndex = 30;
            PC_LABEL_DATA_LEN3BYTES.Text = "Data Length (3 bytes)";
            toolTip1.SetToolTip(PC_LABEL_DATA_LEN3BYTES, "Длина данных (3 байта)");
            // 
            // PC_INPUT_REPLY_ADDR
            // 
            PC_INPUT_REPLY_ADDR.Location = new Point(8, 718);
            PC_INPUT_REPLY_ADDR.Name = "PC_INPUT_REPLY_ADDR";
            PC_INPUT_REPLY_ADDR.Size = new Size(1646, 45);
            PC_INPUT_REPLY_ADDR.TabIndex = 29;
            // 
            // PC_LABEL_REPLY_ADDR
            // 
            PC_LABEL_REPLY_ADDR.AutoSize = true;
            PC_LABEL_REPLY_ADDR.Location = new Point(14, 677);
            PC_LABEL_REPLY_ADDR.Name = "PC_LABEL_REPLY_ADDR";
            PC_LABEL_REPLY_ADDR.Size = new Size(192, 38);
            PC_LABEL_REPLY_ADDR.TabIndex = 28;
            PC_LABEL_REPLY_ADDR.Text = "Reply Address";
            toolTip1.SetToolTip(PC_LABEL_REPLY_ADDR, "Адрес ответа");
            // 
            // PC_INPUT_TRANSAC_ID2BT
            // 
            PC_INPUT_TRANSAC_ID2BT.Location = new Point(1265, 620);
            PC_INPUT_TRANSAC_ID2BT.Name = "PC_INPUT_TRANSAC_ID2BT";
            PC_INPUT_TRANSAC_ID2BT.Size = new Size(389, 45);
            PC_INPUT_TRANSAC_ID2BT.TabIndex = 27;
            PC_INPUT_TRANSAC_ID2BT.TextChanged += textBox11_TextChanged;
            // 
            // PC_INPUT_ADDR4BT
            // 
            PC_INPUT_ADDR4BT.Location = new Point(789, 620);
            PC_INPUT_ADDR4BT.Name = "PC_INPUT_ADDR4BT";
            PC_INPUT_ADDR4BT.Size = new Size(238, 45);
            PC_INPUT_ADDR4BT.TabIndex = 26;
            // 
            // PC_INPUT_EXT_ADDR
            // 
            PC_INPUT_EXT_ADDR.Location = new Point(523, 620);
            PC_INPUT_EXT_ADDR.Name = "PC_INPUT_EXT_ADDR";
            PC_INPUT_EXT_ADDR.Size = new Size(238, 45);
            PC_INPUT_EXT_ADDR.TabIndex = 25;
            // 
            // PC_LABEL_TRANSAC_ID
            // 
            PC_LABEL_TRANSAC_ID.AutoSize = true;
            PC_LABEL_TRANSAC_ID.Location = new Point(1265, 579);
            PC_LABEL_TRANSAC_ID.Name = "PC_LABEL_TRANSAC_ID";
            PC_LABEL_TRANSAC_ID.Size = new Size(389, 38);
            PC_LABEL_TRANSAC_ID.TabIndex = 24;
            PC_LABEL_TRANSAC_ID.Text = "Transaction Identifier (2 bytes)";
            toolTip1.SetToolTip(PC_LABEL_TRANSAC_ID, "Идентификатор транзакции (2 байта)");
            // 
            // PC_LABEL_ADR4BYTES
            // 
            PC_LABEL_ADR4BYTES.AutoSize = true;
            PC_LABEL_ADR4BYTES.Location = new Point(789, 579);
            PC_LABEL_ADR4BYTES.Name = "PC_LABEL_ADR4BYTES";
            PC_LABEL_ADR4BYTES.Size = new Size(229, 38);
            PC_LABEL_ADR4BYTES.TabIndex = 23;
            PC_LABEL_ADR4BYTES.Text = "Address (4 bytes)";
            toolTip1.SetToolTip(PC_LABEL_ADR4BYTES, "Адрес 4 байта");
            // 
            // PC_LABEL_EXT_ADDR
            // 
            PC_LABEL_EXT_ADDR.AutoSize = true;
            PC_LABEL_EXT_ADDR.Location = new Point(523, 579);
            PC_LABEL_EXT_ADDR.Name = "PC_LABEL_EXT_ADDR";
            PC_LABEL_EXT_ADDR.Size = new Size(238, 38);
            PC_LABEL_EXT_ADDR.TabIndex = 22;
            PC_LABEL_EXT_ADDR.Text = "Extended Address";
            toolTip1.SetToolTip(PC_LABEL_EXT_ADDR, "Расширенный адрес");
            PC_LABEL_EXT_ADDR.Click += label8_Click;
            // 
            // PC_INPUT_STATUS
            // 
            PC_INPUT_STATUS.Location = new Point(177, 620);
            PC_INPUT_STATUS.Name = "PC_INPUT_STATUS";
            PC_INPUT_STATUS.Size = new Size(150, 45);
            PC_INPUT_STATUS.TabIndex = 21;
            // 
            // PC_LABEL_STATUS
            // 
            PC_LABEL_STATUS.AutoSize = true;
            PC_LABEL_STATUS.Location = new Point(183, 579);
            PC_LABEL_STATUS.Name = "PC_LABEL_STATUS";
            PC_LABEL_STATUS.Size = new Size(91, 38);
            PC_LABEL_STATUS.TabIndex = 20;
            PC_LABEL_STATUS.Text = "Status";
            toolTip1.SetToolTip(PC_LABEL_STATUS, "Статус");
            // 
            // PC_INPUT_KEY
            // 
            PC_INPUT_KEY.Location = new Point(8, 620);
            PC_INPUT_KEY.Name = "PC_INPUT_KEY";
            PC_INPUT_KEY.Size = new Size(150, 45);
            PC_INPUT_KEY.TabIndex = 19;
            // 
            // PC_LABEL_KEY
            // 
            PC_LABEL_KEY.AutoSize = true;
            PC_LABEL_KEY.Location = new Point(14, 579);
            PC_LABEL_KEY.Name = "PC_LABEL_KEY";
            PC_LABEL_KEY.Size = new Size(62, 38);
            PC_LABEL_KEY.TabIndex = 18;
            PC_LABEL_KEY.Text = "Key";
            toolTip1.SetToolTip(PC_LABEL_KEY, "Ключ");
            // 
            // PC_GROUPBOX_INSTRUCTION
            // 
            PC_GROUPBOX_INSTRUCTION.Controls.Add(PC_GROUPBOX_NUMB_REPLY_ADDR);
            PC_GROUPBOX_INSTRUCTION.Controls.Add(PC_GROUPBOX_CODE_CMD);
            PC_GROUPBOX_INSTRUCTION.Controls.Add(PC_GROUPBOX_PACK_TYPE);
            PC_GROUPBOX_INSTRUCTION.Controls.Add(PC_INPUT_INSTRUCT);
            PC_GROUPBOX_INSTRUCTION.Location = new Point(523, 269);
            PC_GROUPBOX_INSTRUCTION.Name = "PC_GROUPBOX_INSTRUCTION";
            PC_GROUPBOX_INSTRUCTION.Size = new Size(1127, 285);
            PC_GROUPBOX_INSTRUCTION.TabIndex = 17;
            PC_GROUPBOX_INSTRUCTION.TabStop = false;
            PC_GROUPBOX_INSTRUCTION.Text = "Instruction";
            toolTip1.SetToolTip(PC_GROUPBOX_INSTRUCTION, "Инструкции");
            // 
            // PC_GROUPBOX_NUMB_REPLY_ADDR
            // 
            PC_GROUPBOX_NUMB_REPLY_ADDR.Controls.Add(PC_RADIO_NUM12);
            PC_GROUPBOX_NUMB_REPLY_ADDR.Controls.Add(PC_RADIO_NUM8);
            PC_GROUPBOX_NUMB_REPLY_ADDR.Controls.Add(PC_RADIO_NUM4);
            PC_GROUPBOX_NUMB_REPLY_ADDR.Controls.Add(PC_RADIO_NUM0);
            PC_GROUPBOX_NUMB_REPLY_ADDR.Location = new Point(898, 29);
            PC_GROUPBOX_NUMB_REPLY_ADDR.Name = "PC_GROUPBOX_NUMB_REPLY_ADDR";
            PC_GROUPBOX_NUMB_REPLY_ADDR.Size = new Size(233, 244);
            PC_GROUPBOX_NUMB_REPLY_ADDR.TabIndex = 15;
            PC_GROUPBOX_NUMB_REPLY_ADDR.TabStop = false;
            PC_GROUPBOX_NUMB_REPLY_ADDR.Text = "Number of reply addresses";
            toolTip1.SetToolTip(PC_GROUPBOX_NUMB_REPLY_ADDR, "Количество ответных адресов");
            // 
            // PC_RADIO_NUM12
            // 
            PC_RADIO_NUM12.AutoSize = true;
            PC_RADIO_NUM12.Location = new Point(17, 196);
            PC_RADIO_NUM12.Name = "PC_RADIO_NUM12";
            PC_RADIO_NUM12.Size = new Size(72, 42);
            PC_RADIO_NUM12.TabIndex = 3;
            PC_RADIO_NUM12.TabStop = true;
            PC_RADIO_NUM12.Text = "12";
            PC_RADIO_NUM12.UseVisualStyleBackColor = true;
            PC_RADIO_NUM12.CheckedChanged += radioButton6_CheckedChanged;
            // 
            // PC_RADIO_NUM8
            // 
            PC_RADIO_NUM8.AutoSize = true;
            PC_RADIO_NUM8.Location = new Point(17, 157);
            PC_RADIO_NUM8.Name = "PC_RADIO_NUM8";
            PC_RADIO_NUM8.Size = new Size(57, 42);
            PC_RADIO_NUM8.TabIndex = 2;
            PC_RADIO_NUM8.TabStop = true;
            PC_RADIO_NUM8.Text = "8";
            PC_RADIO_NUM8.UseVisualStyleBackColor = true;
            // 
            // PC_RADIO_NUM4
            // 
            PC_RADIO_NUM4.AutoSize = true;
            PC_RADIO_NUM4.Location = new Point(17, 121);
            PC_RADIO_NUM4.Name = "PC_RADIO_NUM4";
            PC_RADIO_NUM4.Size = new Size(57, 42);
            PC_RADIO_NUM4.TabIndex = 1;
            PC_RADIO_NUM4.TabStop = true;
            PC_RADIO_NUM4.Text = "4";
            PC_RADIO_NUM4.UseVisualStyleBackColor = true;
            // 
            // PC_RADIO_NUM0
            // 
            PC_RADIO_NUM0.AutoSize = true;
            PC_RADIO_NUM0.Location = new Point(17, 84);
            PC_RADIO_NUM0.Name = "PC_RADIO_NUM0";
            PC_RADIO_NUM0.Size = new Size(57, 42);
            PC_RADIO_NUM0.TabIndex = 0;
            PC_RADIO_NUM0.TabStop = true;
            PC_RADIO_NUM0.Text = "0";
            PC_RADIO_NUM0.UseVisualStyleBackColor = true;
            // 
            // PC_GROUPBOX_CODE_CMD
            // 
            PC_GROUPBOX_CODE_CMD.Controls.Add(PC_CHECKBOX_INC_ADDR);
            PC_GROUPBOX_CODE_CMD.Controls.Add(PC_CHECKBOX_REPLY);
            PC_GROUPBOX_CODE_CMD.Controls.Add(PC_CHECKBOX_VERIFU);
            PC_GROUPBOX_CODE_CMD.Controls.Add(PC_CHECKBOX_RW);
            PC_GROUPBOX_CODE_CMD.Location = new Point(312, 29);
            PC_GROUPBOX_CODE_CMD.Name = "PC_GROUPBOX_CODE_CMD";
            PC_GROUPBOX_CODE_CMD.Size = new Size(580, 244);
            PC_GROUPBOX_CODE_CMD.TabIndex = 14;
            PC_GROUPBOX_CODE_CMD.TabStop = false;
            PC_GROUPBOX_CODE_CMD.Text = "Code command";
            toolTip1.SetToolTip(PC_GROUPBOX_CODE_CMD, "Код команды");
            PC_GROUPBOX_CODE_CMD.Enter += groupBox4_Enter;
            // 
            // PC_CHECKBOX_INC_ADDR
            // 
            PC_CHECKBOX_INC_ADDR.AutoSize = true;
            PC_CHECKBOX_INC_ADDR.Location = new Point(16, 188);
            PC_CHECKBOX_INC_ADDR.Name = "PC_CHECKBOX_INC_ADDR";
            PC_CHECKBOX_INC_ADDR.Size = new Size(271, 42);
            PC_CHECKBOX_INC_ADDR.TabIndex = 18;
            PC_CHECKBOX_INC_ADDR.Text = "Increment address";
            toolTip1.SetToolTip(PC_CHECKBOX_INC_ADDR, "Инкрементный адрес");
            PC_CHECKBOX_INC_ADDR.UseVisualStyleBackColor = true;
            // 
            // PC_CHECKBOX_REPLY
            // 
            PC_CHECKBOX_REPLY.AutoSize = true;
            PC_CHECKBOX_REPLY.Location = new Point(16, 140);
            PC_CHECKBOX_REPLY.Name = "PC_CHECKBOX_REPLY";
            PC_CHECKBOX_REPLY.Size = new Size(111, 42);
            PC_CHECKBOX_REPLY.TabIndex = 19;
            PC_CHECKBOX_REPLY.Text = "Reply";
            toolTip1.SetToolTip(PC_CHECKBOX_REPLY, "Ответ");
            PC_CHECKBOX_REPLY.UseVisualStyleBackColor = true;
            // 
            // PC_CHECKBOX_VERIFU
            // 
            PC_CHECKBOX_VERIFU.AutoSize = true;
            PC_CHECKBOX_VERIFU.Location = new Point(16, 92);
            PC_CHECKBOX_VERIFU.Name = "PC_CHECKBOX_VERIFU";
            PC_CHECKBOX_VERIFU.Size = new Size(332, 42);
            PC_CHECKBOX_VERIFU.TabIndex = 18;
            PC_CHECKBOX_VERIFU.Text = "Verify data before write";
            toolTip1.SetToolTip(PC_CHECKBOX_VERIFU, "Верификация данных после записи");
            PC_CHECKBOX_VERIFU.UseVisualStyleBackColor = true;
            // 
            // PC_CHECKBOX_RW
            // 
            PC_CHECKBOX_RW.AutoSize = true;
            PC_CHECKBOX_RW.Location = new Point(16, 44);
            PC_CHECKBOX_RW.Name = "PC_CHECKBOX_RW";
            PC_CHECKBOX_RW.Size = new Size(182, 42);
            PC_CHECKBOX_RW.TabIndex = 0;
            PC_CHECKBOX_RW.Text = "Write/Read";
            toolTip1.SetToolTip(PC_CHECKBOX_RW, "Запись/Чтение");
            PC_CHECKBOX_RW.UseVisualStyleBackColor = true;
            // 
            // PC_GROUPBOX_PACK_TYPE
            // 
            PC_GROUPBOX_PACK_TYPE.Controls.Add(PC_RADIO_CMD);
            PC_GROUPBOX_PACK_TYPE.Controls.Add(PC_RADIO_ANSWER);
            PC_GROUPBOX_PACK_TYPE.Location = new Point(6, 129);
            PC_GROUPBOX_PACK_TYPE.Name = "PC_GROUPBOX_PACK_TYPE";
            PC_GROUPBOX_PACK_TYPE.Size = new Size(300, 150);
            PC_GROUPBOX_PACK_TYPE.TabIndex = 13;
            PC_GROUPBOX_PACK_TYPE.TabStop = false;
            PC_GROUPBOX_PACK_TYPE.Text = "Packet Type";
            toolTip1.SetToolTip(PC_GROUPBOX_PACK_TYPE, "Тип пакета");
            // 
            // PC_RADIO_CMD
            // 
            PC_RADIO_CMD.AutoSize = true;
            PC_RADIO_CMD.Location = new Point(15, 44);
            PC_RADIO_CMD.Name = "PC_RADIO_CMD";
            PC_RADIO_CMD.Size = new Size(169, 42);
            PC_RADIO_CMD.TabIndex = 14;
            PC_RADIO_CMD.TabStop = true;
            PC_RADIO_CMD.Text = "Command";
            toolTip1.SetToolTip(PC_RADIO_CMD, "Команда");
            PC_RADIO_CMD.UseVisualStyleBackColor = true;
            PC_RADIO_CMD.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // PC_RADIO_ANSWER
            // 
            PC_RADIO_ANSWER.AutoSize = true;
            PC_RADIO_ANSWER.Location = new Point(15, 102);
            PC_RADIO_ANSWER.Name = "PC_RADIO_ANSWER";
            PC_RADIO_ANSWER.Size = new Size(133, 42);
            PC_RADIO_ANSWER.TabIndex = 15;
            PC_RADIO_ANSWER.TabStop = true;
            PC_RADIO_ANSWER.Text = "Answer";
            toolTip1.SetToolTip(PC_RADIO_ANSWER, "Ответ");
            PC_RADIO_ANSWER.UseVisualStyleBackColor = true;
            // 
            // PC_INPUT_INSTRUCT
            // 
            PC_INPUT_INSTRUCT.Location = new Point(4, 52);
            PC_INPUT_INSTRUCT.Name = "PC_INPUT_INSTRUCT";
            PC_INPUT_INSTRUCT.Size = new Size(150, 45);
            PC_INPUT_INSTRUCT.TabIndex = 12;
            // 
            // PC_GROUPBOX_KEY_FIELDS
            // 
            PC_GROUPBOX_KEY_FIELDS.Controls.Add(PC_LABEL_TATG_LOGICK_ADDR);
            PC_GROUPBOX_KEY_FIELDS.Controls.Add(PC_INPUT_TARG_LOG_ADDR);
            PC_GROUPBOX_KEY_FIELDS.Controls.Add(PC_INPUT_INIT_LOG_ADDR);
            PC_GROUPBOX_KEY_FIELDS.Controls.Add(PC_LABEL_INITIAT_PROTOCOL_ADDR);
            PC_GROUPBOX_KEY_FIELDS.Controls.Add(PC_INPUT_PROTOCOL_ID);
            PC_GROUPBOX_KEY_FIELDS.Controls.Add(PC_LABEL_PROTOCOL_ID);
            PC_GROUPBOX_KEY_FIELDS.Location = new Point(8, 269);
            PC_GROUPBOX_KEY_FIELDS.Name = "PC_GROUPBOX_KEY_FIELDS";
            PC_GROUPBOX_KEY_FIELDS.Size = new Size(509, 285);
            PC_GROUPBOX_KEY_FIELDS.TabIndex = 16;
            PC_GROUPBOX_KEY_FIELDS.TabStop = false;
            PC_GROUPBOX_KEY_FIELDS.Text = "Key fields";
            toolTip1.SetToolTip(PC_GROUPBOX_KEY_FIELDS, "Ключевые поля");
            // 
            // PC_LABEL_TATG_LOGICK_ADDR
            // 
            PC_LABEL_TATG_LOGICK_ADDR.AutoSize = true;
            PC_LABEL_TATG_LOGICK_ADDR.Location = new Point(25, 52);
            PC_LABEL_TATG_LOGICK_ADDR.Name = "PC_LABEL_TATG_LOGICK_ADDR";
            PC_LABEL_TATG_LOGICK_ADDR.Size = new Size(294, 38);
            PC_LABEL_TATG_LOGICK_ADDR.TabIndex = 5;
            PC_LABEL_TATG_LOGICK_ADDR.Text = "Target Logical Address";
            toolTip1.SetToolTip(PC_LABEL_TATG_LOGICK_ADDR, "Логическая адресс целевого устройства");
            // 
            // PC_INPUT_TARG_LOG_ADDR
            // 
            PC_INPUT_TARG_LOG_ADDR.Location = new Point(336, 52);
            PC_INPUT_TARG_LOG_ADDR.Name = "PC_INPUT_TARG_LOG_ADDR";
            PC_INPUT_TARG_LOG_ADDR.Size = new Size(150, 45);
            PC_INPUT_TARG_LOG_ADDR.TabIndex = 8;
            // 
            // PC_INPUT_INIT_LOG_ADDR
            // 
            PC_INPUT_INIT_LOG_ADDR.Location = new Point(336, 103);
            PC_INPUT_INIT_LOG_ADDR.Name = "PC_INPUT_INIT_LOG_ADDR";
            PC_INPUT_INIT_LOG_ADDR.Size = new Size(150, 45);
            PC_INPUT_INIT_LOG_ADDR.TabIndex = 10;
            // 
            // PC_LABEL_INITIAT_PROTOCOL_ADDR
            // 
            PC_LABEL_INITIAT_PROTOCOL_ADDR.AutoSize = true;
            PC_LABEL_INITIAT_PROTOCOL_ADDR.Location = new Point(6, 103);
            PC_LABEL_INITIAT_PROTOCOL_ADDR.Name = "PC_LABEL_INITIAT_PROTOCOL_ADDR";
            PC_LABEL_INITIAT_PROTOCOL_ADDR.Size = new Size(313, 38);
            PC_LABEL_INITIAT_PROTOCOL_ADDR.TabIndex = 6;
            PC_LABEL_INITIAT_PROTOCOL_ADDR.Text = "Initiator Logical Address";
            toolTip1.SetToolTip(PC_LABEL_INITIAT_PROTOCOL_ADDR, "Логическая адресс инициатора");
            // 
            // PC_INPUT_PROTOCOL_ID
            // 
            PC_INPUT_PROTOCOL_ID.Location = new Point(336, 154);
            PC_INPUT_PROTOCOL_ID.Name = "PC_INPUT_PROTOCOL_ID";
            PC_INPUT_PROTOCOL_ID.Size = new Size(150, 45);
            PC_INPUT_PROTOCOL_ID.TabIndex = 9;
            // 
            // PC_LABEL_PROTOCOL_ID
            // 
            PC_LABEL_PROTOCOL_ID.AutoSize = true;
            PC_LABEL_PROTOCOL_ID.Location = new Point(80, 154);
            PC_LABEL_PROTOCOL_ID.Name = "PC_LABEL_PROTOCOL_ID";
            PC_LABEL_PROTOCOL_ID.Size = new Size(239, 38);
            PC_LABEL_PROTOCOL_ID.TabIndex = 7;
            PC_LABEL_PROTOCOL_ID.Text = "Protocol Identifier";
            toolTip1.SetToolTip(PC_LABEL_PROTOCOL_ID, "Идентификатор протокола");
            // 
            // PC_Input_SPWR_ADDR
            // 
            PC_Input_SPWR_ADDR.Location = new Point(8, 176);
            PC_Input_SPWR_ADDR.Name = "PC_Input_SPWR_ADDR";
            PC_Input_SPWR_ADDR.Size = new Size(1642, 45);
            PC_Input_SPWR_ADDR.TabIndex = 3;
            // 
            // PC_Label_SPWR_ADDR
            // 
            PC_Label_SPWR_ADDR.AutoSize = true;
            PC_Label_SPWR_ADDR.Location = new Point(8, 135);
            PC_Label_SPWR_ADDR.Name = "PC_Label_SPWR_ADDR";
            PC_Label_SPWR_ADDR.Size = new Size(261, 38);
            PC_Label_SPWR_ADDR.TabIndex = 2;
            PC_Label_SPWR_ADDR.Text = "SpaceWare Address";
            toolTip1.SetToolTip(PC_Label_SPWR_ADDR, "Адрес SpaceWare");
            // 
            // PC_hex_cmd_input
            // 
            PC_hex_cmd_input.Location = new Point(141, 12);
            PC_hex_cmd_input.Name = "PC_hex_cmd_input";
            PC_hex_cmd_input.Size = new Size(1509, 45);
            PC_hex_cmd_input.TabIndex = 1;
            // 
            // PC_hex_label
            // 
            PC_hex_label.AutoSize = true;
            PC_hex_label.Font = new Font("Tahoma", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            PC_hex_label.Location = new Point(8, 18);
            PC_hex_label.Name = "PC_hex_label";
            PC_hex_label.Size = new Size(129, 34);
            PC_hex_label.TabIndex = 0;
            PC_hex_label.Text = "HEX data";
            PC_hex_label.Click += label1_Click;
            // 
            // Setting_Connection
            // 
            Setting_Connection.Controls.Add(label2);
            Setting_Connection.Controls.Add(label1);
            Setting_Connection.Controls.Add(SC_BTN_CLOSE_PORT);
            Setting_Connection.Controls.Add(SC_BTN_OPEN_PORT);
            Setting_Connection.Controls.Add(vScrollBar3);
            Setting_Connection.Controls.Add(label20);
            Setting_Connection.Controls.Add(SC_LOGOUT_WINDOW);
            Setting_Connection.Controls.Add(groupBox7);
            Setting_Connection.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Setting_Connection.Location = new Point(4, 34);
            Setting_Connection.Name = "Setting_Connection";
            Setting_Connection.Padding = new Padding(3);
            Setting_Connection.Size = new Size(1669, 1604);
            Setting_Connection.TabIndex = 1;
            Setting_Connection.Text = "Settings Connection";
            Setting_Connection.ToolTipText = "Настройки подключения";
            Setting_Connection.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(740, 40);
            label2.Name = "label2";
            label2.Size = new Size(107, 38);
            label2.TabIndex = 50;
            label2.Text = "115200";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(506, 40);
            label1.Name = "label1";
            label1.Size = new Size(243, 38);
            label1.TabIndex = 49;
            label1.Text = "Baudrate (default):";
            // 
            // SC_BTN_CLOSE_PORT
            // 
            SC_BTN_CLOSE_PORT.Location = new Point(267, 451);
            SC_BTN_CLOSE_PORT.Name = "SC_BTN_CLOSE_PORT";
            SC_BTN_CLOSE_PORT.Size = new Size(213, 87);
            SC_BTN_CLOSE_PORT.TabIndex = 48;
            SC_BTN_CLOSE_PORT.Text = "Close Port (Disconnected)";
            toolTip1.SetToolTip(SC_BTN_CLOSE_PORT, "Закрыть порт (Отключиться)");
            SC_BTN_CLOSE_PORT.UseVisualStyleBackColor = true;
            // 
            // SC_BTN_OPEN_PORT
            // 
            SC_BTN_OPEN_PORT.Location = new Point(23, 451);
            SC_BTN_OPEN_PORT.Name = "SC_BTN_OPEN_PORT";
            SC_BTN_OPEN_PORT.Size = new Size(201, 87);
            SC_BTN_OPEN_PORT.TabIndex = 47;
            SC_BTN_OPEN_PORT.Text = "Open Port (Connected)";
            toolTip1.SetToolTip(SC_BTN_OPEN_PORT, "Открыть порт (подключиться)");
            SC_BTN_OPEN_PORT.UseVisualStyleBackColor = true;
            // 
            // vScrollBar3
            // 
            vScrollBar3.Location = new Point(1619, 693);
            vScrollBar3.Name = "vScrollBar3";
            vScrollBar3.Size = new Size(39, 901);
            vScrollBar3.TabIndex = 46;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(29, 652);
            label20.Name = "label20";
            label20.Size = new Size(371, 38);
            label20.TabIndex = 45;
            label20.Text = "Logging process information";
            toolTip1.SetToolTip(label20, "Логгирование информации о процессе");
            // 
            // SC_LOGOUT_WINDOW
            // 
            SC_LOGOUT_WINDOW.Location = new Point(12, 693);
            SC_LOGOUT_WINDOW.Name = "SC_LOGOUT_WINDOW";
            SC_LOGOUT_WINDOW.Size = new Size(1646, 901);
            SC_LOGOUT_WINDOW.TabIndex = 44;
            SC_LOGOUT_WINDOW.Text = "";
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(SC_BTN_FIND_DEV);
            groupBox7.Controls.Add(vScrollBar2);
            groupBox7.Controls.Add(label18);
            groupBox7.Controls.Add(SC_LISTVIEW_COM_DEV);
            groupBox7.Location = new Point(23, 22);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(457, 423);
            groupBox7.TabIndex = 6;
            groupBox7.TabStop = false;
            groupBox7.Text = "Search for connected devices";
            toolTip1.SetToolTip(groupBox7, "Поиск подключенных устройств");
            // 
            // SC_BTN_FIND_DEV
            // 
            SC_BTN_FIND_DEV.Location = new Point(6, 44);
            SC_BTN_FIND_DEV.Name = "SC_BTN_FIND_DEV";
            SC_BTN_FIND_DEV.Size = new Size(112, 52);
            SC_BTN_FIND_DEV.TabIndex = 1;
            SC_BTN_FIND_DEV.Text = "Find";
            toolTip1.SetToolTip(SC_BTN_FIND_DEV, "Поиск");
            SC_BTN_FIND_DEV.UseVisualStyleBackColor = true;
            // 
            // vScrollBar2
            // 
            vScrollBar2.Location = new Point(412, 140);
            vScrollBar2.Name = "vScrollBar2";
            vScrollBar2.Size = new Size(39, 274);
            vScrollBar2.TabIndex = 5;
            vScrollBar2.Scroll += vScrollBar2_Scroll;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(1, 99);
            label18.Name = "label18";
            label18.Size = new Size(200, 38);
            label18.TabIndex = 4;
            label18.Text = "Found devices:";
            toolTip1.SetToolTip(label18, "Найденные устройства");
            // 
            // SC_LISTVIEW_COM_DEV
            // 
            SC_LISTVIEW_COM_DEV.Location = new Point(6, 140);
            SC_LISTVIEW_COM_DEV.Name = "SC_LISTVIEW_COM_DEV";
            SC_LISTVIEW_COM_DEV.Size = new Size(445, 274);
            SC_LISTVIEW_COM_DEV.TabIndex = 3;
            SC_LISTVIEW_COM_DEV.UseCompatibleStateImageBehavior = false;
            // 
            // Manual_data_configuration
            // 
            Manual_data_configuration.Controls.Add(MDC_GB_TYPEOP);
            Manual_data_configuration.Controls.Add(MDC_LIST_CMD);
            Manual_data_configuration.Controls.Add(button1);
            Manual_data_configuration.Controls.Add(button17);
            Manual_data_configuration.Controls.Add(button14);
            Manual_data_configuration.Controls.Add(MDC_BUTTON_SEND_CMD);
            Manual_data_configuration.Controls.Add(vScrollBar4);
            Manual_data_configuration.Controls.Add(label29);
            Manual_data_configuration.Controls.Add(MDC_LOGOUT_MSG);
            Manual_data_configuration.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Manual_data_configuration.Location = new Point(4, 34);
            Manual_data_configuration.Name = "Manual_data_configuration";
            Manual_data_configuration.Padding = new Padding(3);
            Manual_data_configuration.Size = new Size(1669, 1604);
            Manual_data_configuration.TabIndex = 2;
            Manual_data_configuration.Text = "Manual data configuration";
            Manual_data_configuration.ToolTipText = "Ручная настройка данных";
            Manual_data_configuration.UseVisualStyleBackColor = true;
            Manual_data_configuration.Click += Manual_data_configuration_Click;
            // 
            // MDC_LIST_CMD
            // 
            MDC_LIST_CMD.AutoArrange = false;
            MDC_LIST_CMD.Location = new Point(8, 364);
            MDC_LIST_CMD.Name = "MDC_LIST_CMD";
            MDC_LIST_CMD.Size = new Size(511, 244);
            MDC_LIST_CMD.TabIndex = 63;
            MDC_LIST_CMD.UseCompatibleStateImageBehavior = false;
            MDC_LIST_CMD.SelectedIndexChanged += MDC_LIST_CMD_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(920, 614);
            button1.Name = "button1";
            button1.Size = new Size(200, 55);
            button1.TabIndex = 62;
            button1.Text = "Write to File";
            toolTip1.SetToolTip(button1, "Запись в файл");
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button17
            // 
            button17.Location = new Point(191, 614);
            button17.Name = "button17";
            button17.Size = new Size(519, 55);
            button17.TabIndex = 61;
            button17.Text = "Check the current status of the package";
            toolTip1.SetToolTip(button17, "Проверить текущее состояние пакета");
            button17.UseVisualStyleBackColor = true;
            // 
            // button14
            // 
            button14.Location = new Point(716, 614);
            button14.Name = "button14";
            button14.Size = new Size(198, 55);
            button14.TabIndex = 58;
            button14.Text = "Clear fields";
            toolTip1.SetToolTip(button14, "Очистить поля");
            button14.UseVisualStyleBackColor = true;
            // 
            // MDC_BUTTON_SEND_CMD
            // 
            MDC_BUTTON_SEND_CMD.Location = new Point(8, 614);
            MDC_BUTTON_SEND_CMD.Name = "MDC_BUTTON_SEND_CMD";
            MDC_BUTTON_SEND_CMD.Size = new Size(177, 55);
            MDC_BUTTON_SEND_CMD.TabIndex = 57;
            MDC_BUTTON_SEND_CMD.Text = "Send data";
            toolTip1.SetToolTip(MDC_BUTTON_SEND_CMD, "Отправить данные");
            MDC_BUTTON_SEND_CMD.UseVisualStyleBackColor = true;
            MDC_BUTTON_SEND_CMD.Click += MDC_BUTTON_SEND_CMD_Click;
            // 
            // vScrollBar4
            // 
            vScrollBar4.Location = new Point(1615, 737);
            vScrollBar4.Name = "vScrollBar4";
            vScrollBar4.Size = new Size(39, 864);
            vScrollBar4.TabIndex = 46;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(25, 696);
            label29.Name = "label29";
            label29.Size = new Size(371, 38);
            label29.TabIndex = 45;
            label29.Text = "Logging process information";
            toolTip1.SetToolTip(label29, "Логгирование информации о процессе");
            // 
            // MDC_LOGOUT_MSG
            // 
            MDC_LOGOUT_MSG.Location = new Point(8, 737);
            MDC_LOGOUT_MSG.Name = "MDC_LOGOUT_MSG";
            MDC_LOGOUT_MSG.Size = new Size(1646, 864);
            MDC_LOGOUT_MSG.TabIndex = 44;
            MDC_LOGOUT_MSG.Text = "";
            // 
            // Automatic_data_configuration
            // 
            Automatic_data_configuration.Controls.Add(groupBox15);
            Automatic_data_configuration.Controls.Add(button18);
            Automatic_data_configuration.Controls.Add(button19);
            Automatic_data_configuration.Controls.Add(button16);
            Automatic_data_configuration.Controls.Add(vScrollBar5);
            Automatic_data_configuration.Controls.Add(label34);
            Automatic_data_configuration.Controls.Add(richTextBox4);
            Automatic_data_configuration.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Automatic_data_configuration.Location = new Point(4, 34);
            Automatic_data_configuration.Name = "Automatic_data_configuration";
            Automatic_data_configuration.Padding = new Padding(3);
            Automatic_data_configuration.Size = new Size(1669, 1604);
            Automatic_data_configuration.TabIndex = 3;
            Automatic_data_configuration.Text = "Automatic data configuration";
            Automatic_data_configuration.ToolTipText = "Автоматическая конфигурация данных";
            Automatic_data_configuration.UseVisualStyleBackColor = true;
            // 
            // groupBox15
            // 
            groupBox15.Controls.Add(vScrollBar6);
            groupBox15.Controls.Add(listView2);
            groupBox15.Controls.Add(button20);
            groupBox15.Location = new Point(4, 60);
            groupBox15.Name = "groupBox15";
            groupBox15.Size = new Size(1658, 548);
            groupBox15.TabIndex = 64;
            groupBox15.TabStop = false;
            groupBox15.Text = "List configurations";
            // 
            // vScrollBar6
            // 
            vScrollBar6.Location = new Point(1613, 98);
            vScrollBar6.Name = "vScrollBar6";
            vScrollBar6.Size = new Size(39, 444);
            vScrollBar6.TabIndex = 53;
            // 
            // listView2
            // 
            listView2.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listView2.Location = new Point(6, 98);
            listView2.Name = "listView2";
            listView2.Size = new Size(1646, 444);
            listView2.TabIndex = 52;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Name command";
            columnHeader1.Width = 300;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Type (R/W)";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Description";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 1107;
            // 
            // button20
            // 
            button20.Location = new Point(17, 44);
            button20.Name = "button20";
            button20.Size = new Size(288, 48);
            button20.TabIndex = 51;
            button20.Text = "Get configurations";
            toolTip1.SetToolTip(button20, "Получить конфигурации");
            button20.UseVisualStyleBackColor = true;
            // 
            // button18
            // 
            button18.Location = new Point(187, 614);
            button18.Name = "button18";
            button18.Size = new Size(519, 55);
            button18.TabIndex = 63;
            button18.Text = "Check the current status of the package";
            toolTip1.SetToolTip(button18, "Проверить текущее состояние пакета");
            button18.UseVisualStyleBackColor = true;
            // 
            // button19
            // 
            button19.Location = new Point(21, 614);
            button19.Name = "button19";
            button19.Size = new Size(160, 55);
            button19.TabIndex = 62;
            button19.Text = "Send data";
            toolTip1.SetToolTip(button19, "Отправить данные");
            button19.UseVisualStyleBackColor = true;
            // 
            // button16
            // 
            button16.Location = new Point(4, 6);
            button16.Name = "button16";
            button16.Size = new Size(288, 48);
            button16.TabIndex = 50;
            button16.Text = "Default configuration";
            toolTip1.SetToolTip(button16, "Конфигурация по умолчанию");
            button16.UseVisualStyleBackColor = true;
            // 
            // vScrollBar5
            // 
            vScrollBar5.Location = new Point(1625, 740);
            vScrollBar5.Name = "vScrollBar5";
            vScrollBar5.Size = new Size(37, 864);
            vScrollBar5.TabIndex = 49;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(21, 697);
            label34.Name = "label34";
            label34.Size = new Size(371, 38);
            label34.TabIndex = 48;
            label34.Text = "Logging process information";
            toolTip1.SetToolTip(label34, "Логгирование информации о процессе");
            // 
            // richTextBox4
            // 
            richTextBox4.Location = new Point(4, 738);
            richTextBox4.Name = "richTextBox4";
            richTextBox4.Size = new Size(1658, 864);
            richTextBox4.TabIndex = 47;
            richTextBox4.Text = "";
            // 
            // toolTip1
            // 
            toolTip1.ToolTipTitle = "Конфигурация пакета данных";
            // 
            // printDialog1
            // 
            printDialog1.UseEXDialog = true;
            // 
            // MDC_BTN_READ
            // 
            MDC_BTN_READ.Location = new Point(17, 61);
            MDC_BTN_READ.Name = "MDC_BTN_READ";
            MDC_BTN_READ.Size = new Size(165, 43);
            MDC_BTN_READ.TabIndex = 64;
            MDC_BTN_READ.Text = "READ";
            toolTip1.SetToolTip(MDC_BTN_READ, "Чтение");
            MDC_BTN_READ.UseVisualStyleBackColor = true;
            MDC_BTN_READ.Click += MDC_BTN_READ_CLICK;
            // 
            // MDC_BTN_WRITE
            // 
            MDC_BTN_WRITE.Location = new Point(17, 110);
            MDC_BTN_WRITE.Name = "MDC_BTN_WRITE";
            MDC_BTN_WRITE.Size = new Size(165, 43);
            MDC_BTN_WRITE.TabIndex = 65;
            MDC_BTN_WRITE.Text = "WRITE";
            toolTip1.SetToolTip(MDC_BTN_WRITE, "Запись");
            MDC_BTN_WRITE.UseVisualStyleBackColor = true;
            // 
            // MDC_BTN_RES
            // 
            MDC_BTN_RES.Location = new Point(17, 159);
            MDC_BTN_RES.Name = "MDC_BTN_RES";
            MDC_BTN_RES.Size = new Size(165, 43);
            MDC_BTN_RES.TabIndex = 66;
            MDC_BTN_RES.Text = "RESET";
            toolTip1.SetToolTip(MDC_BTN_RES, "Сброс");
            MDC_BTN_RES.UseVisualStyleBackColor = true;
            // 
            // MDC_GB_TYPEOP
            // 
            MDC_GB_TYPEOP.Controls.Add(MDC_BTN_READ);
            MDC_GB_TYPEOP.Controls.Add(MDC_BTN_RES);
            MDC_GB_TYPEOP.Controls.Add(MDC_BTN_WRITE);
            MDC_GB_TYPEOP.Location = new Point(8, 24);
            MDC_GB_TYPEOP.Name = "MDC_GB_TYPEOP";
            MDC_GB_TYPEOP.Size = new Size(511, 317);
            MDC_GB_TYPEOP.TabIndex = 67;
            MDC_GB_TYPEOP.TabStop = false;
            MDC_GB_TYPEOP.Text = "Change operation";
            toolTip1.SetToolTip(MDC_GB_TYPEOP, "Выберите тип операции");
            // 
            // MainView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1678, 1644);
            Controls.Add(tabControl1);
            Name = "MainView";
            Text = "RMAP terminal";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            Package_Configuration.ResumeLayout(false);
            Package_Configuration.PerformLayout();
            groupBox13.ResumeLayout(false);
            groupBox13.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            PC_GROUPBOX_INSTRUCTION.ResumeLayout(false);
            PC_GROUPBOX_INSTRUCTION.PerformLayout();
            PC_GROUPBOX_NUMB_REPLY_ADDR.ResumeLayout(false);
            PC_GROUPBOX_NUMB_REPLY_ADDR.PerformLayout();
            PC_GROUPBOX_CODE_CMD.ResumeLayout(false);
            PC_GROUPBOX_CODE_CMD.PerformLayout();
            PC_GROUPBOX_PACK_TYPE.ResumeLayout(false);
            PC_GROUPBOX_PACK_TYPE.PerformLayout();
            PC_GROUPBOX_KEY_FIELDS.ResumeLayout(false);
            PC_GROUPBOX_KEY_FIELDS.PerformLayout();
            Setting_Connection.ResumeLayout(false);
            Setting_Connection.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            Manual_data_configuration.ResumeLayout(false);
            Manual_data_configuration.PerformLayout();
            Automatic_data_configuration.ResumeLayout(false);
            Automatic_data_configuration.PerformLayout();
            groupBox15.ResumeLayout(false);
            MDC_GB_TYPEOP.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Package_Configuration;
        private TabPage Setting_Connection;
        private TabPage Manual_data_configuration;
        private TabPage Automatic_data_configuration;
        private ToolTip toolTip1;
        private Label PC_hex_label;
        private TextBox PC_hex_cmd_input;
        private Label PC_Label_SPWR_ADDR;
        private TextBox PC_Input_SPWR_ADDR;
        private Label PC_LABEL_TATG_LOGICK_ADDR;
        private TextBox PC_INPUT_INIT_LOG_ADDR;
        private TextBox PC_INPUT_PROTOCOL_ID;
        private TextBox PC_INPUT_TARG_LOG_ADDR;
        private Label PC_LABEL_PROTOCOL_ID;
        private Label PC_LABEL_INITIAT_PROTOCOL_ADDR;
        private RadioButton PC_RADIO_ANSWER;
        private RadioButton PC_RADIO_CMD;
        private TextBox PC_INPUT_INSTRUCT;
        private GroupBox PC_GROUPBOX_KEY_FIELDS;
        private GroupBox PC_GROUPBOX_INSTRUCTION;
        private GroupBox PC_GROUPBOX_PACK_TYPE;
        private GroupBox PC_GROUPBOX_CODE_CMD;
        private GroupBox PC_GROUPBOX_NUMB_REPLY_ADDR;
        private CheckBox PC_CHECKBOX_RW;
        private RadioButton PC_RADIO_NUM12;
        private RadioButton PC_RADIO_NUM8;
        private RadioButton PC_RADIO_NUM4;
        private RadioButton PC_RADIO_NUM0;
        private CheckBox PC_CHECKBOX_INC_ADDR;
        private CheckBox PC_CHECKBOX_REPLY;
        private CheckBox PC_CHECKBOX_VERIFU;
        private TextBox PC_INPUT_EXT_ADDR;
        private Label PC_LABEL_TRANSAC_ID;
        private Label PC_LABEL_ADR4BYTES;
        private Label PC_LABEL_EXT_ADDR;
        private TextBox PC_INPUT_STATUS;
        private Label PC_LABEL_STATUS;
        private TextBox PC_INPUT_KEY;
        private Label PC_LABEL_KEY;
        private TextBox PC_INPUT_TRANSAC_ID2BT;
        private TextBox PC_INPUT_ADDR4BT;
        private TextBox PC_INPUT_REPLY_ADDR;
        private Label PC_LABEL_REPLY_ADDR;
        private Label PC_LABEL_DATA_CRC;
        private Label PC_LABEL_HEAD_CRC;
        private TextBox PC_INPUT_DATALEN3BT;
        private Label PC_LABEL_DATA_LEN3BYTES;
        private TextBox PC_INPUT_DATA_CRC;
        private TextBox PC_INPUT_HEAD_CRC;
        private GroupBox groupBox6;
        private RadioButton PC_RADIO_EEP;
        private RadioButton PC_RADIO_EOP;
        private Button PC_BTN_CALC_DATA_CRC;
        private Button PC_BTN_CALC_HEAD_CRC;
        private TextBox PC_INPUT_DATA_4BYTES;
        private Label PC_LABEL_DATA_4BYTES;
        private PrintDialog printDialog1;
        private RichTextBox PC_LOGOUT_TEXTBOX;
        private Label PC_LABEL_LOG_INF;
        private VScrollBar vScrollBar1;
        private Label label18;
        private ListView SC_LISTVIEW_COM_DEV;
        private Button SC_BTN_FIND_DEV;
        private GroupBox groupBox7;
        private VScrollBar vScrollBar2;
        private VScrollBar vScrollBar3;
        private Label label20;
        private RichTextBox SC_LOGOUT_WINDOW;
        private Button SC_BTN_CLOSE_PORT;
        private Button SC_BTN_OPEN_PORT;
        private GroupBox groupBox13;
        private Button PC_BTN_CREATE_FILE;
        private CheckBox PC_CHECKBOX_TXT_FORM;
        private CheckBox PC_CHECKBOX_BIN_FORM;
        private Label label28;
        private Button button10;
        private TextBox textBox26;
        private Label label30;
        private Button button9;
        private TextBox textBox25;
        private VScrollBar vScrollBar4;
        private Label label29;
        private RichTextBox MDC_LOGOUT_MSG;
        private Label label31;
        private Button button11;
        private Button button12;
        private Label label32;
        private GroupBox groupBox14;
        private RadioButton radioButton21;
        private RadioButton radioButton20;
        private Button button14;
        private Button MDC_BUTTON_SEND_CMD;
        private Button button15;
        private Label label33;
        private VScrollBar vScrollBar5;
        private Label label34;
        private RichTextBox richTextBox4;
        private Button button17;
        private Button button16;
        private GroupBox groupBox15;
        private Button button20;
        private Button button18;
        private Button button19;
        private VScrollBar vScrollBar6;
        private ListView listView2;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private Button button1;
        private ListView MDC_LIST_CMD;
        private Label label2;
        private Label label1;
        private Button MDC_BTN_RES;
        private Button MDC_BTN_WRITE;
        private Button MDC_BTN_READ;
        private GroupBox MDC_GB_TYPEOP;
    }
}
