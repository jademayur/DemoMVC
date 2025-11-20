using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models
{
    public class AddProductViewModel
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
