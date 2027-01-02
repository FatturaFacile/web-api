// <copyright file="SaveCrmAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Handles <see cref="SaveCrmAccountCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="links">The links.</param>
/// <param name="parties">The parties.</param>
/// <param name="references">The references.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="automation">The automation triggers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmAccountCommandHandler(
    IRepository<CrmAccount> accounts,
    IRepository<Contact> contacts,
    IRepository<CrmPartyLink> links,
    CrmPartyResolver parties,
    CrmReferences references,
    CrmAccountPresenter presenter,
    CrmAutomationEnroller automation,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmAccountCommand, CrmAccountDto>
{
    /// <inheritdoc/>
    public Task<CrmAccountDto> Handle(SaveCrmAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CrmAccount account, SaveCrmAccountCommand command)
    {
        account.Tier = command.Tier.Value ?? account.Tier;
        account.Status = command.Status.Value ?? account.Status;
        account.Industry = command.Industry.Or(account.Industry);
        account.Website = command.Website.Or(account.Website);
        account.AnnualRevenue = command.AnnualRevenue.Or(account.AnnualRevenue);
        account.EmployeeCount = command.EmployeeCount.Or(account.EmployeeCount);
        account.Tags = command.Tags.HasValue ? CrmText.Tags(command.Tags.Value) : account.Tags;
        account.OwnerUserId = command.OwnerUserId.Value ?? account.OwnerUserId;
    }

    private static bool SyncMasterData(Contact contact, SaveCrmAccountCommand command)
    {
        var changed = false;
        if (command.Country.Value is { } country)
        {
            contact.ChangeCountry(country.ToUpperInvariant());
            changed = true;
        }

        if (command.Name.Value is { } name)
        {
            contact.SetLegalProfile(contact.LegalType, name, contact.FirstName, contact.LastName);
            changed = true;
        }

        if (command.Email.HasValue || command.Phone.HasValue)
        {
            contact.SetChannels(command.Email.Or(contact.Email), command.Phone.Or(contact.Phone));
            changed = true;
        }

        if (command.VatNumber.HasValue || command.FiscalCode.HasValue)
        {
            contact.SetFiscalIdentifiers(command.VatNumber.Or(contact.VatNumber), command.FiscalCode.Or(contact.FiscalCode), contact.UidNumber, contact.EoriNumber);
            changed = true;
        }

        if (command.SdiCode.HasValue || command.Pec.HasValue)
        {
            contact.SetInvoicing(command.SdiCode.Or(contact.SdiCode), command.Pec.Or(contact.Pec), contact.DefaultIncoterm);
            changed = true;
        }

        return changed;
    }

    private async Task<(Contact Contact, bool Created)> ResolveContactAsync(SaveCrmAccountCommand command, CancellationToken cancellationToken)
    {
        if (command.ContactId.Value is { } id)
        {
            var chosen = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CrmReferences.Unknown("contact_id");
            return (chosen, false);
        }

        var found = await parties.FindUniqueAsync(command.VatNumber.Value, command.FiscalCode.Value, command.Email.Value, cancellationToken).ConfigureAwait(false);
        if (found is not null)
        {
            return (found, false);
        }

        var contact = await parties.CreateAsync(command.Country.Value, command.Name.Value, firstName: null, lastName: null, cancellationToken).ConfigureAwait(false);
        _ = SyncMasterData(contact, command);
        return (contact, true);
    }

    private async Task<CrmAccountDto> HandleCoreAsync(SaveCrmAccountCommand request, CancellationToken cancellationToken)
    {
        await references.EnsureContactAsync(request.ContactId.Value, "contact_id", cancellationToken).ConfigureAwait(false);
        await references.EnsureMemberAsync(request.OwnerUserId.Value, "owner_user_id", cancellationToken).ConfigureAwait(false);
        await references.EnsureAccountAsync(request.ParentAccountId.Value, "parent_account_id", cancellationToken).ConfigureAwait(false);
        CrmAccount account;
        Contact? contact = null;
        var createdContact = false;
        if (request.Id is { } id)
        {
            account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CrmAccount), id);
            accounts.Update(account);
            if (request.ContactId.Value is { } contactId)
            {
                account.ContactId = contactId;
                foreach (var link in await links.ListAsync(l => l.AccountId == account.Id && l.Outcome == CrmPartyLinkOutcomes.Ambiguous, cancellationToken).ConfigureAwait(false))
                {
                    link.Outcome = CrmPartyLinkOutcomes.Resolved;
                    link.ContactId = contactId;
                    links.Update(link);
                }
            }

            if (account.ParentAccountId != account.Id && request.ParentAccountId.HasValue)
            {
                account.ParentAccountId = request.ParentAccountId.Value == account.Id ? null : request.ParentAccountId.Value;
            }

            if (account.ContactId is { } linked)
            {
                contact = await contacts.GetByIdAsync(linked, cancellationToken).ConfigureAwait(false);
            }

            if (contact is not null && SyncMasterData(contact, request))
            {
                contacts.Update(contact);
            }

            account.Name = contact?.CompanyName ?? request.Name.Value ?? account.Name;
        }
        else
        {
            (contact, createdContact) = await ResolveContactAsync(request, cancellationToken).ConfigureAwait(false);
            account = new CrmAccount
            {
                AccountNumber = "ACC-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                ContactId = contact.Id,
                ParentAccountId = request.ParentAccountId.Value,
                Name = request.Name.Value ?? contact.CompanyName ?? $"{contact.FirstName} {contact.LastName}".Trim(),
                OwnerUserId = references.ActorId,
            };
            await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        }

        Apply(account, request);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (createdContact)
        {
            _ = await automation.EnrollFromTriggerAsync(CrmAutomationTriggers.ContactCreated, contact!.Id, leadId: null, cancellationToken).ConfigureAwait(false);
        }

        return (await presenter.PresentAsync([account], cancellationToken).ConfigureAwait(false))[0];
    }
}
