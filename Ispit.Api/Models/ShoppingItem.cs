using System.ComponentModel.DataAnnotations;

namespace Ispit.APi.Models
{
    public class ShoppingItem
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Manufacturer { get; set; }
    }
}
