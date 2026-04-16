using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiStudent.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PinCode { get; set; }

      
        public int StateId { get; set; }

        [ForeignKey("StateId")]
        public State? State { get; set; }
    }
}