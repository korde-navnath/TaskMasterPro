using TaskMaster.Domain.Enums;

namespace TaskMaster.Business.Interfaces
{
    public interface ICurrentUserService
    {
        int UserId { get; }
        UserRole Role { get; }
    }
}
