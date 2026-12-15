using System.ComponentModel.DataAnnotations;

namespace Day6_NgoTrungKien.Models
{
    public class RegisterVM
    {
        [EmailAddress]
        public string email { get; set; }
        [DataType(DataType.Password)]
        public string password { get; set; }
        [DataType(DataType.Password)]
        [Compare("password", ErrorMessage = "Mat khau khong khop.")]
        public string confirmPassword { get; set; } = null;
    }
}
