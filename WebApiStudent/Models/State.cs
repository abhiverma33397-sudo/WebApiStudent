using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiStudent.Models
{
    public class State
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }

       
        public int CountryId { get; set; }

        [ForeignKey("CountryId")]
        public Country? Country { get; set; }
    }
}