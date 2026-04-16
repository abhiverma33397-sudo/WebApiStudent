using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using WebApiStudent.Data;
using WebApiStudent.Migrations;
using WebApiStudent.Models;


namespace WebApiStudent.Repository.ProfileRepo   
{
    public class ProfileRepo : IProfileRepo
    {
        private readonly DataContext _context;

        public ProfileRepo(DataContext context)
        {
            _context = context;
        }

        public List<Profile> GetAllProfiles()
        {
            return _context.Profiles.Include(p => p.City).ToList();
        }

        public Profile GetProfileById(int id)
        {
            return _context.Profiles.Include(p => p.City).FirstOrDefault(p => p.Id == id);
        }

        public void PostProfile(Profile profile)
        {
            _context.Profiles.Add(profile);
            _context.SaveChanges();
        }
        public Profile UpdateProfile(Profile profile)
        {
            var existingProfile = _context.Profiles.FirstOrDefault(p => p.Id == profile.Id);

            if (existingProfile == null)
            {
                return null;
            }

            existingProfile.Name = profile.Name;
            existingProfile.Email = profile.Email;
            existingProfile.PhoneNumber = profile.PhoneNumber;
            existingProfile.Password= profile.Password;
            _context.SaveChanges();

            return existingProfile;
        }



        public void DeleteProfile(int id)
        {
            var profile = _context.Profiles.Find(id);
            if (profile != null)
            {
                _context.Profiles.Remove(profile);
                _context.SaveChanges();
            }
        }



    }
}