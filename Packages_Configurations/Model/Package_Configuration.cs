using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Packages_Configurations.Model
{
    public class Package_Configuration
    {
        public string SpacewareAddress { get; set; } = string.Empty;
        public string TargetLogicalAddress { get; set; } = string.Empty;
        public string ProtocolId { get; set; } = string.Empty;
        public string Instruction { get; set; } = string.Empty;
        public bool PacketType { get; set; } // "0x01" или "0x00"
        public string InitiatorLogicalAddress { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public bool ReadWriteBit { get; set; }
        public bool VerifyBeforeWrite { get; set; }
        public bool Reply { get; set; }
        public bool IncrementAddress { get; set; }
        public int NumberOfReplyAddresses { get; set; }
        public string Key { get; set; } = string.Empty;
        public string ExtendedAddress { get; set; } = string.Empty;
        public string Address4Bytes { get; set; } = string.Empty;
        public string DataLength { get; set; } = string.Empty;
        public string HeaderCrc { get; set; } = string.Empty;
        public string Data { get; set; } = string.Empty;
        public string DataCrc { get; set; } = string.Empty;
        public bool EndOfPacket { get; set; }
        public string FieldAddressSpWrReply { get; set; } = string.Empty;

        public string StatusField { get; set; } = string.Empty;
        public string ReplyAddress { get; set; } = string.Empty;
        public Package_Configuration() { }

        /// <summary>
        /// Get length value packet
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public int PacketLength(Package_Configuration packet)
        {
            int counter = 0;
            while (packet != null)
            {
                counter++;
            }
            return counter;
        }



    }
}
