using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMAP.Settings_Connection.Model;

namespace RMAP.Manual_Configuration.Model
{
    public interface IManualConfigModel
    {
        /// <summary>
        /// return state Serial Port state from Settings connection
        /// </summary>
        /// <returns></returns>
        ValidationStateProtocolManual PortStateRequest();
        /// <summary>
        /// Send byte command to Serial port
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        ValidationStateProtocolManual SendCommandManual(string command);
        /// <summary>
        /// Wait and get Ack response from target device
        /// </summary>
        /// <returns></returns>
        Task<ValidationStateProtocolManual> WaitAckCommand();

    }
}
