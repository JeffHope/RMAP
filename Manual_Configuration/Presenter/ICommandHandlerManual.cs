using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Manual_Configuration.Presenter
{
    public interface ICommandHandlerManual
    {
        void SetParameters(string cmd, string len, string data);
        void SetAddress(string address);
        void SetCommandCode(string commandCode);
        string AddressReturn();
        string CommandCodeReturn();
    }
}
