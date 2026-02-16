using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMAP.Packages_Configurations.Validation;

namespace RMAP.Packages_Configurations.Presenter
{
    public interface IPresenterValidator
    {
        /// <summary>
        /// Checking the validity of the entered data
        /// </summary>
        /// <param name="crcField">Value from field</param>
        /// <returns></returns>
        ValidateViewStateResult ValidateCrcField(string crcField);

    }
}
