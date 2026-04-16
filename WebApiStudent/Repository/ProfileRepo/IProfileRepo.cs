using WebApiStudent.Models;
using System.Collections.Generic;

namespace WebApiStudent.Repository.ProfileRepo   
{
    public interface IProfileRepo
    {
        public List<Profile> GetAllProfiles();
        public Profile GetProfileById(int id);
        public void PostProfile(Profile profile);
        public Profile UpdateProfile(Profile profile);
        public void DeleteProfile(int id);
    }
}