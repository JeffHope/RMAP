using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP
{
    public interface IView
    {
        /// <summary>
        /// Click event on the file creation button
        /// </summary>
        event EventHandler CreateFileClicked;
        /// <summary>
        /// Event of pressing the button for calculating the CRC
        /// </summary>
        event EventHandler CalculateCrcClicked;
        /// <summary>
        /// Reset event and clear forms
        /// </summary>
        event EventHandler ResetFormsClicked;   
        /// <summary>
        /// Event clicked button for calcilating the CRC HEader
        /// </summary>
        event EventHandler CalculeHeadCrcBtn;
        /// <summary>
        /// Event clicked button for calcilating the CRC Data
        /// </summary>
        event EventHandler CalculeDataCrcBtn;   
        /// <summary>
        /// Set value to Data CRC TextBox Form
        /// </summary>
        /// <param name="value"></param>
        void DataCrcSet(string value);
        /// <summary>
        /// Set value to Header CRC TextBox Form
        /// </summary>
        /// <param name="value"></param>
        void HeaderCrcSet(string value);
        /// <summary>
        /// Set value to Instruction TextBox Form
        /// </summary>
        /// <param name="value"></param>
        void IntsrutctionFieldSet(string value);
        /// <summary>
        /// Clear All fields form
        /// </summary>
        void ClearAllFields();
        /*Update TextBox for command hex*/
        void UpdateCommandHex(string command);
        /// <summary>
        /// Output message to logout window (appends new line)
        /// </summary>
        /// <param name="message">Value string message</param>
        void SetStatusMessage(string message);
        /// <summary>
        /// Clear status message window
        /// </summary>
        void ClearStatusMessage();
        /// <summary>
        /// Set value all packet to HEX TextBox form
        /// </summary>
        /// <param name="txt">value packet</param>
        void SetHexFieldTest(string txt);

        /// <summary>
        /// Fields from forms for filled
        /// </summary>
        string SpwrAddress { get; }
        string TargetLogicAddress { get; }
        string ProtocolId { get; }
        string InstructionField { get; }
        string InitiatorLogicAddress { get; }
        string TransactionId { get; }
        bool PacketType { get; }
        bool ReadWrite { get; }
        bool VerifyDataBeforeWrite { get; }
        bool ReplyCheckbox { get; }
        bool IncrementAddress { get; }
        int NumberReplyAddress { get; }
        string KeyField { get; }
        string ExtendedAddress { get; }
        string AddressFourBytes { get; }
        string DataLength { get; }
        string HeaderCrc { get; }
        string DataGeneral { get; }
        string DataCrc { get; }
        bool EndOfPacket { get; }
        bool TxtFormat { get; }
        bool BinFormat { get; }
        string FieldAddressSpWrReply { get; }
        string ReplyAddress { get; }
        string StatusField { get; }







    }

}
