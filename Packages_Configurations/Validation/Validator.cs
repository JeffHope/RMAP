using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static RMAP.Packages_Configurations.Validation.IValidator;

namespace RMAP.Packages_Configurations.Validation
{
    public class Validator : IValidator, IViewValidator
    {
        private const string DEFAULT_LOGICAL_ADDRESS = "FE";

        public Validator() { }
        /*View section validation*/
        /*Check symbol on string*/
        public string NormalizedHex(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";

            return Regex.Replace(input, @"[^0-9A-Fa-f]", "").ToUpper();

        }
        /*Check symbol in string*/
        private bool IsHexChar(char c) =>
            c >= '0' && c <= '9' || c >= 'A' && c <= 'F';
        /*Check result string hex or string symbol*/
        public bool IsHexString(string input) =>
            Regex.IsMatch(input ?? "", @"^[0-9A-Fa-f\s]*$");
        /*Check general forms results*/
        public ValidateViewStateResult ValidateViewRealtime(string currentText, char newChar, string fieldName = null)
        {
            if (newChar == '\b')
            {
                return ValidateViewStateResult.Success();
            }
            newChar = char.ToUpper(newChar);
            if (!IsHexChar(newChar))
            {
                return ValidateViewStateResult.Error($"Symbol {newChar} is incorrect. Use to 0-9, A-F", canLeave: true);
            }
            return ValidateViewStateResult.Success();
        }
        /*Check format text field*/
        public string FormatHexTxt(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "";
            }
            string clean = Regex.Replace(input, @"[^0-9A-Fa-f]", "");
            if (string.IsNullOrEmpty(clean))
            {
                return "";
            }
            clean = clean.ToUpper();
            if (clean.Length <= 2)
            {
                return clean;
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < clean.Length; i += 2)
            {
                if (i > 0)
                {
                    sb.Append(" ");
                }
                int charsAdd = Math.Min(2, clean.Length - i);
                if (charsAdd > 0)
                {
                    sb.Append(clean.Substring(i, charsAdd));
                }
            }
            return sb.ToString();
        }
        /*Check fields SpWr address and target logical address*/
        public ValidateViewStateResult ValidateViewSpWrAddrLogAddr(string spaceWare, string logicAddr)
        {
            bool isSpaceWareEmpty = string.IsNullOrWhiteSpace(spaceWare);
            bool isLogicAddrEmpty = string.IsNullOrWhiteSpace(logicAddr);

            if (isSpaceWareEmpty && isLogicAddrEmpty)
            {
                return ValidateViewStateResult.Error("One of the fields must be filled in: SpaceWare Address или Target Logical Address.");
            }


            string normalizedSpaceWare = isSpaceWareEmpty ? "" : NormalizedHex(spaceWare);
            string normalizedLogicAddr = isLogicAddrEmpty ? "" : NormalizedHex(logicAddr);

            if (!isSpaceWareEmpty)
            {

                if (normalizedSpaceWare.Length == 0)
                {
                    return ValidateViewStateResult.Error("SpaceWare Address contains invalid characters. Only characters 0-9, A-F are allowed (no spaces, 0x, or other separators).");
                }


                if (normalizedSpaceWare.Length % 2 != 0)
                {
                    return ValidateViewStateResult.Error($"SpaceWare Address must contain an even number of bytes (2, 4, 6... characters). Current Length: {normalizedSpaceWare.Length} символов.");
                }

                if (spaceWare != normalizedSpaceWare && !string.IsNullOrWhiteSpace(spaceWare))
                {

                    if (Regex.IsMatch(spaceWare, @"[a-f]"))
                    {
                        return ValidateViewStateResult.Warning($"SpaceWare Address will be converted to uppercase: {normalizedSpaceWare}");
                    }
                }

                if (!isLogicAddrEmpty)
                {
                    if (normalizedLogicAddr.Length == 0)
                    {
                        return ValidateViewStateResult.Error("Target Logical Address field is Empty");
                    }

                    if (normalizedLogicAddr != DEFAULT_LOGICAL_ADDRESS)
                    {
                        return ValidateViewStateResult.Error($"If the SpaceWare Address field is filled in, the Target Logical Address field must be empty or contain the value FE. The current value: {normalizedLogicAddr}");
                    }

                    return ValidateViewStateResult.Success();
                }

                return ValidateViewStateResult.Success();
            }

            if (normalizedLogicAddr.Length == 0)
            {
                return ValidateViewStateResult.Error("Target Logical Address field is empty.");
            }

            if (normalizedLogicAddr.Length % 2 != 0)
            {
                return ValidateViewStateResult.Error($"The Target Logical Address must contain an even number of bytes (2, 4, 6... characters). Current length: {normalizedLogicAddr.Length}");
            }

            if (logicAddr != normalizedLogicAddr && !string.IsNullOrWhiteSpace(logicAddr))
            {
                if (Regex.IsMatch(logicAddr, @"[a-f]"))
                {
                    return ValidateViewStateResult.Warning($"The Target Logical Address will be converted to uppercase: {normalizedLogicAddr}");
                }
            }

            if (normalizedLogicAddr != DEFAULT_LOGICAL_ADDRESS)
            {

                return ValidateViewStateResult.Success();
            }
            else
            {

                return ValidateViewStateResult.Error("If Target Logical Address = FE, the SpaceWare Address field must be filled in.");
            }
        }
        /*Check Protocol Id value from field (обязательное поле RMAP: должен быть 0x01)*/
        public ValidateViewStateResult ValidateViewProtocolId(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Error("Required field: Protocol Identifier cannot be empty. Value must be 01.");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("Protocol Identifier must contain hexadecimal characters (0-9, A-F)", canLeave: true);
            }
            if (formalizedValue != "01")
            {
                return ValidateViewStateResult.Error($"Protocol Identifier value {input} is Incorrect!. \n" +
                                                     "Must be is 01", canLeave: true);
            }
            return ValidateViewStateResult.Success();
        }
        /*Check Data Length field value (обязательное поле RMAP: 24 бита)*/
        public ValidateViewStateResult ValidateViewDataLength(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Error("Required field: Data Length cannot be empty. Specify the data length (up to 6 hex characters, max 0xFFFFFF).");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("Data Length Value must contain hexadecimal symbols (0-9 and A-F)");
            }
            try
            {
                long value = Convert.ToInt64(formalizedValue, 16);
                if (value > 0xFFFFFF)
                {
                    return ValidateViewStateResult.Error("The data length value is out of range 0xFFFFFF" +
                                                         $"Current value {value}");
                }
            }
            catch (Exception ex)
            {
                return ValidateViewStateResult.Error($"Error conversion: {ex.Message}");
            }
            return ValidateViewStateResult.Success();
        }
        /*Check Key field*/
        public ValidateViewStateResult ValidateKeyValue(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Info("The default Key (00) is used.\n" +
                                                    "Make sure the target device accepts this value.");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("The Key value must contain only hexadecimal characters 0-9 and A-F.");
            }
            if (formalizedValue.Length > 2)
            {
                return ValidateViewStateResult.Error("The Key value must be 1 byte (two hexadecimal characters) in size.\n" +
                                                     $"Current value: {formalizedValue.Length}");
            }
            if (formalizedValue == "01")
            {
                return ValidateViewStateResult.Info("The correct value 01 is set according to the documentation.");
            }
            return ValidateViewStateResult.Success();
        }
        /*Checking Transaction Identifier value from field (обязательное поле RMAP: 16 бит = 2 байта = 4 hex-символа)*/
        public ValidateViewStateResult ValidateTransactionId(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Error("Required field: Transaction Identifier cannot be empty. Please enter 4 hex characters (0-9, A-F).");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("Transaction Identifier value must contain hexadecimal characters 0-9 and A-F.\n" +
                                                     $"Current value: {input}");
            }
            if (formalizedValue.Length > 4)
            {
                return ValidateViewStateResult.Error("Length value Transaction Identifier is incorrect. " +
                                                     "Must be is 4 bytes (8 hexadecimal characters)." +
                                                     $"Current value: {formalizedValue.Length}");
            }
            return ValidateViewStateResult.Info($"The Transaction Identifier {formalizedValue} is set to be a sent in the data packet.");
        }
        /*Check Extended Address*/
        public ValidateViewStateResult ValidateExtendedAddress(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Info("The Extended Address value cannot be empty");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("The extended address value must include hexadecimal values 0-9 and A-F.\n" +
                                                     $"Current value: {input}");
            }
            if (formalizedValue.Length != 2)
            {
                return ValidateViewStateResult.Error("The extension address length value exceeds the allowed range limit. It must be 1 byte (2 hexadecimal characteres).\n" +
                                                     $"Current value length: {formalizedValue.Length}");
            }
            return ValidateViewStateResult.Info($"The Extended Address {formalizedValue} is setting.");
        }
        /*Check target address general*/
        public ValidateViewStateResult ValidateGeneralAddress(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Info("The address value cannot be empty");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("The address value must contain only hexadecimal characters 0-9 and A-F.\n" +
                                                     $"Current value: {input}");
            }
            if (formalizedValue.Length != 32)
            {
                return ValidateViewStateResult.Error("The address length value is incorrect. Must be 32 bits (16 bytes, 32 hexadecimal characters).\n" +
                                                     $"Current value: {formalizedValue.Length}");
            }
            return ValidateViewStateResult.Info($"[VALIDATION SUCCEFULL]: The address value {formalizedValue} is setting.");
        }
        /*PRESENTER SECTION VALIDATION*/
        /*Check CRC value*/
        public ValidateViewStateResult ValidateCrcField(string crcField)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(crcField))
                {
                    return ValidateViewStateResult.Info("CRC field cannot be empty.");
                }
                string formalizedValue = NormalizedHex(crcField);
                if (string.IsNullOrEmpty(formalizedValue))
                {
                    return ValidateViewStateResult.Error("The CRC value must contain hexadecimal characters 0-9 and A-F.");
                }
                if (formalizedValue.Length % 2 != 0)
                {
                    return ValidateViewStateResult.Error("The CRC value must contain an integer number of bytes (an even number of characters).\n" +
                                                         $"Current value: {formalizedValue.Length}");
                }
                if (formalizedValue.Length < 2)
                {
                    return ValidateViewStateResult.Error("CRC value too short. Minimum 1 byte (2 characters).");
                }
                return ValidateViewStateResult.Success();
            }
            catch (Exception ex)
            {
                return ValidateViewStateResult.Error($"[VALIDATE ERROR]: {ex.Message}");
            }

        }
        /*Check address 4-bytes size (RMAP mandatory: 32 bits = 4 bytes = 8 hex characters)*/
        public ValidateViewStateResult ValidateAddressFourBytes(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Error("Required field: Address (4 bytes) cannot be empty. Enter 8 hexadecimal characters (0-9, A-F).");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("Address (4 bytes) must contain only hexadecimal characters 0-9 and A-F (no spaces, 0x, etc.).");
            }
            if (formalizedValue.Length % 2 != 0)
            {
                return ValidateViewStateResult.Error($"Address (4 bytes) must contain a whole number of bytes (even number of hex characters). Current length: {formalizedValue.Length}.");
            }
            if (formalizedValue.Length != 8)
            {
                return ValidateViewStateResult.Error($"Per RMAP specification the address is 32 bits (4 bytes = 8 hex characters). Current length: {formalizedValue.Length}.");
            }
            return ValidateViewStateResult.Success();
        }
        /*Check Initiator Logic Address (RMAP mandatory: 8 bits = 1 byte = 2 hex characters)*/
        public ValidateViewStateResult ValidateInitiatorLogicAddress(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return ValidateViewStateResult.Error("Required field: Initiator Logic Address cannot be empty. Enter 2 hexadecimal characters (0-9, A-F).");
            }
            var formalizedValue = NormalizedHex(input);
            if (string.IsNullOrEmpty(formalizedValue))
            {
                return ValidateViewStateResult.Error("Initiator Logic Address must contain only hexadecimal characters 0-9 and A-F (no spaces, 0x, etc.).");
            }
            if (formalizedValue.Length % 2 != 0)
            {
                return ValidateViewStateResult.Error($"Initiator Logic Address must contain a whole number of bytes (even number of hex characters). Current length: {formalizedValue.Length}.");
            }
            if (formalizedValue.Length != 2)
            {
                return ValidateViewStateResult.Error($"Per RMAP specification Initiator Logic Address is 8 bits (1 byte = 2 hex characters). Current length: {formalizedValue.Length}.");
            }
            return ValidateViewStateResult.Success();
        }
        /*Test methods*/
        public ValidationState ValidateChangedAddress(string targetAddress, string logicAddress)
        {
            bool isTargetEmpty = string.IsNullOrWhiteSpace(targetAddress);
            bool isLogickEmpty = string.IsNullOrWhiteSpace(logicAddress);

            if (isLogickEmpty)
            {
                return ValidationState.Invalid(ValidationErrorFlag.ErrorIsNull, "Target logical address required field");
            }
            string unversLogAddr = logicAddress.Trim().ToUpperInvariant();

            if (!Regex.IsMatch(unversLogAddr, @"^[0-9A-F]{1,2}$"))
            {
                return ValidationState.Invalid(ValidationErrorFlag.ErrorSymbol, "Target logical address must be a hexadecimal byte (00 - FF)");
            }

            if (unversLogAddr != DEFAULT_LOGICAL_ADDRESS)
            {
                if (!isTargetEmpty)
                {
                    return ValidationState.Invalid(ValidationErrorFlag.ErrorSymbol, $"For logical addressing (Target Logic Address = {unversLogAddr}), " +
                                                                                    "the SpaseWare Address field must be empty.");
                }
                return ValidationState.Valid;
            }
            else
            {
                if (isTargetEmpty)
                {
                    return ValidationState.Invalid(ValidationErrorFlag.ErrorSymbol, "When using the default address \"FE\", " +
                                                                                     "you must fill in the SpaceWare field with correct data.");
                }
            }
            return ValidationState.Valid;
        }
        public ValidationState ValidateFormatValueAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return ValidationState.Invalid(ValidationErrorFlag.ErrorIsNull, "The address cannot be empty");
            }
            string clearString = address.Trim().Replace("0x", "")
                                               .Replace("0X", "")
                                               .Replace(":", "")
                                               .Replace("-", "");

            if (!Regex.IsMatch(clearString, @"^[0-9A-Fa-f]+$"))
            {
                return ValidationState.Invalid(ValidationErrorFlag.ErrorSymbol, "The address can only contain valid hexadecimal characters (0-9, A-F)");
            }
            if (clearString.Length % 2 != 0)
            {
                return ValidationState.Invalid(ValidationErrorFlag.ErrorSize, "The address value must contain an integer number of bytes (even hexadecimal value).");
            }
            return ValidationState.Valid;
        }
    }
}
