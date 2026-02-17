using TaskMaster.Domain.Enums;

namespace TaskMaster.Contracts.Users
{
    public class AdminUpdateUserDto
    {
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
    }

}
