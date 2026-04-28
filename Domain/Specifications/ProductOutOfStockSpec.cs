using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications
{
    public class ProductOutOfStockSpec: DomainException
    {
        public ProductOutOfStockSpec(string productName): base($"عذراً النمتج {productName} غير متوفر حالياً")
        {

        }
    }
}
