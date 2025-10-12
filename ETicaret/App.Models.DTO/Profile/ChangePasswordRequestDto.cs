namespace App.Models.DTO.Profile
{
    public class ChangePasswordRequestDto
    {
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
    }
}
