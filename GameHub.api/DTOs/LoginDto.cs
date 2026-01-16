namespace GameHub.api.DTOs;

public class LoginDto
{
    public string Username { get; set; } = null!; //Contiene solo lo necesario, nada de ID ni rol ni password hash. Es un data transfer object
    public string Password { get; set; } = null!;
}
