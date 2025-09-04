using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebN1.Models
{
    public class Category
    {
        //[Table("Categories")] doi ten bang theo sql

        [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    //public List<Product> Products { get; set; }
    public ICollection<Product> Products {  get; set; }     
    }
}
