using Microsoft.AspNetCore.Identity;

namespace AppForSEII.API.Models;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public ApplicationUser()
    {
    }
    public ApplicationUser(string id, string name, string surname, string userName, int telefono)
    {
        Id = id;
        Name = name;
        Surname = surname;
        UserName = userName;
        Email = userName;
        Telefono = telefono;
    }

    [StringLength(50)]
    public string? Name {get;set;}

    [Range(100000000, 999999999, ErrorMessage = "El teléfono debe tener 9 dígitos")]
    public int Telefono {get;set;}

    [StringLength(50)]
    public string? Surname {get;set;}
}
