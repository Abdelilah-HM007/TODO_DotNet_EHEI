using Microsoft.VisualBasic;
using Todo.ViewModels;
using Todo.Models;

namespace Todo.Mappers
{
    public class Todomapper
    {
        public static Todos getTodoFromTodoaddvm(Todoaddvm vm)
        {

            return new Todos()
             {
                 Libelle = vm.Libelle,
                 Description = vm.Description,
                 Date = vm.Date,
                 Statut = vm.statut
             };
            
        }
    }
}
