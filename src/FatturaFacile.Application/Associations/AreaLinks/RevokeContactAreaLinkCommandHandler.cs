// <copyright file="RevokeContactAreaLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.AreaLinks;

/// <summary>Handles <see cref="RevokeContactAreaLinkCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="sender">The area links.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeContactAreaLinkCommandHandler(IRepository<Contact> contacts, AssociationAreaLinkSender sender, IUnitOfWork unitOfWork) : IRequestHandler<RevokeContactAreaLinkCommand>
{
    /// <inheritdoc/>
    public Task Handle(RevokeContactAreaLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RevokeContactAreaLinkCommand request, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(request.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Contact not found.");
        await sender.RevokeAsync(contact.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
