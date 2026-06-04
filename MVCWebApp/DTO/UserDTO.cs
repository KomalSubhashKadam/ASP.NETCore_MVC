using System.ComponentModel.DataAnnotations;

namespace MVCWebApp.DTO
{
    public class UserDTO
    {
       
            [Key]
            public int Id { get; set; }
            public string UserName { get; set; } = null;
            public string Email { get; set; } = null;
            public string Password { get; set; } = null;
        
    }
}
