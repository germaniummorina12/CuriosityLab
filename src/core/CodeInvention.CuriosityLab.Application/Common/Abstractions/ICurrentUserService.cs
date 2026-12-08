namespace CodeInvention.CuriosityLab.Application.Common.Abstractions
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        bool IsAdmin { get; }
    }
}
