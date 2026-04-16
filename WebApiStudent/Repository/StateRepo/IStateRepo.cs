using WebApiStudent.Models;

namespace WebApiStudent.Repository.StateRepo
{
    public interface IStateRepo
    {
        List<State> GetAllStates();
        State Get(int id);
        State Post(State state);
        State Put(int id, State updatedState); 
        void Delete(int id);                   
    }
}