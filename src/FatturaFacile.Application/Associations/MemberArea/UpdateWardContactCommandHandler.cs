// <copyright file="UpdateWardContactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="UpdateWardContactCommand"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The contact address repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWardContactCommandHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWardContactCommand, UpdateAreaContactResultDto>
{
    /// <inheritdoc/>
    public Task<UpdateAreaContactResultDto> Handle(UpdateWardContactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UpdateAreaContactResultDto> HandleCoreAsync(UpdateWardContactCommand request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: true, cancellationToken).ConfigureAwait(false);
        var member = access.Subject(request.MemberId);
        if (!access.IsGuardianOf(member.Id))
        {
            throw AssociationErrors.NotFound("Member not found.");
        }

        var contact = access.WardContacts.GetValueOrDefault(member.Id)
            ?? await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Contact not found.");

        return await AreaContactUpdater.UpdateAsync(
            contact,
            new AreaContactPatch(request.Email, request.HasEmail, request.Phone, request.HasPhone, request.Address),
            contacts,
            addresses,
            unitOfWork,
            cancellationToken).ConfigureAwait(false);
    }
}
