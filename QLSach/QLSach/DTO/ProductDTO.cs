using QLSach.Models;

namespace QLSach.DTO
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public string CategoryName { get; set; }

        public ProductDTO(int id, string name, string description, decimal price, string categoryname)
        {
            Id = id;              
            Name = name;
            Description = description;
            Price = price;
            CategoryName = categoryname;
        }
    }
}
