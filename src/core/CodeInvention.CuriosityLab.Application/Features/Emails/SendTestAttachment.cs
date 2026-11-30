using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Models;
using MediatR;

namespace CodeInvention.CuriosityLab.Application.Features.Emails
{
    public class SendTestAttachment
    {
        public record Command(string recipient, string fileName, string contentType, byte[] file) : IRequest;

        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly IEmailService _emailService;

            public CommandHandler(IEmailService emailService)
            {
                _emailService = emailService;
            }

            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                var attachment = new FileResponseModel
                {
                    FileName = request.fileName,
                    OriginalFileName = request.fileName,
                    ContentType = request.contentType,
                    File = request.file
                };

                await _emailService.SendWithAttachments(
                    new List<string> { request.recipient },
                    "Test attachment",
                    "This is a test email with an attachment.",
                    new List<FileResponseModel> { attachment },
                    cancellationToken);
            }
        }
    }
}