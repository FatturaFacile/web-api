// <copyright file="SaveCrmLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="SaveCrmLeadCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="sources">The sources.</param>
/// <param name="references">The references.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="events">The events.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="settings">The lead settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="automation">The automation triggers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmLeadCommandHandler(
    IRepository<CrmLead> leads,
    IRepository<CrmLeadSource> sources,
    CrmReferences references,
    CrmLeadPresenter presenter,
    IDomainEventCollector events,
    CrmLeadScorer scorer,
    CrmLeadSettingsStore settings,
    IDateTimeProvider clock,
    IRepository<CrmCampaign> campaigns,
    CrmAutomationEnroller automation,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmLeadCommand, CrmLeadDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadDto> Handle(SaveCrmLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Channel(string? code) => code switch
    {
        null => "manual",
        "web" or "referral" or "campaign" or "manual" => code,
        _ => "other",
    };

    private static string? Identifier(string? value) => value is null ? null : Contact.NormalizeIdentifier(value);

    private static void Apply(CrmLead lead, SaveCrmLeadCommand command)
    {
        lead.FirstName = command.FirstName.Or(lead.FirstName);
        lead.LastName = command.LastName.Or(lead.LastName);
        lead.CompanyName = command.CompanyName.Or(lead.CompanyName);
        lead.Title = command.Title.Or(lead.Title);
        lead.Email = command.Email.HasValue ? command.Email.Value?.ToLowerInvariant() : lead.Email;
        lead.Phone = command.Phone.Or(lead.Phone);
        lead.Website = command.Website.Or(lead.Website);
        lead.Country = command.Country.Value?.ToUpperInvariant() ?? lead.Country;
        lead.Status = command.Id is null ? lead.Status : command.Status.Value ?? lead.Status;
        lead.AssignedUserId = command.AssignedUserId.Or(lead.AssignedUserId) ?? lead.AssignedUserId;
        lead.EstimatedBudget = command.EstimatedBudget.Or(lead.EstimatedBudget);
        lead.Tags = command.Tags.HasValue ? CrmText.Tags(command.Tags.Value) : lead.Tags;
        lead.VatNumber = command.VatNumber.HasValue ? Identifier(command.VatNumber.Value) : lead.VatNumber;
        lead.Industry = command.Industry.Or(lead.Industry);
        lead.Region = command.Region.Or(lead.Region);
        lead.ProductLine = command.ProductLine.Or(lead.ProductLine);
        lead.CompanySize = command.CompanySize.Or(lead.CompanySize);
        lead.EstimatedRevenue = command.EstimatedRevenue.Or(lead.EstimatedRevenue);
    }

    private async Task<CrmLeadDto> HandleCoreAsync(SaveCrmLeadCommand request, CancellationToken cancellationToken)
    {
        await references.EnsureMemberAsync(request.AssignedUserId.Value, "assigned_user_id", cancellationToken).ConfigureAwait(false);
        if (request.CampaignId.Value is { } campaignId && !await campaigns.AnyAsync(c => c.Id == campaignId, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("campaign_id");
        }

        CrmLead lead;
        if (request.Id is { } id)
        {
            lead = await leads.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CrmLead), id);
            leads.Update(lead);
        }
        else
        {
            lead = new CrmLead { AssignedUserId = request.AssignedUserId.Value ?? references.ActorId };
            lead.AssignedAt = lead.AssignedUserId is null ? null : clock.UtcNow;
            await leads.AddAsync(lead, cancellationToken).ConfigureAwait(false);
        }

        var assignee = lead.AssignedUserId;
        Apply(lead, request);
        lead.CampaignId = request.CampaignId.HasValue ? request.CampaignId.Value : lead.CampaignId;
        if (request.Id is not null && lead.AssignedUserId != assignee)
        {
            lead.AssignedAt = clock.UtcNow;
        }

        string? sourceCode = null;
        if (request.LeadSourceCode.HasValue)
        {
            var code = request.LeadSourceCode.Value;
            var source = (await sources.ListAsync(s => s.Code == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            lead.LeadSourceId = source?.Id;
            sourceCode = source?.Code;
        }

        CrmLeadNormalizer.Stamp(lead);
        _ = await scorer.ApplyAsync(lead, cancellationToken).ConfigureAwait(false);
        if (request.Id is null)
        {
            var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
            if (lead.Score >= setting.AutoQualifyThreshold && string.Equals(lead.Status, CrmLeadStatuses.New, StringComparison.Ordinal))
            {
                lead.Status = CrmLeadStatuses.Qualified;
            }

            var person = $"{lead.FirstName} {lead.LastName}".Trim();
            events.Collect(new CrmLeadCreated
            {
                AggregateId = lead.Id,
                TenantId = references.TenantId,
                CompanyName = lead.CompanyName ?? (person.Length > 0 ? person : lead.Email ?? "-"),
                Source = Channel(sourceCode),
                ContactEmail = lead.Email,
            });
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (request.Id is null)
        {
            _ = await automation.EnrollFromTriggerAsync(CrmAutomationTriggers.LeadCreated, contactId: null, lead.Id, cancellationToken).ConfigureAwait(false);
        }

        return (await presenter.PresentAsync([lead], cancellationToken).ConfigureAwait(false))[0];
    }
}
