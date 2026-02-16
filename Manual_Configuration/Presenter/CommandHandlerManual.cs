using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Manual_Configuration.Presenter
{
    public class CommandHandlerManual : ICommandHandlerManual
    {
        public string _Address {  get; set; }
        public string _DataLength { get; set; }
        public string _DataGeneral { get; set; }
        public string _CommandCode { get; set; }

        public CommandHandlerManual() { }
        public CommandHandlerManual(string commandCode, string dataLen, string data)
        {
            _CommandCode = commandCode;
            _DataLength = dataLen;
            _DataGeneral = data;
        }
        public void SetParameters(string cmd, string len, string data)
        {
            _CommandCode = cmd;
            _DataLength = len;
            _DataGeneral = data;
        }
        public void SetAddress(string address)
        {
            _Address = address;
        }
        public void SetCommandCode (string commandCode)
        {
            _CommandCode = commandCode;
        }

        public string AddressReturn()
        {
            return _Address;
        }
        public string CommandCodeReturn()
        {
            return _CommandCode;
        }
    }
}
