using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    #region standard
    //public sealed class GeneralException : Exception
    //{
    //    public GeneralException()
    //    {
    //    }

    //    public GeneralException(string? message) : base(message)
    //    {

    //    }


    //    public GeneralException(string? message, Exception? innerException) : base(message, innerException)
    //    {
    //    }
    //} 
    #endregion
    // جعل الكلاس Generic <T>
    public class GeneralException<T> : Exception where T : class
    {
        public GeneralException(string message)
            : base($"[{typeof(T).Name} Error]: {message}") // here the typeof(t).Name = the Data Type itself and it's name.
        {
        }

        // يمكنك إضافة Constructor يقبل معلومات إضافية
        public GeneralException(string message, string extraInfo)
            : base($"[Entity: {typeof(T).Name}] | {message} | Details: {extraInfo}")
        {
        }
    }
}
