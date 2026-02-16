using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMAP.Packages_Configurations.Model;

namespace RMAP.Packages_Configurations.Model
{

    public class ModelService
    {
        /// <summary>
        /// Package State and Configuration Tracking Object
        /// </summary>
        private readonly Package_Configuration _packetConfiguration;
        private ushort POLINOM_CALC = 0x107;
        private readonly string PathDefault = "D:\\Projects\\RMAP\\FileTest.txt";
        public ModelService() { }

        public enum WritePacketResult
        {
            Succes = 0,
            Error = 1
        }
        /// <summary>
        /// DI template: save state packet
        /// </summary>
        /// <param name="package_configuration"></param>
        public ModelService(Package_Configuration package_configuration)
        {
            _packetConfiguration = package_configuration;
        }
        /// <summary>
        /// The method is return value result
        /// calculating CRC
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public string CalculateCrc(string bytes)
        {
            byte[] data = StringToHexArray(bytes);
            byte crcVal = CalculateCrcMskPolinom(data);
            string res = bytes.Replace(" ", "")
                              .Replace("0x", "")
                              .Replace("0X", "") + crcVal.ToString("X2");
            return res;
        }
        /// <summary>
        /// Reverse byte
        /// </summary>
        /// <param name="value">input byte</param>
        /// <returns>returned value byte</returns>
        private byte ReverseByte(byte value)
        {
            byte result = 0;
            for (int i = 0; i < 8; i++)
            {
                result <<= 1;
                result |= (byte)(value & 1);
                value >>= 1;
            }
            return result;
        }
        /// <summary>
        /// Convertation string to bytes array
        /// </summary>
        /// <param name="value">input string</param>
        /// <returns>bytes array</returns>
        private byte[] StringToHexArray(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new byte[0];
            }
            string cleanValue = value.Replace(" ", "").Replace("0x", "").Replace("0X", "");
            if (string.IsNullOrEmpty(cleanValue))
            {
                return new byte[0];
            }
            if (cleanValue.Length % 2 != 0)
            {
                cleanValue = "0" + cleanValue;
            }
            byte[] bytes = new byte[cleanValue.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                string byteVal = cleanValue.Substring(i * 2, 2);
                bytes[i] = Convert.ToByte(byteVal, 16);
            }
            return bytes;
        }
        /// <summary>
        /// Method calculating the Polinom value
        /// for calculating general value CRC
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private byte CalculateCrcMskPolinom(byte[] data)
        {
            ushort crc = 0x0000;
            const ushort polinoma = 0x107;
            foreach (byte b in data)
            {
                byte revByte = ReverseByte(b);
                crc ^= (ushort)(revByte << 8);
                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x0100) != 0)
                    {
                        crc = (ushort)(crc << 1 ^ polinoma);
                    }
                    else
                    {
                        crc <<= 1;
                    }
                    crc &= 0x01FF;
                }
            }
            byte res = (byte)crc;
            return ReverseByte(res);
        }
        /// <summary>
        /// TEST: Method for writing assembled packet
        /// to file
        /// </summary>
        /// <param name="packet">Input assembled packet</param>
        /// <returns>Result after writing to file operation</returns>
        public ValidationPacketConfig WritePacketToFile(string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                File.AppendAllText(PathDefault, txt + "\n");
                return ValidationPacketConfig.Sucess();
            }
            else
            {
                return ValidationPacketConfig.Error("Packet is empty or have error;");
            }
            
        }
        /// <summary>
        /// Boolean type to Integer type convertation (int = 4 bytes)
        /// </summary>
        /// <param name="obj">input boolean value</param>
        /// <returns>Return integer value</returns>
        private int BoolToInt(bool obj)
        {
            return obj ? 1 : 0;
        }

    }
}
