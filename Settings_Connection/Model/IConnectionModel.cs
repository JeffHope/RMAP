using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Settings_Connection.Model
{
    public interface IConnectionModel
    {
        /// <summary>
        /// Get Serial ports names list
        /// </summary>
        /// <returns></returns>
        string[] GetSerialPorts();
      
    }
}
