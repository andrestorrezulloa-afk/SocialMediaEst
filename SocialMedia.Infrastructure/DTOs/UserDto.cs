namespace SocialMedia.Infrastructure.DTOs
{
    public class UserDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int UsuariosDiferentes { get; set; } 
    }
}
