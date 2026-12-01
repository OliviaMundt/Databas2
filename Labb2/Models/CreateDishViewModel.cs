using System.ComponentModel.DataAnnotations;

namespace Labb2.Models
{
    public class CreateDishViewModel
    {
        [Required(ErrorMessage = "Du måste ange ett namn på rätten")]
        public string Name { get; set; }

        [Range(1, 600, ErrorMessage = "Tiden måste vara mellan 1 och 600 minuter")]
        public int Time { get; set; }
        public List<Diet>? AllDiets { get; set; }

        public List<int> ChosenDiets { get; set; } = new List<int>();

        public int DishId { get; set; }

    }
}
