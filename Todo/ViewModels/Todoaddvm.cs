using System.ComponentModel.DataAnnotations;
using Todo.Enum;

namespace Todo.ViewModels
{
    public class Todoaddvm
    {
        [Required(ErrorMessage = "Le libelle est obligatoire")]
        public string Libelle { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
        [Required]
        public State statut { get; set; }
    }
}
