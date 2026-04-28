using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public enum Category
{
    // create random Category for products.
    None,
    Electronics,
    Clothing,
    HomeAppliances,
    Books,
    Toys,
    Sports,
    Beauty,
    Automotive,
    Health,
    Furniture,
    Jewelry,
    Music,
    OfficeSupplies,
    PetSupplies,
    Garden,
    Food,
    Beverage,
}
public class ProductCategory
{
    // Entity for ProductCategory, so if we diside to add new Category we can add it here and it will be reflected in the Product entity.
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public ProductCategory(int id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

}
