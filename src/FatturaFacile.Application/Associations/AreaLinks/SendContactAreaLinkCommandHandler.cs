// <copyright file="SendContactAreaLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.AreaLinks;

/// <summary>Handles <see cref="SendContactAreaLinkCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="sender">The area links.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendContactAreaLinkCommandHandler(IRepository<Contact> contacts, AssociationAreaLinkSender sender, IUnitOfWork unitOfWork) : IRequestHandler<SendContactAreaLinkCommand>
{
    /// <inheritdoc/>
    public Task Handle(SendContactAreaLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(SendContactAreaLinkCommand request, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(request.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Contact not found.");
        await sender.SendToContactAsync(contact, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
