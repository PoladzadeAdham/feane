using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace feane.ViewModel.FoodViewModel
{
    public class FoodUpdateVm
    {
        public int Id { get; set; }
        [Required, MaxLength(256)]
        public string Title { get; set; }
        [Required, MaxLength(256)]
        public string Description { get; set; }
        public IFormFile? Image { get; set; }
        [Required, Precision(7, 2)]
        public double Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
