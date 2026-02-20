namespace Effica.Api.DTOs
{
    public class ChangePasswordDto
    {
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? Actual { get; set; }
        public string? Nueva { get; set; }
    }
}