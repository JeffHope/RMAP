using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMAP.Packages_Configurations.Validation;

namespace RMAP
{
    public interface IViewValidator
    {

        /// <summary>
        /// Checkout for string in realtime
        /// </summary>
        /// <param name="currentText">Checking string</param>
        /// <param name="newChar">Selected character by lines</param>
        /// <param name="fieldName">Name the field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateViewRealtime(string currentText, char newChar, string fieldName = null);
        /// <summary>
        /// Formatting the string hex 
        /// </summary>
        /// <param name="input">string value</param>
        /// <returns></returns>
        string FormatHexTxt(string input);
        ///// <summary>
        ///// Full validation for non-visible focus
        ///// </summary>
        ///// <param name="fieldName">Name field</param>
        ///// <param name="value">String value from field</param>
        ///// <param name="expectedLen">Length string</param>
        ///// <returns></returns>
        //ValidateViewStateResult ValidateViewFieldFocus(string fieldName, string value, int? expectedLen = null);
        /// <summary>
        /// Checkout and validation space ware address and logical address
        /// </summary>
        /// <param name="spaceWare">value from string spwr addr</param>
        /// <param name="logicAddr">value from target logic addr</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateViewSpWrAddrLogAddr(string spaceWare, string logicAddr);
        /// <summary>
        /// Check and format hex string
        /// </summary>
        /// <param name="input">string value form field</param>
        /// <returns></returns>
        string NormalizedHex(string input);
        /// <summary>
        /// Check at to string include self to hex symbol
        /// </summary>
        /// <param name="input">value from string</param>
        /// <returns></returns>
        bool IsHexString(string input);
        /// <summary>
        /// Check value from Protocol Identifier form
        /// </summary>
        /// <param name="input">Value from field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateViewProtocolId(string input);
        /// <summary>
        /// Check value from Data Length field
        /// </summary>
        /// <param name="input">Value from field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateViewDataLength(string input);
        /// <summary>
        /// Checking value from Key field form
        /// </summary>
        /// <param name="input">Value from field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateKeyValue(string input);
        /// <summary>
        /// Check correctly trainsaction identifier value
        /// </summary>
        /// <param name="input">Value from field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateTransactionId(string input);
        /// <summary>
        /// Checking the correctness of the extension address value
        /// </summary>
        /// <param name="input">value from field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateExtendedAddress(string input);
        /// <summary>
        /// Checking tje correctness of the general taget address value
        /// </summary>
        /// <param name="input">Value from field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateGeneralAddress(string input);
        /// <summary>
        /// Checking the required RMAP field: Address 4 bytes (32 bits = 8 hex characters)
        /// </summary>
        ValidateViewStateResult ValidateAddressFourBytes(string input);
        /// <summary>
        /// Checking the required RMAP field: Initiator Logic Address (8 bits = 2 hex characters)
        /// </summary>
        ValidateViewStateResult ValidateInitiatorLogicAddress(string input);
    }
}
