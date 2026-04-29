using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public record Address
    {
        public int Id { get; set; }
        public string Street { get; init; }
        public string City { get; init; }
        public string ZipCode { get; init; }

        // Constructor (Validation)
        public Address() { } // parameterless constructor for EF Core
        public Address(string street, string city, string zipcode)
        {
            // no empty Address
            if (string.IsNullOrEmpty(street))
                throw new GeneralException<Address>("Street is required and can't be Empty");
            
            if (string.IsNullOrEmpty(city))
                throw new GeneralException<Address>("City is required and can't be Empty");

            if (string.IsNullOrEmpty(zipcode))
                throw new GeneralException<Address>("ZipCode is required and can't be Empty");
            this.Street = street;
            this.City = city;
            this.ZipCode = zipcode;
        }
    }
}
