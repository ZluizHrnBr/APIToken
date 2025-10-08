namespace APIWebApplication.Dto
{
    public record UserDTO(int Id, string Username, string Email, string Senha, string[] Roles);
}
