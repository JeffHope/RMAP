using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMAP.Packages_Configurations.Validation
{
    public interface IValidator
    {
        enum ValidationErrorFlag
        {
            NoError = 0,
            ErrorIsNull = 1,
            ErrorSymbol = 2,
            ErrorSize = 3,
        }
        enum ValidationStateFlag
        {
            Valid = 0,
            NoValid = 1,
        }
        public struct ValidationState
        {
            public ValidationErrorFlag Error { get; set; }
            public ValidationStateFlag State { get; set; }
            public string Message { get; }
            public static ValidationState Valid => new ValidationState(ValidationStateFlag.Valid);
            public static ValidationState NoValid => new ValidationState(ValidationStateFlag.NoValid);
            public static ValidationState Invalid(ValidationErrorFlag error, string message = "")
               => new ValidationState(ValidationStateFlag.NoValid, error, message);
            public ValidationState(ValidationStateFlag state, ValidationErrorFlag error = ValidationErrorFlag.ErrorIsNull, string message = "")
            {
                State = state;
                Error = error;
                Message = message;
            }
            public bool IsValid => State == ValidationStateFlag.Valid;
        }

        /*Check correctly target and logical address*/
        ValidationState ValidateChangedAddress(string targetAddress, string logicAddress);
        /*Check format value address*/
        ValidationState ValidateFormatValueAddress(string address);

    }
}
