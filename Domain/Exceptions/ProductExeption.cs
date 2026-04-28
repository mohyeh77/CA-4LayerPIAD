using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class ProductExeption : DomainException
    {
        public ProductExeption(string message) : base(message)
        {
        }

        public ProductExeption(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
