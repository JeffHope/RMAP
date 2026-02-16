using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Manual_Configuration.View
{
    public interface IManualView
    {
        /// <summary>
        /// Event click button for send manual command default 
        /// </summary>
        event EventHandler SendCmdManualConf;
        /// <summary>
        /// Event read data
        /// </summary>
        event EventHandler<CommandDataConfirm> ReadDataConfirm;
        /// <summary>
        /// Get value command from List view
        /// </summary>
        /// <returns></returns>
        string GetValueCmdView();
        /// <summary>
        /// Set message string to logout window Manual config
        /// </summary>
        /// <param name="message"></param>
        void SetLogoutMessageManualConfig(string message);
        /// <summary>
        /// Activated/Disactivated buutton send cummand
        /// </summary>
        /// <param name="enable"></param>
        void SendCommandBtnEnable(bool enable);
        /// <summary>
        /// Blocked Button
        /// </summary>
        /// <param name="state"></param>
        void AllBtnBlocked(bool state);
        /// <summary>
        /// Create new dialog form for enter data
        /// request to target device (address, data length, data)
        /// </summary>
        /// <param name="cmd"></param>
        void ShowEnterAddrDataLen(string cmd);
    }
}
