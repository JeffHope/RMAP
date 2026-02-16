using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Settings_Connection.Model
{
    public enum StateSending
    {
        Valid = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
        Critical = 4
    }
    /// <summary>
    /// Data packet sending state class 
    /// </summary>
    /// 

    public class ValidationStateProtocolManual
    {
        /*Final notification of the send/read result state*/
        public bool IsValid { get; }
        public string Message { get; }
        public StateSending State {  get; }

        public ValidationStateProtocolManual(bool _isValid, string _message, StateSending _state)
        {
            IsValid = _isValid; 
            Message = _message;
            State = _state;
        }
        public static ValidationStateProtocolManual Sucess() =>
            new ValidationStateProtocolManual(true, " ", StateSending.Valid);
        public static ValidationStateProtocolManual Info(string message) =>
            new ValidationStateProtocolManual(true, message, StateSending.Info);
        public static ValidationStateProtocolManual Warning(string message) =>
            new ValidationStateProtocolManual(false, message, StateSending.Warning);
        public static ValidationStateProtocolManual Error(string message) =>
            new ValidationStateProtocolManual(false, message, StateSending.Error);
    }
}
