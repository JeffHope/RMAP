using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Manual_Configuration.Model
{
    public class UsbUartProtocolCommand
    {
        public const byte CONNECT       = 0x0A;
        public const byte ACK_CONNECT   = 0x1A;
        public const byte SET_PARAM     = 0x0B;
        public const byte ACK_SET_PARAM = 0x1B;
        public const byte RESET         = 0x0C;
        public const byte ACK_RESET     = 0x1C;
        public const byte WRITE_DATA    = 0x01;
        public const byte ACK_WRITE_DATA = 0x11;
        public const byte READ_DATA      = 0x02;
        public const byte ACK_READ_DATA  = 0x12;
        /// <summary>
        /// Returned array bytes ACK commands
        /// </summary>
        /// <returns></returns>
        public byte[] GetAllAckCmd()
        {
            return new byte[]
            {
                UsbUartProtocolCommand.ACK_CONNECT,
                UsbUartProtocolCommand.ACK_SET_PARAM,
                UsbUartProtocolCommand.ACK_RESET,
                UsbUartProtocolCommand.ACK_WRITE_DATA,
                UsbUartProtocolCommand.ACK_READ_DATA
            };
        }

        /// <summary>
        /// Check and return command value
        /// </summary>
        /// <param name="nameCmd"></param>
        /// <returns></returns>
        public byte CommandReturn(string nameCmd)
        {
            switch (nameCmd.ToUpper())
            {
                case "CONNECT":
                    {
                        return CONNECT;

                    }
                case "ACK_CONNECT":
                    {
                        return ACK_CONNECT;

                    }
                case "SET_PARAM":
                    {
                        return SET_PARAM;

                    }
                case "ACK_SET_PARAM":
                    {
                        return ACK_SET_PARAM;

                    }
                case "RESET":
                    {
                        return RESET;

                    }
                case "ACK_RESET":
                    {
                        return ACK_RESET;

                    }
                case "WRITE_DATA":
                    {
                        return WRITE_DATA;

                    }
                case "ACK_WRITE_DATA":
                    {
                        return ACK_WRITE_DATA;

                    }
                case "READ_DATA":
                    {
                        return READ_DATA;

                    }
                case "ACK_READ_DATA":
                    {
                        return ACK_READ_DATA;

                    }
                default: return 0xFF;
            }
        }
    }
}
