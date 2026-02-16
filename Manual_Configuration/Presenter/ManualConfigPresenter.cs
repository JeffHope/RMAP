using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMAP.Manual_Configuration.Model;
using RMAP.Manual_Configuration.View;

namespace RMAP.Manual_Configuration.Presenter
{
    public class ManualConfigPresenter
    {
        private ManualConfigModel _manualConfigModel;
        private IManualView _view;
        private ICommandHandlerManual _iCommandHandlerManual;
        public ManualConfigPresenter() { } 
        public ManualConfigPresenter(IManualView view, ICommandHandlerManual cmdHandlerManual)
        {
            _iCommandHandlerManual = cmdHandlerManual;
            _view = view;
            _manualConfigModel = new ManualConfigModel();
            _manualConfigModel.AckReceivedEvent += AckSetReceive;
            SubscribeEvents();
        }
        /// <summary>
        /// Handler for asynchronic Read ACK byteds from COM-port 
        /// </summary>
        /// <param name="message"></param>
        private void AckSetReceive(string message)
        {
            _view.SetLogoutMessageManualConfig($"[ACK RESPONSE]: {message}");
        }
        /// <summary>
        /// Subscribes to events handlers
        /// </summary>
        private void SubscribeEvents()
        {
            _view.SendCmdManualConf += HandlerEventClickBtnSendCmd;
            _view.ReadDataConfirm += EventCommandHandler;
            
        }
        /// <summary>
        /// Send command to COM-port
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void HandlerEventClickBtnSendCmd(object sender, EventArgs e)
        {
            string cmd = _view.GetValueCmdView();
            
            if (!string.IsNullOrEmpty(cmd))
            {
                string result = SendCommandResenter(cmd);
                BlockedButton(false);              
                var ackResult = await _manualConfigModel.WaitAckCommand();                
                BlockedButton(true);
                _view.SetLogoutMessageManualConfig(result);
                _view.SetLogoutMessageManualConfig($"[ACK RESPONSE]: {ackResult.Message}");
            }
            else
            {
                _view.SetLogoutMessageManualConfig($"[ERROR]: Command is not changed");
            }
        }
        /// <summary>
        /// Blocked buttons 
        /// </summary>
        /// <param name="state"></param>
        private void BlockedButton(bool state)
        {
            _view.AllBtnBlocked(state);
        }
        /// <summary>
        /// Send command byte to COM-port
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public string SendCommandResenter(string command)
        {
            //var result = _manualConfigModel.SendCommandManual(command);
            if ((!string.IsNullOrEmpty(_iCommandHandlerManual.AddressReturn())) && (!string.IsNullOrEmpty(_iCommandHandlerManual.CommandCodeReturn())))
            {
                var result = _manualConfigModel.ReadDataRegister(_iCommandHandlerManual.AddressReturn(), _iCommandHandlerManual.CommandCodeReturn());
                return $"[INFO]: Command send {result.Message}";
            }
            else
            {
                return $"[ERROR]: Adrress or Command code is empty!";
            }          
        }

        /// <summary>
        /// This handler event command changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EventCommandHandler (object sender, CommandDataConfirm e)
        {
            _iCommandHandlerManual.SetParameters(e._CommandCode,e._DataLength,e._DataGeneral);
            //MessageBox.Show($"{e._CommandCode}\n{e._DataLength}\n{e._DataGeneral}", "CHECK", MessageBoxButtons.OK, MessageBoxIcon.Information );
        }
    }
}
