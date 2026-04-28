using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects;

public record Contacts
{
    // implmentation of Contacts value object, What implementation should be in Contacts value object? 
    // I think we can have Email, PhoneNumber, and Address as properties of Contacts value object, and we can have a constructor to validate the properties, and we can have a method to update the properties, and we can have a method to get the properties, and we can have a method to compare the properties, and we can have a method to clone the object, and we can have a method to convert the object to string, and we can have a method to convert the object to json, and we can have a method to convert the object to xml, and we can have a method to convert the object to csv, and we can have a method to convert the object to yaml, and we can have a method to convert the object to binary, and we can have a method to convert the object to base64, and we can have a method to convert the object to hex, and we can have a method to convert the object to octal, and we can have a method to convert the object to decimal, and we can have a method to convert the object to roman, and we can
    public string Email { get; init; }
    public string PhoneNumber { get; init; }
    public string PhoneNumberWork { get; init; }



}
