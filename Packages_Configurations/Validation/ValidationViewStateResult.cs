using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static RMAP.IViewValidator;

namespace RMAP.Packages_Configurations.Validation
{
    /*State validation flags*/
    public enum ValidateViewState
    {
        Valid = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
        Critical = 4
    }
    /*State and result representation class*/
    public class ValidateViewStateResult
    {
        public bool IsValid { get; }
        public ValidateViewState State { get; }
        public string Message { get; }
        public bool LeaveField { get; }

        public ValidateViewStateResult(bool isValid, ValidateViewState state,
                                        string message, bool leaveField = true)
        {
            IsValid = isValid;
            State = state;
            Message = message;
            LeaveField = leaveField;
        }

        /*Method accept success*/
        public static ValidateViewStateResult Success() =>
            new ValidateViewStateResult(true, ValidateViewState.Valid, null);
        /*Method returned info message*/
        public static ValidateViewStateResult Info(string message) =>
            new ValidateViewStateResult(true, ValidateViewState.Info, message);
        /*Method returned warning message*/
        public static ValidateViewStateResult Warning(string message) =>
            new ValidateViewStateResult(false, ValidateViewState.Warning, message);
        /*Method returned error message and blocked field*/
        public static ValidateViewStateResult Error(string message, bool canLeave = false) =>
            new ValidateViewStateResult(false, ValidateViewState.Error, message, canLeave);
        /*Method returned critical state message and blocked field*/
        public static ValidateViewStateResult Critical(string mesaage) =>
            new ValidateViewStateResult(false, ValidateViewState.Critical, mesaage, false);
    }
}
