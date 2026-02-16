using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Packages_Configurations.Model
{
    /// <summary>
    /// State codes for validtion packet
    /// </summary>
    public enum State
    {
        Success = 0,
        Info = 1,
        Warning = 2,
        Error = 3
    }
    public class ValidationPacketConfig
    {
        public bool _IsValid { get; set; }
        public string _Message { get; set; }
        public State _State { get; set; }
        public ValidationPacketConfig(bool isValid, string message, State state) 
        {
            _IsValid = isValid;
            _Message = message; 
            _State = state;
        }
        /// <summary>
        /// Static method returned process is Success message
        /// </summary>
        /// <returns></returns>
        public static ValidationPacketConfig Sucess() =>
           new ValidationPacketConfig(true, "", State.Success);
        /// <summary>
        /// Static method for return Info message about validation packet process
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ValidationPacketConfig Info(string message) =>
           new ValidationPacketConfig(true, message, State.Info);
        /// <summary>
        /// Return warning message about validation packet process
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ValidationPacketConfig Warning(string message) =>
           new ValidationPacketConfig(false, message, State.Warning);
        /// <summary>
        /// Return error message about validtion packet process
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ValidationPacketConfig Error(string message) =>
           new ValidationPacketConfig(false, message, State.Error);
    }
}
