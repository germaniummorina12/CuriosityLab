using CodeInvention.CuriosityLab.Application.Common.Models;

namespace CodeInvention.CuriosityLab.Application.Common.Abstractions
{
    public interface IEmailService
    {
        Task<EmailSendResultModel> Send(IEnumerable<string> recipients, string subject, string body, CancellationToken cancellationToken = default);
        Task<EmailSendResultModel> SendWithAttachments(IEnumerable<string> recipients, string subject, string body, IEnumerable<FileResponseModel> attachments, CancellationToken cancellationToken = default);
    }
}
