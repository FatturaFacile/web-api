// <copyright file="AddChildcareReferencePersonCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="AddChildcareReferencePersonCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="persons">The reference persons.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="protector">The field protection.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddChildcareReferencePersonCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareReferencePerson> persons,
    IRepository<Contact> contacts,
    ISecretProtector protector,
    ChildcareChildPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddChildcareReferencePersonCommand, ChildcareReferencePersonDto>
{
    /// <inheritdoc/>
    public Task<ChildcareReferencePersonDto> Handle(AddChildcareReferencePersonCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareReferencePersonDto> HandleCoreAsync(AddChildcareReferencePersonCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        if (request.PortalContactId is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.UnknownReference("portal_contact_id");
        }

        var person = new ChildcareReferencePerson
        {
            ChildId = request.ChildId,
            FullNameProtected = protector.Protect(request.FullName!.Trim()),
            PhoneProtected = string.IsNullOrWhiteSpace(request.Phone) ? null : protector.Protect(request.Phone.Trim()),
            EmailProtected = string.IsNullOrWhiteSpace(request.Email) ? null : protector.Protect(request.Email.Trim()),
            Relationship = request.Relationship!,
            IsGuardian = request.IsGuardian!.Value,
            CanPickUp = request.CanPickUp!.Value,
            PortalContactId = request.PortalContactId,
        };
        await persons.AddAsync(person, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(person);
    }
}
