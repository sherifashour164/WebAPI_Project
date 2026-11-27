namespace WebAPI_Project.Dtos.AccountDtos
{
    /// <summary>
    /// Request body for registering a new user.
    /// </summary>
    public record UserRegisterRequest(string Email, string Password);
}
