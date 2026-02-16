using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using RMAP.Settings_Connection.Model;
using System.IO.Ports;
using RMAP.Manual_Configuration.Model;
using RMAP.Manual_Configuration.Presenter;

namespace RMAP.Manual_Configuration.Model
{
 
    public class ManualConfigModel 
    {
        private UsbUartProtocolCommand _commandProtocolUsbUart;
        private readonly IUsbUartProtocolCommand _comProtocol;
        /// <summary>
        /// event ack response
        /// </summary>
        public event Action<string> AckReceivedEvent;
        public ManualConfigModel() 
        {
            
            _commandProtocolUsbUart = new UsbUartProtocolCommand();
            WaiteAckListening();
        }
       
        /// <summary>
        /// Request and Return Serial port current state
        /// </summary>
        /// <returns></returns>
        public ValidationStateProtocolManual PortStateRequest()
        {
            var _portState = SerialPortManager.Instance;
            if (_portState.IsPortOpen == true)
            {
                return ValidationStateProtocolManual.Sucess(/*$"[PORT STATE]: Port {_portState._SerialPortName} is opened."*/);
                
            }
            else
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: The port {_portState.CurrentPortName} is closed; open the port");
            }
        }
        /// <summary>
        /// Send byte command to Serial Port
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public ValidationStateProtocolManual SendCommandManual(string command)
        {
            var stateProtocol = PortStateRequest();
            var portManager = SerialPortManager.Instance;   
            if (!stateProtocol.IsValid == true)
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: Command not send. The port {portManager.CurrentPortName} is closed; open the port");
            }
            byte cmd = _commandProtocolUsbUart.CommandReturn(command);
            
            if (cmd == 0xFF)
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: Unknown command: {cmd}");
            }
            try
            {
                byte[] tempBuffer = new byte[] { cmd };
                SerialPortManager.Instance.PortInstance.Write(tempBuffer, 0, 1);
                return ValidationStateProtocolManual.Sucess();
            }
            catch (InvalidOperationException ex)
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: InvalidOperationException exception: {ex}");
            }
            catch(Exception ex)
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: Exception: {ex}");
            }

        }
        /// <summary>
        /// asynchronic method send command to target device
        /// </summary>
        /// <param name="commandPack"></param>
        /// <returns></returns>
        public async Task<ValidationStateProtocolManual> SendCommand(CommandHandlerManual commandPack)
        {
            var portManager = SerialPortManager.Instance;
            if (!portManager.IsPortOpen || portManager.PortInstance == null)
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: Port closed or is not available {portManager.CurrentPortName}");

            }
            var portUnit = portManager.PortInstance;
            var completePacket = BuilderCommand(commandPack);

        }
        /// <summary>
        /// Build Command custom protocol
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        private byte[] BuilderCommand(CommandHandlerManual unit)
        {
            byte[] result = null;
            byte cmdCode = Convert.ToByte(unit._CommandCode, 16);
            result[0] = cmdCode;
            byte dataLen = Convert.ToByte(unit._DataLength, 16);    
            result[1] = dataLen;
            byte[] data = Convert.FromHexString(unit._DataGeneral);
            
            for (int i = 2; i < data.Length; i++)
            {
                result[i] = data[i];
            }
            return result;
        }
        /// <summary>
        /// Asynchronic method for read bytes from COM-port, and compare receive value
        /// </summary>
        /// <returns></returns>
        public async Task<ValidationStateProtocolManual> WaitAckCommand()
        {
            var portManager = SerialPortManager.Instance;
            if (!portManager.IsPortOpen || portManager.PortInstance == null)
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: Port closed or is not available {portManager.CurrentPortName}");

            }
            var port = portManager.PortInstance;
            byte[] allAck = _commandProtocolUsbUart.GetAllAckCmd();
            
            var readTask = Task.Run(() => 
            {
                while(port.BytesToRead == 0) 
                {
                    Thread.Sleep(100);
                }
                return (byte)port.ReadByte();
            });
            if (await Task.WhenAny(readTask, Task.Delay(5000)) == readTask)
            {

                byte receivedByte = await readTask;
                foreach (byte ackByte in allAck)
                {
                    if (receivedByte == ackByte)
                    {
                        AckReceivedEvent?.Invoke(receivedByte.ToString());
                        return ValidationStateProtocolManual.Info($"[SUCESS]: ACK_byte {receivedByte} is received!");
                    }
                }
                return ValidationStateProtocolManual.Error($"[ERROR]: Not received ACK");
            }
            else
            {
                return ValidationStateProtocolManual.Error($"[ERROR]: Timeout waiting for ACK receive");
            }

        }
        /// <summary>
        /// Waaitnig receive ACK byte
        /// </summary>
        public async void WaiteAckListening()
        {
            while (true)
            {
                if (SerialPortManager.Instance.IsPortOpen)
                {
                    await WaitAckCommand();
                }
                await Task.Delay(5000);
            }
        }
        
    }
}
