using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace RMAP
{
    /// <summary>
    /// Sngleton module for control state current COM-port
    /// </summary>
    public class SerialPortManager
    {
        private static readonly Lazy<SerialPortManager> _instance =
            new Lazy<SerialPortManager>(() => new SerialPortManager());

        public static SerialPortManager Instance = _instance.Value;

        private SerialPortManager()
        {
            IsPortOpen = false;
            CurrentPortName = string.Empty;
            CurrentBaudrate = 115200;
            PortInstance = null;    
        }
        /* State port open/closed */
        public bool IsPortOpen { get; set; }
        /* Current changed COM-port */
        public string CurrentPortName { get; set; }
        /* Current Baudrate (Deafault = 115200) */
        public int CurrentBaudrate { get; set; }
        /* Current changed object SerialPort */
        public System.IO.Ports.SerialPort PortInstance { get; set; }
        /* Event action changed COM-port */
        public event Action<bool, string> IsPortStateChanged;
        private void OnPortStateChanged(bool isOpen, string portName)
        {
            IsPortStateChanged?.Invoke(isOpen, portName);
        }
        /// <summary>
        /// Upadte state after open COM-port
        /// </summary>
        /// <param name="portName">Name port value</param>
        /// <param name="baudrate">Baudrate value</param>
        /// <param name="port">Serial port object</param>
        public void UpdatePortOpened(string portName,int baudrate, System.IO.Ports.SerialPort port)
        {
            IsPortOpen = true;
            CurrentPortName = portName;
            CurrentBaudrate = baudrate;
            PortInstance = port;
            OnPortStateChanged(true, portName);
        }
        /// <summary>
        /// Upadte State after close CUM-port
        /// </summary>
        public void UpdatePortClosed()
        {
            IsPortOpen = false;
            string closedPortName = CurrentPortName;
            CurrentBaudrate = 0;
            PortInstance = null;
            OnPortStateChanged(false, closedPortName);  
        }

    }
}
