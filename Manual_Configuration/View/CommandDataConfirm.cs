using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Manual_Configuration.View
{
    public class CommandDataConfirm : EventArgs
    {
        public string _CommandCode {  get; set; }
        public string _DataLength { get; set; }
        public string _DataGeneral { get; set; }

        public CommandDataConfirm (string cmdCode,string datalen, string dataGeneral)
        {
            _CommandCode = cmdCode;
            _DataLength = datalen; 
            _DataGeneral = dataGeneral;
        }

        
    }
}
