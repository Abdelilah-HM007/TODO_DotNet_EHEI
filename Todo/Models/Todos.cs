using Todo.Enum;
using Todo.ViewModels;

namespace Todo.Models

{
    public class Todos
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public State Statut { get; set; }
   

        
    }
}
