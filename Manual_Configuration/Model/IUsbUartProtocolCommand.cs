using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Manual_Configuration.Model
{
    public interface IUsbUartProtocolCommand
    {
        /// <summary>
        /// Handle enter input command
        /// entering the address or data length depending on the command type
        /// </summary>
        /// <param name="command"></param>
        string CommandHandler(string command);
    }
}
