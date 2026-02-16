using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using RMAP.Packages_Configurations.Model;
using RMAP.Packages_Configurations.Validation;


namespace RMAP.Packages_Configurations.Presenter
{
    public class Presenter : IPresenter, IModelService
    {
        private readonly IView _view;
        private readonly IValidator validator;
        public Validator Validator = new Validator();
        public ModelService modelUnit = new ModelService();
        public Package_Configuration packetData = new Package_Configuration();
        public Presenter()
        {

        }
        public Presenter(IView view/*, IService service*/)
        {
            _view = view;
            //_service = service;
            SubscribeToEvents();
        }
        /// <summary>
        /// Method subscribe to events from View
        /// </summary>
        private void SubscribeToEvents()
        {
            _view.CreateFileClicked += OnCreateFileClicked;
            _view.ResetFormsClicked += ResetFormasEvent;
            _view.CalculateCrcClicked += CalculatedCrc;
            _view.CalculeHeadCrcBtn += CalcHeaderCrcHandler;
            _view.CalculeDataCrcBtn += CalcDataCrcHandler;
            
        }
        /// <summary>
        /// Handler event calculating to Header CRC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CalcHeaderCrcHandler(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_view.HeaderCrc))
            {
                var validValue = Validator.ValidateCrcField(_view.HeaderCrc);
                if (validValue.State == ValidateViewState.Valid)
                {
                    string result = modelUnit.CalculateCrc(_view.HeaderCrc);
                    _view.SetStatusMessage("Header CRC after calculatuion:" + result);
                    _view.HeaderCrcSet(result);
                    MessageBox.Show("Header CRC result calcultation: " + result, "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _view.SetStatusMessage(validValue.Message);
                    MessageBox.Show("Validation error: " + validValue.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            else
            {
                MessageBox.Show("Please, enter correct value to Header CRC field;", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handler event calculating to Data CRC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CalcDataCrcHandler(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_view.DataCrc))
            {
                var validValue = Validator.ValidateCrcField(_view.DataCrc);
                if (validValue.State == ValidateViewState.Valid)
                {
                    string result = modelUnit.CalculateCrc(_view.DataCrc);
                    _view.SetStatusMessage("Data CRC after calculatuion:" + result);
                    _view.DataCrcSet(result);
                    MessageBox.Show("Data CRC result calcultation: " + result, "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _view.SetStatusMessage(validValue.Message);
                    MessageBox.Show("Validation error: " + validValue.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            else
            {
                MessageBox.Show("Please, enter correct value to Data CRC field;", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /*Handler for Calcule CRC   - DELETE!*/ 
        private void CalculatedCrc(object sender, EventArgs e)
        {
            Console.WriteLine("TODO: Realize calcule");
        }
        /// <summary>
        /// Clear forms after filling fields and write to file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ResetFormasEvent(object sender, EventArgs e)
        {
            _view.ClearAllFields();
        }
        /// <summary>
        /// Handler event clicked to button create file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnCreateFileClicked(object sender, EventArgs e)
        {
            try
            {
                if (!_view.TxtFormat && !_view.BinFormat)
                {
                    _view.SetStatusMessage("[WARNING] Change file format (TXT or BIN).");
                    return;
                }
                CollectData();
                string instruction = BuildInstruction();
                _view.IntsrutctionFieldSet(instruction);
                List<string> data = ValidateFields(packetData);
                if (data.Count == 0)
                {
                    //SendToModelPacket(packetData);
                    TestLogOutPacket();
                }
                else
                {

                    string errorSummary = $"Finded error of the validation: {data.Count}\n\n" +
                                         string.Join("\n", data.Take(5));
                    if (data.Count > 5)
                    {
                        errorSummary += $"\n... and {data.Count - 5} errors. Check log window for information.";
                    }
                    MessageBox.Show(errorSummary, "Error validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _view.SetStatusMessage($"[CRITICAL ERROR]: Data is not validation. Finded errors: {data.Count}");
                }
                data.Clear();
            }
            catch (Exception ex)
            {
                _view.SetStatusMessage($"[EXCEPTION] Error: {ex.Message}");
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Send packet data to Model-level
        /// </summary>
        /// <param name="pack"></param>
        private void SendToModelPacket(string text)
        {
            var result = modelUnit.WritePacketToFile(text);
            if (result == ValidationPacketConfig.Sucess())
            {
                MessageBox.Show("Packet is write to file!\nSucesfull.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _view.SetStatusMessage("[SUCCESS]: Data is write to packet.");
            }
            else
            {
                MessageBox.Show("An error occurred while writing the packet to the file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _view.SetStatusMessage("[FAIL]: An error occurred while writing the packet to the file..");
            }
        }
        /// <summary>
        /// Calculation and building Instruction field and value
        /// </summary>
        /// <returns></returns>
        public string BuildInstruction(/*int packData, int rwMode, int VerifWrite, int ReplyMode, int incrAddr, int numRepAddr*/)
        {

            int value = packetData.NumberOfReplyAddresses << 0
                       | BoolToIntDec(packetData.IncrementAddress) << 2
                       | BoolToIntDec(packetData.Reply) << 3
                       | BoolToIntDec(packetData.VerifyBeforeWrite) << 4
                       | BoolToIntDec(packetData.ReadWriteBit) << 5
                       | BoolToIntDec(packetData.PacketType) << 6
                       ;
            _view.IntsrutctionFieldSet(value.ToString("X2"));
            return value.ToString("X2");
        }
        /// <summary>
        /// Formatting HEX value into string raw string value
        /// Del space and "-" symbol
        /// check length bytes - must to be 2
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private string FormatHexByBytes(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            // Remove all spaces and normalize
            string clean = input.Replace(" ", "").Replace("-", "").ToUpper();
            if (string.IsNullOrEmpty(clean))
                return "";

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < clean.Length; i += 2)
            {
                if (i > 0)
                    sb.Append(" ");

                int charsToAdd = Math.Min(2, clean.Length - i);
                sb.Append(clean.Substring(i, charsToAdd));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Test logout data to log window
        /// </summary>
        public void TestLogOutPacket()
        {
            string instructionField = BuildInstruction();
            StringBuilder sb = new StringBuilder();
            PropertyInfo[] properties = packetData.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo property in properties)
            {
                if (property.PropertyType == typeof(bool) || property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
                    continue;

                if (property.PropertyType != typeof(string))
                    continue;

                object value = property.GetValue(packetData);
                if (property.Name == "Instruction")
                {
                    sb.Append(FormatHexByBytes(instructionField) + " ");
                }
                else
                {
                    string formattedValue = FormatHexByBytes(value?.ToString() ?? "");
                    if (!string.IsNullOrEmpty(formattedValue))
                        sb.Append(formattedValue + " ");
                }
            }
            _view.SetHexFieldTest(sb.ToString());
            SendToModelPacket(sb.ToString());
        }
        /// <summary>
        /// Assembling a data package from fields
        /// </summary>
        public void CollectData()
        {
            packetData.SpacewareAddress = _view.SpwrAddress;
            packetData.TargetLogicalAddress = _view.TargetLogicAddress;
            packetData.ProtocolId = _view.ProtocolId;
            packetData.PacketType = _view.PacketType;
            packetData.ReadWriteBit = _view.ReadWrite;
            packetData.VerifyBeforeWrite = _view.VerifyDataBeforeWrite;
            packetData.Reply = _view.ReplyCheckbox;
            packetData.IncrementAddress = _view.IncrementAddress;
            packetData.Key = _view.KeyField;
            packetData.NumberOfReplyAddresses = _view.NumberReplyAddress;
            packetData.Instruction = BuildInstruction();
            packetData.ReplyAddress = _view.ReplyAddress;
            packetData.InitiatorLogicalAddress = _view.InitiatorLogicAddress;
            packetData.TransactionId = _view.TransactionId;
            packetData.ExtendedAddress = _view.ExtendedAddress;
            packetData.Address4Bytes = _view.AddressFourBytes;
            packetData.DataLength = _view.DataLength;
            packetData.HeaderCrc = _view.HeaderCrc;
            packetData.Data = _view.DataGeneral;
            packetData.DataCrc = _view.DataCrc;
            packetData.FieldAddressSpWrReply = _view.FieldAddressSpWrReply;
            packetData.EndOfPacket = _view.EndOfPacket;
        }
        /// <summary>
        /// Checkout and validation
        /// the data entered into the fields
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public List<string> ValidateFields(Package_Configuration packet)
        {
            var errors = new List<string>();

            var protocolId = Validator.ValidateViewProtocolId(packet.ProtocolId);
            var correctSpwrTarLog = Validator.ValidateViewSpWrAddrLogAddr(packet.SpacewareAddress, packet.TargetLogicalAddress);
            var initiatorAddr = Validator.ValidateInitiatorLogicAddress(packet.InitiatorLogicalAddress);
            var transacId = Validator.ValidateTransactionId(packet.TransactionId);
            var extAddr = Validator.ValidateExtendedAddress(packet.ExtendedAddress);
            var address4Bt = Validator.ValidateAddressFourBytes(packet.Address4Bytes);
            var dataLen = Validator.ValidateViewDataLength(packet.DataLength);
            var headCrc = Validator.ValidateCrcField(packet.HeaderCrc);
            var dataCrc = Validator.ValidateCrcField(packet.DataCrc);
            var keyVal = Validator.ValidateKeyValue(packet.Key);

            if (!protocolId.IsValid)
            {
                errors.Add($"Protocol Identifier: {protocolId.Message}");
                _view.SetStatusMessage($"[ERROR] Protocol Identifier: {protocolId.Message}");
            }
            if (!correctSpwrTarLog.IsValid)
            {
                errors.Add($"Address SpaceWare/Target Logical: {correctSpwrTarLog.Message}");
                _view.SetStatusMessage($"[ERROR] Адреса SpaceWare/Target Logical: {correctSpwrTarLog.Message}");
            }
            if (!initiatorAddr.IsValid)
            {
                errors.Add($"Initiator Logic Address: {initiatorAddr.Message}");
                _view.SetStatusMessage($"[ERROR] Initiator Logic Address: {initiatorAddr.Message}");
            }
            if (!transacId.IsValid)
            {
                errors.Add($"Transaction Identifier: {transacId.Message}");
                _view.SetStatusMessage($"[ERROR] Transaction Identifier: {transacId.Message}");
            }
            if (!extAddr.IsValid)
            {
                errors.Add($"Extended Address: {extAddr.Message}");
                _view.SetStatusMessage($"[ERROR] Extended Address: {extAddr.Message}");
            }
            if (!address4Bt.IsValid)
            {
                errors.Add($"Address (4 bytes): {address4Bt.Message}");
                _view.SetStatusMessage($"[ERROR] Address (4 bytes): {address4Bt.Message}");
            }
            if (!dataLen.IsValid)
            {
                errors.Add($"Data Length: {dataLen.Message}");
                _view.SetStatusMessage($"[ERROR] Data Length: {dataLen.Message}");
            }
            if (!keyVal.IsValid)
            {
                errors.Add($"Key: {keyVal.Message}");
                _view.SetStatusMessage($"[ERROR] Key: {keyVal.Message}");
            }
            if (!headCrc.IsValid)
            {
                errors.Add($"Header CRC: {headCrc.Message}");
                _view.SetStatusMessage($"[ERROR] Header CRC: {headCrc.Message}");
            }
            if (!dataCrc.IsValid)
            {
                errors.Add($"Data CRC: {dataCrc.Message}");
                _view.SetStatusMessage($"[ERROR] Data CRC: {dataCrc.Message}");
            }
            if (errors.Count > 0)
            {
                _view.SetStatusMessage($"[RESULT] Finded error validation: {errors.Count}");
            }
            else
            {
                _view.SetStatusMessage("[SUCCESS] All fields sucess validation.");
            }

            return errors;
        }

        /// <summary>
        /// Boolean to Int (return string)
        /// format convertation
        /// </summary>
        /// <param name="obj">input bollean</param>
        /// <returns>Int value to String</returns>
        private string BoolToInt(bool obj)
        {
            int value = obj ? 1 : 0;
            return value.ToString("X2");
        }
        /// <summary>
        /// From Boolean to Integer convertation 
        /// </summary>
        /// <param name="obj">input boolean value </param>
        /// <returns>returned intger value</returns>
        private int BoolToIntDec(bool obj)
        {
            return obj ? 1 : 0;
        }

    }
}
