using System.Collections.Generic;

namespace APIWebApplication.Models
{
    public class User
    {
        

        public int Id { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public List<string> Roles { get; set; }

        public User(int Id, string Email, string Username, string Password, List<string> Roles)
        {
            this.Id = Id;
            this.Email = Email; 
            this.Username = Username;   
            this.Password = Password;
            this.Roles = Roles;
        }

       
    }
}
