namespace APIWebApplication.Models
{
    public record User(int Id, 
        string Email, 
        string Password, 
        string[] Roles);
}
