using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiStudent.Data;
using WebApiStudent.Models;
using WebApiStudent.Repository.ProfileRepo;

namespace WebApiStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {

        private readonly IProfileRepo _profileRepo;

        public ProfileController(IProfileRepo profileRepo)
        {
            _profileRepo = profileRepo;
        }

        [HttpPost]
        public IActionResult Post(Profile profile)
        {
            _profileRepo.PostProfile(profile);
            return Ok("Data Added Successfully");
        }   
           
        

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_profileRepo.GetAllProfiles());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var profile = _profileRepo.GetProfileById(id);
            if (profile == null)
            {
                return NotFound();
            }
            return Ok(profile);
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, Profile profile)
        {
            var existingProfile = _profileRepo.GetProfileById(id);

            if (existingProfile == null)
            {
                return NotFound();
            }

            existingProfile.Name = profile.Name;
            existingProfile.PhoneNumber = profile.PhoneNumber;
            existingProfile.Email = profile.Email;
            existingProfile.Income = profile.Income;
            existingProfile.DateOfBirth = profile.DateOfBirth;
                
            _profileRepo.UpdateProfile(existingProfile);

            return Ok(existingProfile);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var profile = _profileRepo.GetProfileById(id);
            if (profile == null)
            {
                return NotFound(new { message = $"Profile with Id {id} not found." });
            }

            _profileRepo.DeleteProfile(id);
            //_profileRepo.SaveChanges();l

            return Ok(new { message = $"Profile with Id {id} deleted successfully." });
        }

    }
}
