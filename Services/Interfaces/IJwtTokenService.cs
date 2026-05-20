namespace GreenCarWash.Services.Interfaces
{
    public interface IJwtTokenService
    {
        /// <summary>
        /// Generates a signed JWT token for a given user id and role (e.g. "Customer", "Washer", "Admin").
        /// </summary>
        string GenerateToken(int userId, string role);
    }
}
