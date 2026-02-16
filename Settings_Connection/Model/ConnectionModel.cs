using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Management;


namespace RMAP.Settings_Connection.Model
{
    public class PortDeviceInfo
    {
        public string PortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DeviceID { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string DeviceType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public string DriverVersion { get; set; } = string.Empty;
        public string DriverDate { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;
        public string ClassGuid { get; set; } = string.Empty;
        public string HardwareID { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
       // public DateTime? InstallDate { get; set; }
        public string PNPDeviceID { get; set; } = string.Empty;
        public List<string> CompatibleIDs { get; set; } = new List<string>();
        public string DevicePath { get; set; } = string.Empty;
        public bool IsVirtual { get; set; }
        public string FriendlyName { get; set; } = string.Empty;
        public string LocationInfo { get; set; } = string.Empty;
        public string BusType { get; set; } = string.Empty;
        public string DriverProvider { get; set; } = string.Empty;

        // Статистика порта (если доступно)
        public int? BaudRatesSupported { get; set; }
        public bool? SupportsHardwareFlowControl { get; set; }
        public bool? SupportsSoftwareFlowControl { get; set; }

        // Метод для форматированного вывода
        public override string ToString()
        {
            return $"{PortName}: {Description} ({Manufacturer}) - {Status}";
        }

        /// <summary>
        /// Конструктор по умолчанию - инициализирует все свойства
        /// </summary>
        public PortDeviceInfo()
        {
            PortName = string.Empty;
            Description = string.Empty;
            DeviceID = string.Empty;
            Manufacturer = string.Empty;
            DeviceType = string.Empty;
            Status = string.Empty;
            IsAvailable = false;
            DriverVersion = string.Empty;
            DriverDate = string.Empty;
            ErrorCode = string.Empty;
            ClassGuid = string.Empty;
            HardwareID = string.Empty;
            Service = string.Empty;
            //InstallDate = null;
            PNPDeviceID = string.Empty;
            CompatibleIDs = new List<string>();
            DevicePath = string.Empty;
            IsVirtual = false;
            FriendlyName = string.Empty;
            LocationInfo = string.Empty;
            BusType = string.Empty;
            DriverProvider = string.Empty;
            BaudRatesSupported = null;
            SupportsHardwareFlowControl = null;
            SupportsSoftwareFlowControl = null;
        }
        /// <summary>
        /// Конструктор с именем порта
        /// </summary>
        public PortDeviceInfo(string portName) : this()
        {
            PortName = portName;
        }

        /// <summary>
        /// Конструктор копирования
        /// </summary>
        public PortDeviceInfo(PortDeviceInfo other)
        {
            if (other == null) return;

            PortName = other.PortName;
            Description = other.Description;
            DeviceID = other.DeviceID;
            Manufacturer = other.Manufacturer;
            DeviceType = other.DeviceType;
            Status = other.Status;
            IsAvailable = other.IsAvailable;
            DriverVersion = other.DriverVersion;
            DriverDate = other.DriverDate;
            ErrorCode = other.ErrorCode;
            ClassGuid = other.ClassGuid;
            HardwareID = other.HardwareID;
            Service = other.Service;
            //InstallDate = other.InstallDate;
            PNPDeviceID = other.PNPDeviceID;
            CompatibleIDs = new List<string>(other.CompatibleIDs);
            DevicePath = other.DevicePath;
            IsVirtual = other.IsVirtual;
            FriendlyName = other.FriendlyName;
            LocationInfo = other.LocationInfo;
            BusType = other.BusType;
            DriverProvider = other.DriverProvider;
            BaudRatesSupported = other.BaudRatesSupported;
            SupportsHardwareFlowControl = other.SupportsHardwareFlowControl;
            SupportsSoftwareFlowControl = other.SupportsSoftwareFlowControl;
        }

        /// <summary>
        /// Создает копию объекта
        /// </summary>
        public PortDeviceInfo Clone()
        {
            return new PortDeviceInfo(this);
        }

        /// <summary>
        /// Обновляет объект из другого объекта
        /// </summary>
        public void UpdateFrom(PortDeviceInfo other)
        {
            if (other == null) return;

            PortName = other.PortName;
            Description = other.Description;
            DeviceID = other.DeviceID;
            Manufacturer = other.Manufacturer;
            DeviceType = other.DeviceType;
            Status = other.Status;
            IsAvailable = other.IsAvailable;
            DriverVersion = other.DriverVersion;
            DriverDate = other.DriverDate;
            ErrorCode = other.ErrorCode;
            ClassGuid = other.ClassGuid;
            HardwareID = other.HardwareID;
            Service = other.Service;
            //InstallDate = other.InstallDate;
            PNPDeviceID = other.PNPDeviceID;
            CompatibleIDs = new List<string>(other.CompatibleIDs);
            DevicePath = other.DevicePath;
            IsVirtual = other.IsVirtual;
            FriendlyName = other.FriendlyName;
            LocationInfo = other.LocationInfo;
            BusType = other.BusType;
            DriverProvider = other.DriverProvider;
            BaudRatesSupported = other.BaudRatesSupported;
            SupportsHardwareFlowControl = other.SupportsHardwareFlowControl;
            SupportsSoftwareFlowControl = other.SupportsSoftwareFlowControl;
        }
        /// <summary>
        /// Получает информацию в виде форматированной строки
        /// </summary>
        public string GetFormattedInfo()
        {
            return $"=== Port Information: {PortName} ===\n" +
                   $"Description: {Description}\n" +
                   $"Device Type: {DeviceType}\n" +
                   $"Manufacturer: {Manufacturer}\n" +
                   $"Status: {Status}\n" +
                   $"Available: {(IsAvailable ? "Yes" : "No")}\n" +
                   $"Virtual: {(IsVirtual ? "Yes" : "No")}\n" +
                   $"Driver: {DriverProvider} v{DriverVersion}\n" +
                   $"Hardware ID: {HardwareID}\n" +
                   $"Device ID: {DeviceID}\n" +
                   $"Location: {LocationInfo}\n" +
                   $"Bus Type: {BusType}";
        }

        /// <summary>
        /// Проверяет, содержит ли объект корректные данные
        /// </summary>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(PortName);
        }
    }

    /*************************************************************************************************/
    public class ConnectionModel
    {
        public PortDeviceInfo _portDeviceInfo;
        public event Action<PortDeviceInfo> PortInfoUpdated;
        private SerialPort _serialPortHandler;
        private const int BAUDRATE = 115200;
        public ConnectionModel()
        {
            _portDeviceInfo = new PortDeviceInfo();
           // _serialPortHandler = new SerialPort(SerialPortManager.Instance.CurrentPortName, 115200);
            
        }
        /// <summary>
        /// Get list names values to COM-ports
        /// </summary>
        /// <returns></returns>
        public string[] GetSerialPorts()
        {
            string[] ports = SerialPort.GetPortNames();
            
            return ports;
        }
        /// <summary>
        /// This method opened COM-port and return result
        /// </summary>
        /// <param name="portName"></param>
        /// <param name="baudRate"></param>
        /// <returns></returns>
        public string PortOpenHandlerModel(string portName, string baudRate)
        {
            try
            {
                int baud = int.Parse(baudRate);
                _serialPortHandler = new SerialPort(portName, BAUDRATE);
                
                if (_serialPortHandler != null && _serialPortHandler.IsOpen)
                {
                    _serialPortHandler.Close();
                    _serialPortHandler.Dispose();
                }
                _serialPortHandler.Open();
                bool isOpen = _serialPortHandler.IsOpen;
                if (isOpen == true)
                {
                    /*Save state to port*/
                    SerialPortManager.Instance.UpdatePortOpened(portName, baud, _serialPortHandler);
                    return $"Port {portName} is open;";
                }
                else
                {
                    return $"Port {portName} is not open;";
                }

            }
            catch (UnauthorizedAccessException)
            {
                return $"The port {portName} is busy with another application.";
            }
            catch (IOException ex)
            {
                return $"Error I/O: {portName}";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }

        }
        /// <summary>
        /// Handler to Close Serial port
        /// </summary>
        /// <returns></returns>
        public string PortCloseHandlerModel()
        {
            if (_serialPortHandler != null)
            {
                if (_serialPortHandler.IsOpen )
                {
                    _serialPortHandler.Close();
                    SerialPortManager.Instance.UpdatePortClosed();
                    return $"[INFO]: {_serialPortHandler.PortName.ToString()} is closed.";
                }
                _serialPortHandler.Dispose ();
                _serialPortHandler = null;
            }
            else
            {
                return "Port is already closed";
            }
            return "Port is already closed";
        }
        /****************************************************************************/
        /// <summary>
        /// Getting information about the connected COM port device 
        /// </summary>
        /// <param name="comPortName">COM-port name value</param>
        /// <returns></returns>
        public PortDeviceInfo GetCompleteComPortDevice(string comPortName)
        {
            if (string.IsNullOrWhiteSpace(comPortName))
            {
                MessageBox.Show("COM-port name is incorrect.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            var portInfo = new PortDeviceInfo(comPortName);

            try
            {
   
                GetWmiPortInfo(comPortName, portInfo);

                portInfo.IsAvailable = CheckPortAvailability(comPortName);

                portInfo.IsVirtual = IsVirtualPort(portInfo);

                PortInfoUpdated?.Invoke(portInfo);

                return portInfo;
            }
            catch (Exception ex)
            {
                portInfo.Status = $"Error retrieving device info: {ex.Message}";
                MessageBox.Show($"Error retrieving device info: {ex.Message}", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                PortInfoUpdated?.Invoke(portInfo);
                return portInfo;
            }
        }
        /// <summary>
        /// Request for info for COM-port device
        /// </summary>
        /// <param name="portName"></param>
        /// <param name="portInfo"></param>
        private void GetWmiPortInfo(string portName, PortDeviceInfo portInfo)
        {
            try
            {
                string searchPattern = $"*{portName}*";
                using (var searcher = new ManagementObjectSearcher(
                    "root\\CIMV2",
                    $"SELECT * FROM Win32_PnPEntity " +
                    $"WHERE Caption LIKE '%{searchPattern}%' " +
                    $"OR Name LIKE '%{searchPattern}%' " +
                    $"OR DeviceID LIKE '%{portName}%' " +
                    $"OR Description LIKE '%{searchPattern}%'"))
                {
                    ManagementObjectCollection collection = searcher.Get();

                    if (collection.Count > 0)
                    {
              
                        foreach (ManagementObject queryObj in collection)
                        {
                            ParseManagementObject(queryObj, portInfo);
                            break; 
                        }
                    }
                    else
                    {
                        GetWmiPortInfoAlt(portName, portInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                portInfo.Status = $"WMI Error: {ex.Message}";
            }
        }
        /// <summary>
        /// Search info about COM port alternative
        /// </summary>
        /// <param name="portName"></param>
        /// <param name="portInfo"></param>
        private void GetWmiPortInfoAlt(string portName, PortDeviceInfo portInfo)
        {
            try
            {
                // Alternative research Win32_SerialPort
                using (var searcher = new ManagementObjectSearcher(
                    "root\\CIMV2",
                    $"SELECT * FROM Win32_SerialPort WHERE DeviceID LIKE '%{portName}%'"))
                {
                    ManagementObjectCollection collection = searcher.Get();

                    if (collection.Count > 0)
                    {
                        foreach (ManagementObject queryObj in collection)
                        {
                            ParseSerialPortManagementObject(queryObj, portInfo); 
                            break;
                        }
                    }
                    else
                    {
                        portInfo.Status = "Device information not found";
                    }
                }
            }
            catch (Exception ex)
            {
                portInfo.Status = $"Alternative WMI Error: {ex.Message}";
            }
        }
        /// <summary>
        /// Parse info about COM-port
        /// </summary>
        /// <param name="queryObj"></param>
        /// <param name="portInfo"></param>
        private void ParseSerialPortManagementObject(ManagementObject queryObj, PortDeviceInfo portInfo)
        {
            try
            {
                portInfo.Description = GetPropertyValue(queryObj, "Caption") ??
                                       GetPropertyValue(queryObj, "Name") ??
                                       GetPropertyValue(queryObj, "Description") ??
                                       "Unknown Serial Port";

                portInfo.DeviceID = GetPropertyValue(queryObj, "DeviceID") ?? "";
                portInfo.Manufacturer = GetPropertyValue(queryObj, "Manufacturer") ?? "";
                portInfo.Status = GetPropertyValue(queryObj, "Status") ?? "Unknown";
                portInfo.FriendlyName = GetPropertyValue(queryObj, "FriendlyName") ?? "";

                portInfo.BaudRatesSupported = GetPropertyIntValue(queryObj, "MaximumBaudRate");
                portInfo.SupportsHardwareFlowControl = GetPropertyBoolValue(queryObj, "SupportsHardwareFlowControl");
                portInfo.SupportsSoftwareFlowControl = GetPropertyBoolValue(queryObj, "SupportsSoftwareFlowControl");

                portInfo.DeviceType = "Serial Port";

                if (!string.IsNullOrEmpty(portInfo.DeviceID))
                {
                    GetAdditionalPortInfo(portInfo);
                }
            }
            catch (Exception ex)
            {
                portInfo.Status += $" [SerialPort Parse Error]: {ex.Message}";
            }
        }

        private void GetAdditionalPortInfo(PortDeviceInfo portInfo)
        {
            try
            {
        
                using (var searcher = new ManagementObjectSearcher(
                    "root\\CIMV2",
                    $"SELECT * FROM Win32_PnPEntity WHERE PNPDeviceID = '{portInfo.PNPDeviceID}'"))
                {
                    ManagementObjectCollection collection = searcher.Get();
                    if (collection.Count > 0)
                    {
                        foreach (ManagementObject queryObj in collection)
                        {
                            ParseManagementObject(queryObj, portInfo);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private void ParseManagementObject(ManagementObject queryObj, PortDeviceInfo portInfo)
        {
            try
            {
                portInfo.Description = GetPropertyValue(queryObj, "Caption") ??
                    GetPropertyValue(queryObj, "Name") ??
                    GetPropertyValue(queryObj, "Description") ??
                    "Unknown Device";

                portInfo.DeviceID = GetPropertyValue(queryObj, "DeviceID") ?? "";
                portInfo.Manufacturer = GetPropertyValue(queryObj, "Manufacturer") ?? "";
                portInfo.Status = GetPropertyValue(queryObj, "Status") ?? "Unknown";
                portInfo.FriendlyName = GetPropertyValue(queryObj, "FriendlyName") ?? "";
                portInfo.Service = GetPropertyValue(queryObj, "Service") ?? "";
                portInfo.ClassGuid = GetPropertyValue(queryObj, "ClassGuid") ?? "";
                portInfo.PNPDeviceID = GetPropertyValue(queryObj, "PNPDeviceID") ?? "";
                portInfo.DriverProvider = GetPropertyValue(queryObj, "DriverProviderName") ?? "";
                portInfo.DriverVersion = GetPropertyValue(queryObj, "DriverVersion") ?? "";
                portInfo.LocationInfo = GetPropertyValue(queryObj, "LocationInformation") ?? "";

                string errCode = GetPropertyValue(queryObj, "ConfigManagerErrorCode") ?? "";
                portInfo.ErrorCode = errCode;

                if (!string.IsNullOrEmpty(errCode))
                {
                    portInfo.Status = GetDeviceStatusFromErrorCode(errCode);
                }
                string installDateStr = GetPropertyValue(queryObj, "InstallDate");
                //if (!string.IsNullOrEmpty(installDateStr) && DateTime.TryParse(installDateStr, out DateTime installDate))
                //{
                //    portInfo.InstallDate = installDate;
                //}

                var hardwareIds = queryObj["HardwareID"] as string[];
                if (hardwareIds != null && hardwareIds.Length > 0)
                {
                    portInfo.HardwareID = hardwareIds[0];
                    portInfo.CompatibleIDs = new List<string>();
                    for (int i = 1; i < hardwareIds.Length; i++)
                    {
                        portInfo.CompatibleIDs.Add(hardwareIds[i]);
                    }
                }
                var compatibleIds = queryObj["CompatibleID"] as string[];
                if (compatibleIds != null)
                {
                    if (portInfo.CompatibleIDs == null)
                    {
                        portInfo.CompatibleIDs = new List<string>();
                    }
                    portInfo.CompatibleIDs.AddRange(compatibleIds);
                }
                portInfo.DeviceType = DetermineDeviceType(portInfo);
            }
            catch (Exception ex)
            {
                portInfo.Status += $" [Parse Error]: {ex.Message}";
            }
        }

        private string DetermineDeviceType(PortDeviceInfo portInfo)
        {
            if (string.IsNullOrEmpty(portInfo.Description))
                return "Unknown";

            string desc = portInfo.Description.ToLower();

            if (desc.Contains("serial") || desc.Contains("com"))
                return "Serial Port";
            if (desc.Contains("usb"))
                return "USB Device";
            if (desc.Contains("bluetooth"))
                return "Bluetooth";
            if (desc.Contains("virtual"))
                return "Virtual Port";
            if (desc.Contains("modem"))
                return "Modem";

            return "Other";
        }

        private bool CheckPortAvailability(string portName)
        {
            try
            {
                using (var port = new SerialPort(portName))
                {
                    port.Open();
                    bool isOpen = port.IsOpen;
                    port.Close();
                    return isOpen;
                }
            }
            catch
            {
                return false;
            }
        }

        private bool IsVirtualPort(PortDeviceInfo portInfo)
        {
            if (string.IsNullOrEmpty(portInfo.Description))
                return false;

            string desc = portInfo.Description.ToLower();
            string manufacturer = (portInfo.Manufacturer ?? "").ToLower();

            return desc.Contains("virtual") ||
                   desc.Contains("com0com") ||
                   desc.Contains("com2tcp") ||
                   manufacturer.Contains("virtual") ||
                   portInfo.DeviceType == "Virtual Port";
        }

        private string GetPropertyValue(ManagementObject obj, string propertyName)
        {
            return obj[propertyName]?.ToString() ?? string.Empty;
        }

        private int? GetPropertyIntValue(ManagementObject obj, string propertyName)
        {
            var value = obj[propertyName];
            if (value != null && int.TryParse(value.ToString(), out int intValue))
            {
                return intValue;
            }
            return null;
        }

        private bool? GetPropertyBoolValue(ManagementObject obj, string propertyName)
        {
            var value = obj[propertyName];
            if (value != null && bool.TryParse(value.ToString(), out bool boolValue))
            {
                return boolValue;
            }
            return null;
        }
        /// <summary>
        /// Get status number code error (custom for TEST)
        /// </summary>
        /// <param name="errCode"></param>
        /// <returns></returns>
        private string GetDeviceStatusFromErrorCode(string errCode)
        {
            switch (errCode)
            {
                case "0": return "OK";
                case "1": return "Device is not configured correctly";
                case "2": return "Windows cannot load the driver for this device";
                case "3": return "Driver for this device might be corrupted";
                case "4": return "Device is not working properly";
                case "5": return "Driver for the device requires a resource";
                case "6": return "Boot configuration conflict";
                case "7": return "Cannot filter";
                case "8": return "Driver loader missing";
                case "9": return "Device is reporting problems";
                case "10": return "Device cannot start";
                case "11": return "Device failed";
                case "12": return "Device cannot find enough free resources";
                case "13": return "Windows cannot verify the device's resources";
                case "14": return "Device cannot work properly";
                case "15": return "Device is using a resource";
                case "16": return "Device is requesting an unknown resource";
                case "17": return "Device was reinstalled";
                case "18": return "Windows cannot install the device";
                case "19": return "Device cannot start";
                case "20": return "Device has a problem";
                case "21": return "Windows is removing the device";
                case "22": return "Device was disabled";
                case "23": return "Device is not present";
                case "24": return "Device is not working";
                case "25": return "Device is waiting for its dependent devices";
                case "26": return "Device is not ready";
                case "27": return "Device does not have valid log configuration";
                case "28": return "Device drivers are not installed";
                case "29": return "Device is disabled";
                case "30": return "Device is using an IRQ resource";
                case "31": return "Windows cannot load the device drivers";
                default: return $"Error code: {errCode}";
            }
        }
    }
}
