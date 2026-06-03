using System.ComponentModel.DataAnnotations;

namespace MVCWebApp.Models
{
    public class User
    {
        [Key]
        public int Id { get;set; }
        public string UserName { get; set; } = null;
        public string Eamil { get; set; } = null;
        public string Password { get; set; } = null;
    }
}
