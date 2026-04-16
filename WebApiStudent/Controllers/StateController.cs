using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiStudent.Data;
using WebApiStudent.Models;
using WebApiStudent.Repository.StateRepo;

namespace WebApiStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateRepo _stateRepo;

        public StateController(IStateRepo stateRepo)
        {
            _stateRepo=stateRepo;
        }

        [HttpGet]
        public List<State> GetAllStates()
        {
            return _stateRepo.GetAllStates();
        }

        [HttpGet("{id}")]
       public State Get(int id)
        {
            return _stateRepo.Get(id);
        }

        [HttpPost]
        public void Post(State state)
        {
            _stateRepo.Post(state);
        }
       
        [HttpPut("{id}")]
        public IActionResult UpdateState(int id, [FromBody] State state)
        {
            try
            {
                if (state == null)
                    return BadRequest("Invalid state data.");

                var updatedState = _stateRepo.Put(id, state);

                if (updatedState == null)
                    return NotFound($"State with ID {id} not found.");

                return Ok(updatedState);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            _stateRepo.Delete(id);
        }
           
        
        }
    }

