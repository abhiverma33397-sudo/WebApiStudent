namespace WebApiStudent.Models
{
    public class Profile
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Income { get; set; }
        public DateTime DateOfBirth { get; set; }

        
        public string Password { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsPass { get; set; }


        public int CityId { get; set; }
        public City? City { get; set; }
    }
}