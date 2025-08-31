using System.ComponentModel.DataAnnotations;

namespace ChatApplication.Entities
{
    public class AppUser
    {
        public int Id { get; set; } // this will generate new id every time 
        public string Name { get; set; } = string.Empty; // string without a ? means the property is non-nullable.

        public string? Email { get; set; } // string with ? means the property is nullable. Here string should be string | null. 

    }
}
