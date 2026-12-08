using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Exceptions;
using CodeInvention.CuriosityLab.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Users
{
    public class Update
    {
        public record ContactCommand(int? contactId, int contactTypeId, string value);
        public record AddressCommand(int? addressId, string city, string street, string postalCode);
        public record Command(int id, string name, int? age, List<ContactCommand> contacts, List<AddressCommand> addresses) : IRequest
        {
            public IEnumerable<Contact> ToNewContacts() =>
                contacts.Where(c => c.contactId == null).Select(c => new Contact
                {
                    UserId = id,
                    ContactTypeId = c.contactTypeId,
                    Value = c.value.Trim().ToLower(),
                    CreatedAt = DateTime.UtcNow
                });

            public IEnumerable<Address> ToNewAddresses() =>
                addresses.Where(a => a.addressId == null).Select(a => new Address
                {
                    UserId = id,
                    City = a.city,
                    Street = a.street,
                    PostalCode = a.postalCode,
                    CreatedAt = DateTime.UtcNow
                });
        }
        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly IApplicationDbContext _context;
            private readonly ICurrentUserService _currentUser;

            public CommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
            {
                _context = context ?? throw new ArgumentNullException(nameof(context));
                _currentUser = currentUser;
            }

            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                if (!_currentUser.IsAdmin && _currentUser.UserId != request.id)
                {
                    throw new ForbiddenAccessException("You are not authorized to update this user's information.");
                }

                var user = await _context.Users.FirstOrDefaultAsync(user => user.Id == request.id, cancellationToken);

                if (user == null)
                {
                    throw new ArgumentException("User doesn't exists.", nameof(user));
                }

                var contactIds = request.contacts.Where(c => c.contactId != null).Select(c => c.contactId).ToList();
                var currentContacts = await _context.Contacts
                    .Where(c => c.UserId == user.Id && contactIds.Contains(c.Id))
                    .ToListAsync(cancellationToken);

                foreach (var sent in request.contacts.Where(c => c.contactId != null))
                {
                    var current = currentContacts.FirstOrDefault(c => c.Id == sent.contactId);
                    if (current == null)
                        continue;

                    current.ContactTypeId = sent.contactTypeId;
                    current.Value = sent.value;
                    current.UpdatedAt = DateTime.UtcNow;
                }

                _context.Contacts.AddRange(request.ToNewContacts());

                var addressIds = request.addresses.Where(a => a.addressId != null).Select(a => a.addressId).ToList();
                var currentAddresses = await _context.Addresses
                    .Where(a => a.UserId == user.Id && addressIds.Contains(a.Id))
                    .ToListAsync(cancellationToken);

                foreach (var sent in request.addresses.Where(a => a.addressId != null))
                {
                    var current = currentAddresses.FirstOrDefault(a => a.Id == sent.addressId);
                    if (current == null)
                        continue;

                    current.City = sent.city;
                    current.Street = sent.street;
                    current.PostalCode = sent.postalCode;
                    current.UpdatedAt = DateTime.UtcNow;
                }

                _context.Addresses.AddRange(request.ToNewAddresses());

                user.Name = request.name;
                user.Age = request.age;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        public class CommandValidator : AbstractValidator<Command>
        {
            private readonly IApplicationDbContext _context;
            public CommandValidator(IApplicationDbContext context)
            {
                _context = context;
                RuleLevelCascadeMode = CascadeMode.Stop;

                RuleFor(user => user.name)
                    .NotEmpty()
                    .WithMessage("Name is Required");

                //RuleFor(user => user.email)
                //    .NotEmpty()
                //    .WithMessage("Email is Required")
                //    .EmailAddress()
                //    .WithMessage("Email not Valid")
                //    .Must((command, email) =>
                //    {
                //        return !_context.Users.Any(u => u.Id != command.id && u.Email == command.email);
                //    })
                //    .WithMessage("This email is used for another account");
            }
        }
    }
}
