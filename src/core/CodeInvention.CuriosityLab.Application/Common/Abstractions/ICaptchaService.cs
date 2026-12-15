namespace CodeInvention.CuriosityLab.Application.Common.Abstractions
{
    public interface ICaptchaService
    {
        Task<bool> VerifyAsync(string token, CancellationToken cancellationToken = default);
    }
}
