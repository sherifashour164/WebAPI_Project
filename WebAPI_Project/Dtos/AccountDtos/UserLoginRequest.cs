namespace WebAPI_Project.Dtos.AccountDtos
{
    /// <summary>
    /// Request body for logging in.
    /// </summary>
    public record UserLoginRequest(string Email, string Password);
}
