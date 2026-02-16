using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Settings_Connection.View
{
    public interface IConnectionView
    {
        /// <summary>
        /// Event clicked button for find COM-port devices
        /// </summary>
        event EventHandler FindedDeviceClicked; 
        /// <summary>
        /// Event clicked button for Open changed COM-port
        /// </summary>
        event EventHandler OpenPortEventHandler; 
        /// <summary>
        /// Event clicked button for Close changed COM-port
        /// </summary>
        event EventHandler ClosePortEventHandler; 
        /// <summary>
        /// Set list names com ports to List View
        /// </summary>
        void SetPortsDevices(string[] portList);
        /// <summary>
        /// Set message information to logout window
        /// </summary>
        /// <param name="message">Message value</param>
        void SetConnectionLogoutMessage(string message);
    }
}
