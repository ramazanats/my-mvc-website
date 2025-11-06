using System.ComponentModel.DataAnnotations;

namespace website.Models;

public class UserLoginModel
{


    public string Username { get; set; } = null!;
    [Required(ErrorMessage = "Şifre Giriniz")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;
}