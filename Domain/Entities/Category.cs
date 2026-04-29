using Domain.Common;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Category: BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; }
        public Category(){ } // Parameterless constructor for EF Core
        public Category(string name, string description)
        {
            // عملت اكسيبشن جديد 
            if(string.IsNullOrWhiteSpace(name)) throw new GeneralException<Category>("Name is required");
            Name = name;
            Description = description;
        }

    }
}
