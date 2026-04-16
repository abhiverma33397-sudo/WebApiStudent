using Microsoft.EntityFrameworkCore;
using WebApiStudent.Data;
using WebApiStudent.Models;

namespace WebApiStudent.Repository.StateRepo
{
    public class StateRepo : IStateRepo
    {
        private readonly DataContext _context;

        public StateRepo(DataContext context)
        {
            _context = context;
        }

        public List<State> GetAllStates()
        {
            return _context.States.Include(s => s.Country).ToList();
        }

        public State Get(int id)
        {
            return _context.States
                           .Include(s => s.Country)
                           .FirstOrDefault(s => s.Id == id);
        }

        public State Post(State state)
        {
            _context.States.Add(state);
            _context.SaveChanges();
            return state;
        }

        public State Put(int id, State updatedState)
        {
            try
            {
                var existingState = _context.States.Find(id);

                if (existingState == null)
                {
                    return null;
                }

                existingState.Name = updatedState.Name;
                existingState.ShortName = updatedState.ShortName;
                existingState.CountryId = updatedState.CountryId;

                _context.SaveChanges();

                return _context.States
                               .Include(s => s.Country)
                               .FirstOrDefault(s => s.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while updating the state: {ex.Message}");
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                var state = _context.States.Find(id);
                if (state == null)
                    return;

                _context.States.Remove(state);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting the state: {ex.Message}");
                throw;
            }
        }
    }
}