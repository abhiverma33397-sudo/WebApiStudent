using System.ComponentModel.DataAnnotations;

namespace WebApiStudent.Models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }

       
        public string Name { get; set; }

        public int Code { get; set; }
    }
}