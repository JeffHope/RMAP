using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMAP.Settings_Connection.Model;
using RMAP.Settings_Connection.View;

namespace RMAP.Settings_Connection.Presenter
{
    /// <summary>
    /// Temp module for control and storage state port data
    /// </summary>
    public class PortDescription
    {
        public event Action<PortDeviceInfo> PortInfoUpdated;
        private readonly IConnectionView _view;
        public PortDescription() { } 
        public PortDescription (IConnectionView view)
        {
            _view = view;
        }
        public string PortName { get; set; }
        public string PortBaudrate { get; set; }
    }
    public class ConnectionPresenter 
    {
        private readonly IConnectionView _view;
        private readonly ConnectionModel _connectionModel;
        public PortDescription _portDescription;
        public PortDeviceInfo _portDevInfo;
        public ConnectionPresenter() 
        {

        }
        public ConnectionPresenter(IConnectionView view)
        {
            _view = view;
            _connectionModel = new ConnectionModel();
            _portDescription = new PortDescription();
            _portDevInfo = new PortDeviceInfo();
            SubscribeToEvents();

        }
        /// <summary>
        /// Subscribe for events
        /// </summary>
        private void SubscribeToEvents()
        {
            _view.FindedDeviceClicked += FindPortsDevices;
            _view.OpenPortEventHandler += PortOpenHandlerClick;
            _view.ClosePortEventHandler += PortCloseHandlerClick;
        }
        /// <summary>
        /// Handler event for clicked button Open Port
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PortOpenHandlerClick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_portDescription.PortName) && !string.IsNullOrEmpty(_portDescription.PortBaudrate))
            {
                string connectOpen = _connectionModel.PortOpenHandlerModel(_portDescription.PortName, _portDescription.PortBaudrate);
                _view.SetConnectionLogoutMessage($"[INFO]: Port open result: {connectOpen}");

            }
            else
            {
                MessageBox.Show("COM-port is not changed, or baudrate value is not enter.\nPlease, check this fields.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _view.SetConnectionLogoutMessage($"[ERROR]: COM-port is not changed, or baudrate value is not enter.\nPlease, check this fields.");
            }
        }
        /// <summary>
        /// Handler event close port click button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PortCloseHandlerClick (object sender, EventArgs e)
        {
            string state = _connectionModel.PortCloseHandlerModel();
            _view.SetConnectionLogoutMessage(state);
        }
        /// <summary>
        /// Get all names for COM/USB devices
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FindPortsDevices(object sender, EventArgs e)
        {
            string[] ports = _connectionModel.GetSerialPorts();
            
            _view.SetPortsDevices(ports);
        }
        /// <summary>
        /// Save state current port data information
        /// </summary>
        /// <param name="portDescription">structure descriptuion for current changed port</param>
        public void SetPortDescription(PortDescription portDescription)
        {
            if (portDescription != null)
            {
                if (!string.IsNullOrEmpty(portDescription.PortName))
                {
                    _portDescription.PortName = portDescription.PortName;
                }
                if (!string.IsNullOrEmpty(portDescription.PortBaudrate))
                {
                    _portDescription.PortBaudrate = portDescription.PortBaudrate;
                }
                OutputComPortDevice(portDescription.PortName);
            }
            else
            {
                MessageBox.Show("Change a COM port value;", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
 
        }
        /// <summary>
        /// Output COM port device info to logout window
        /// </summary>
        /// <param name="portName"></param>
        private void OutputComPortDevice(string portName)
        {
            _portDevInfo = _connectionModel.GetCompleteComPortDevice(portName);
            if (_portDevInfo != null)
            {
                var properties = typeof(PortDeviceInfo).GetProperties();
                foreach (var property in properties)
                {
                    var value = property.GetValue(_portDevInfo);
                    if (property.Name == "CompatibleIDs" && value is List<string> compatible)
                    {
                        if (compatible.Count > 0)
                        {
                            _view.SetConnectionLogoutMessage($"CompatibleIDs:");
                            foreach (var id in compatible)
                            {
                                _view.SetConnectionLogoutMessage($" - {id}");
                            }
                        }
                    }
                    if (value != null && !string.IsNullOrEmpty(value.ToString()))
                    {
                        _view.SetConnectionLogoutMessage($"{property.Name} =  {value}");
                    }
                }
            }
        }
        /// <summary>
        /// Returned error message from model level /TEST/
        /// </summary>
        /// <param name="message"></param>
        public void ReturnErrorMessageDomain(string message)
        {
            _view.SetConnectionLogoutMessage(message);
        }
    }
}
