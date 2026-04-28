using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions;
// هو انا لازم اورث منه علشان احدد كل مشكلة واعملها كلاس منفصل
public class InsufficientFundsException : DomainException
{
    public InsufficientFundsException(string message) : base(message)
    {
    }

    public InsufficientFundsException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
