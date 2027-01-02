// <copyright file="ConvertCrmLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Accounts;
using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Application.Crm.Pipelines;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="ConvertCrmLeadCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="roles">The roles.</param>
/// <param name="stages">The stages.</param>
/// <param name="setup">The setup.</param>
/// <param name="parties">The parties.</param>
/// <param name="references">The references.</param>
/// <param name="factory">The factory.</param>
/// <param name="accountPresenter">The account presenter.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="consents">The consent register.</param>
/// <param name="members">The campaign members.</param>
/// <param name="automation">The automation triggers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertCrmLeadCommandHandler(
    IRepository<CrmLead> leads,
    IRepository<CrmAccount> accounts,
    IRepository<Contact> contacts,
    IRepository<CrmContactRole> roles,
    IRepository<CrmPipelineStage> stages,
    CrmPipelineSetup setup,
    CrmPartyResolver parties,
    CrmReferences references,
    CrmOpportunityFactory factory,
    CrmAccountPresenter accountPresenter,
    CrmOpportunityPresenter presenter,
    IDateTimeProvider clock,
    CrmConsentService consents,
    IRepository<CrmCampaignMember> members,
    CrmAutomationEnroller automation,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConvertCrmLeadCommand, CrmConversionDto>
{
    /// <inheritdoc/>
    public Task<CrmConversionDto> Handle(ConvertCrmLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<(Contact Contact, bool Linked)> ResolveContactAsync(ConvertCrmLeadCommand command, CrmLead lead, CancellationToken cancellationToken)
    {
        var contact = command.ExistingContactId is { } id
            ? await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CrmReferences.Unknown("existing_contact_id")
            : await parties.FindUniqueAsync(lead.VatNumber, fiscalCode: null, lead.Email, cancellationToken).ConfigureAwait(false);
        var linked = contact is not null;
        contact ??= await parties.CreateAsync(lead.Country, lead.CompanyName, lead.FirstName, lead.LastName, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrEmpty(contact.VatNumber) && lead.VatNumber is not null)
        {
            contact.SetFiscalIdentifiers(lead.VatNumber, contact.FiscalCode, contact.UidNumber, contact.EoriNumber);
        }

        if (string.IsNullOrEmpty(contact.Email) || string.IsNullOrEmpty(contact.Phone))
        {
            contact.SetChannels(
                string.IsNullOrEmpty(contact.Email) ? lead.Email : contact.Email,
                string.IsNullOrEmpty(contact.Phone) ? lead.Phone : contact.Phone);
        }

        if (linked)
        {
            contacts.Update(contact);
        }

        return (contact, linked);
    }

    private async Task<CrmAccount> ResolveAccountAsync(
        ConvertCrmLeadCommand command,
        CrmLead lead,
        Contact contact,
        string person,
        Guid? owner,
        CancellationToken cancellationToken)
    {
        CrmAccount? account = null;
        if (command.ExistingAccountId is { } id)
        {
            account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CrmReferences.Unknown("existing_account_id");
        }
        else if (string.IsNullOrWhiteSpace(command.NewAccountName))
        {
            var contactId = contact.Id;
            var found = await accounts.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false);
            account = found.Count > 0 ? await accounts.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) : null;
        }

        if (account is null)
        {
            var name = command.NewAccountName ?? lead.CompanyName ?? person;
            account = new CrmAccount
            {
                AccountNumber = "ACC-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                ContactId = contact.Id,
                Name = name.Length > 0 ? name : lead.Email ?? "-",
                Tier = command.AccountTier ?? CrmAccountTiers.Standard,
                Industry = lead.Industry,
                EmployeeCount = lead.CompanySize,
                AnnualRevenue = lead.EstimatedRevenue ?? lead.EstimatedBudget,
                Website = lead.Website,
                OwnerUserId = owner,
            };
            await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            account.ContactId ??= contact.Id;
        }

        return account;
    }

    private async Task<CrmPipelineStage> FirstStageAsync(Guid pipelineId, CancellationToken cancellationToken)
    {
        var own = await stages.ListAsync(s => s.Code == "discovery", cancellationToken).ConfigureAwait(false);
        if (own.Count > 0)
        {
            return own[0];
        }

        var stage = new CrmPipelineStage
        {
            PipelineId = pipelineId,
            Code = "discovery",
            Name = "Discovery",
            Sequence = 10,
            DefaultProbability = 20m,
        };
        await stages.AddAsync(stage, cancellationToken).ConfigureAwait(false);
        return stage;
    }

    private async Task<CrmConversionDto> HandleCoreAsync(ConvertCrmLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        if (string.Equals(lead.Status, CrmLeadStatuses.Converted, StringComparison.Ordinal))
        {
            throw new ConflictException("crm_lead_converted", "The lead has already been converted.");
        }

        await references.EnsureMemberAsync(request.OwnerUserId, "owner_user_id", cancellationToken).ConfigureAwait(false);
        var pipeline = await setup.EnsureDefaultAsync(cancellationToken).ConfigureAwait(false);
        var owner = request.OwnerUserId ?? lead.AssignedUserId ?? references.ActorId;
        var person = $"{lead.FirstName} {lead.LastName}".Trim();
        var (contact, linked) = await ResolveContactAsync(request, lead, cancellationToken).ConfigureAwait(false);
        var account = await ResolveAccountAsync(request, lead, contact, person, owner, cancellationToken).ConfigureAwait(false);

        var accountId = account.Id;
        var contactId = contact.Id;
        if (!await roles.AnyAsync(r => r.AccountId == accountId && r.ContactId == contactId, cancellationToken).ConfigureAwait(false))
        {
            await roles.AddAsync(
                new CrmContactRole { AccountId = accountId, ContactId = contactId, Role = request.ContactRole ?? CrmContactRoles.DecisionMaker, IsPrimary = true },
                cancellationToken).ConfigureAwait(false);
        }

        CrmOpportunity? deal = null;
        if (request.CreateOpportunity ?? true)
        {
            deal = new CrmOpportunity
            {
                AccountId = accountId,
                ContactId = contactId,
                LeadId = lead.Id,
                OwnerUserId = owner,
                Name = string.IsNullOrWhiteSpace(request.OpportunityName) ? "Deal: " + account.Name : request.OpportunityName,
                Amount = request.OpportunityAmount ?? lead.EstimatedBudget ?? 10000m,
                Currency = "EUR",
                ForecastCategory = CrmForecastCategories.Pipeline,
                ExpectedCloseDate = request.ExpectedCloseDate ?? DateOnly.FromDateTime(clock.UtcNow).AddDays(30),
            };
            var stage = await FirstStageAsync(pipeline.Id, cancellationToken).ConfigureAwait(false);
            await factory.AddAsync(deal, stage, cancellationToken).ConfigureAwait(false);
        }

        lead.Status = CrmLeadStatuses.Converted;
        lead.ConvertedAt = clock.UtcNow;
        lead.ConvertedContactId = contactId;
        lead.ConvertedAccountId = accountId;
        lead.ConvertedOpportunityId = deal?.Id;
        leads.Update(lead);
        var leadId = lead.Id;
        foreach (var member in await members.ListAsync(m => m.LeadId == leadId, cancellationToken).ConfigureAwait(false))
        {
            member.Status = CrmCampaignMemberStatuses.Converted;
            members.Update(member);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await consents.CarryOverAsync(fromContactId: null, leadId, contactId, toLeadId: null, "lead_conversion", cancellationToken).ConfigureAwait(false);
        if (!linked)
        {
            _ = await automation.EnrollFromTriggerAsync(CrmAutomationTriggers.ContactCreated, contactId, leadId: null, cancellationToken).ConfigureAwait(false);
        }

        var accountDto = (await accountPresenter.PresentAsync([account], cancellationToken).ConfigureAwait(false))[0];
        return new CrmConversionDto
        {
            Account = accountDto,
            ContactId = contactId,
            Contact = accountDto.Contact,
            ContactLinked = linked,
            Opportunity = deal is null ? null : await presenter.PresentAsync(deal, cancellationToken).ConfigureAwait(false),
        };
    }
}
