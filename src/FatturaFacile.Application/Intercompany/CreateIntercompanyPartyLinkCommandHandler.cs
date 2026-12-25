// <copyright file="CreateIntercompanyPartyLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="CreateIntercompanyPartyLinkCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="links">The party links.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenantScope">The switch to the books of an entity.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The presenter.</param>
public sealed class CreateIntercompanyPartyLinkCommandHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyPartyLink> links,
    IRepository<Contact> contacts,
    MemberTenantScope tenantScope,
    IUnitOfWork unitOfWork,
    IntercompanyPresenter presenter)
    : IRequestHandler<CreateIntercompanyPartyLinkCommand, IntercompanyPartyLinkDto>
{
    /// <inheritdoc />
    public Task<IntercompanyPartyLinkDto> Handle(CreateIntercompanyPartyLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyPartyLinkDto> HandleCoreAsync(CreateIntercompanyPartyLinkCommand request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var entity = request.EntityTenantId!.Value;
        var counterparty = request.CounterpartyTenantId!.Value;
        var contact = request.ContactId!.Value;
        var role = request.Role!;
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        if (!entities.Contains(entity) || !entities.Contains(counterparty))
        {
            throw IntercompanyErrors.EntityNotInGroup();
        }

        // A contact of other books would let a mirror point at a record the entity does not own.
        if (!await tenantScope.RunAsAsync(entity, () => contacts.AnyAsync(c => c.Id == contact, cancellationToken)).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("contact_id", "The selected contact id is invalid.");
        }

        if (await links.AnyAsync(p => p.GroupId == group.Id && p.EntityTenantId == entity && p.CounterpartyTenantId == counterparty && p.Role == role, cancellationToken).ConfigureAwait(false))
        {
            throw IntercompanyErrors.PartyLinkExists();
        }

        var link = new IntercompanyPartyLink { GroupId = group.Id, EntityTenantId = entity, CounterpartyTenantId = counterparty, ContactId = contact, Role = role };
        link.AssignTenant(group.TenantId);
        await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PartyLinksAsync([link], cancellationToken).ConfigureAwait(false))[0];
    }
}
