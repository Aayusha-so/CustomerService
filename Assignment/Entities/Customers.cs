using System.ComponentModel.DataAnnotations;

namespace Assignment.Entities
{
    public class Customers
    {
        [Key]
        public int Id { get; set; }


        public string FullName { get; set; }

        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }



    }
}
