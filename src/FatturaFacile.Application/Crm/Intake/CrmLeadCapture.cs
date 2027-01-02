// <copyright file="CrmLeadCapture.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Turns a public delivery into a lead of the active company: deduplicates, scores, routes and announces it.</summary>
/// <param name="leads">The leads.</param>
/// <param name="memberships">The members of the company.</param>
/// <param name="settings">The settings.</param>
/// <param name="deduplicator">The deduplicator.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="router">The router.</param>
/// <param name="recorder">The behaviour recorder.</param>
/// <param name="audit">The audit.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="events">The domain events.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="automation">The automation triggers.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the capture.")]
public sealed class CrmLeadCapture(
    IRepository<CrmLead> leads,
    IRepository<TenantMembership> memberships,
    CrmLeadSettingsStore settings,
    CrmLeadDeduplicator deduplicator,
    CrmLeadScorer scorer,
    CrmLeadRouter router,
    CrmLeadEventRecorder recorder,
    CrmLeadAudit audit,
    CrmLeadNotifier notifier,
    IDomainEventCollector events,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    CrmAutomationEnroller automation,
    IUnitOfWork unitOfWork)
{
    /// <summary>Captures a lead.</summary>
    /// <param name="intake">The delivery.</param>
    /// <param name="sourceId">The source.</param>
    /// <param name="strategy">"merge", "notify", "create", or null for the setting of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    /// <exception cref="FieldRuleViolationException">The delivery identifies nobody.</exception>
    public Task<CrmCaptureOutcome> CaptureAsync(CrmIntakeLead intake, Guid? sourceId, string? strategy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(intake);
        return CaptureAsyncCoreAsync(intake, sourceId, strategy, cancellationToken);
    }

    private static void CountBehaviour(CrmLead lead, string? type)
    {
        lead.EmailOpens += string.Equals(type, "email_open", StringComparison.Ordinal) ? 1 : 0;
        lead.CatalogDownloads += string.Equals(type, "catalog_download", StringComparison.Ordinal) ? 1 : 0;
        lead.SiteVisits += string.Equals(type, "site_visit", StringComparison.Ordinal) ? 1 : 0;
    }

    private async Task<CrmCaptureOutcome> EnrichAsync(
        CrmLead target,
        CrmIntakeLead intake,
        string matchType,
        IReadOnlyList<CrmDuplicateMatch> matches,
        CancellationToken cancellationToken)
    {
        var key = intake.ExternalId is null ? null : $"intake:{target.LeadSourceId}:{intake.ExternalId}";
        var filled = CrmLeadMerger.Fill(target, intake.Lead);
        CrmLeadNormalizer.Stamp(target);
        var metadata = System.Text.Json.JsonSerializer.SerializeToElement(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["source"] = intake.Lead.LeadSourceId?.ToString(),
            ["merged"] = true,
            ["match_type"] = matchType,
            ["filled_fields"] = filled,
        });
        var (_, created) = await recorder.RecordAsync(target, CrmLeadEventTypes.FormSubmitted, clock.UtcNow, metadata, key is { Length: > 191 } ? key[..191] : key, cancellationToken).ConfigureAwait(false);
        if (created && intake.EventType is not null)
        {
            CountBehaviour(target, intake.EventType);
            _ = await scorer.ApplyAsync(target, cancellationToken).ConfigureAwait(false);
            leads.Update(target);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new CrmCaptureOutcome(target, created ? "merged" : "duplicate_ignored", matches);
    }

    private async Task NotifyDuplicateAsync(CrmLead lead, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        var recipients = lead.AssignedUserId is { } assignee
            ? [assignee]
            : (await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null && (m.Role == TenantRoles.Owner || m.Role == TenantRoles.Admin), cancellationToken).ConfigureAwait(false))
                .Select(m => m.UserId).Take(20).ToList();
        foreach (var user in recipients)
        {
            await notifier.DuplicateAsync(user, lead, cancellationToken).ConfigureAwait(false);
        }
    }

    private void Announce(CrmLead lead)
    {
        var person = $"{lead.FirstName} {lead.LastName}".Trim();
        events.Collect(new CrmLeadCreated
        {
            AggregateId = lead.Id,
            TenantId = tenants.TenantId!.Value,
            CompanyName = lead.CompanyName ?? (person.Length > 0 ? person : lead.Email ?? "-"),
            Source = "web",
            ContactEmail = lead.Email,
        });
    }

    private async Task<CrmCaptureOutcome> CaptureAsyncCoreAsync(CrmIntakeLead intake, Guid? sourceId, string? strategy, CancellationToken cancellationToken)
    {
        var lead = intake.Lead;
        if (lead.Email is null && lead.Phone is null && lead.CompanyName is null)
        {
            throw new FieldRuleViolationException("crm_webhook_contact", "email", "An email address, a phone number or a company is required.");
        }

        var external = intake.ExternalId;
        if (external is not null
            && (await leads.ListAsync(l => l.LeadSourceId == sourceId && l.ExternalId == external, cancellationToken).ConfigureAwait(false)).FirstOrDefault() is { } known)
        {
            return new CrmCaptureOutcome(known, "duplicate_ignored", []);
        }

        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        lead.LeadSourceId = sourceId;
        lead.ExternalId = external;
        lead.Country = string.IsNullOrEmpty(lead.Country) ? setting.DefaultCountry : lead.Country;
        CrmLeadNormalizer.Stamp(lead);
        var matches = string.Equals(strategy, "create", StringComparison.Ordinal)
            ? []
            : await deduplicator.FindAsync(lead, cancellationToken).ConfigureAwait(false);
        var merge = strategy is null ? string.Equals(setting.DedupMode, "auto_merge", StringComparison.Ordinal) : string.Equals(strategy, "merge", StringComparison.Ordinal);
        var exact = matches.FirstOrDefault(m => string.Equals(m.RecordType, "lead", StringComparison.Ordinal) && m.Confidence >= 1m);
        if (merge && exact is not null && await leads.GetByIdAsync(exact.RecordId, cancellationToken).ConfigureAwait(false) is { } target)
        {
            return await EnrichAsync(target, intake, exact.MatchType, matches, cancellationToken).ConfigureAwait(false);
        }

        CountBehaviour(lead, intake.EventType);
        await leads.AddAsync(lead, cancellationToken).ConfigureAwait(false);
        _ = await scorer.ApplyAsync(lead, cancellationToken).ConfigureAwait(false);
        if (lead.Score >= setting.AutoQualifyThreshold)
        {
            lead.Status = CrmLeadStatuses.Qualified;
        }

        await deduplicator.RecordAsync(lead, matches, cancellationToken).ConfigureAwait(false);
        _ = await router.RouteAsync(lead, cancellationToken).ConfigureAwait(false);
        Announce(lead);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await automation.EnrollFromTriggerAsync(CrmAutomationTriggers.LeadCreated, contactId: null, lead.Id, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["lead_source_id"] = sourceId?.ToString(), ["score"] = lead.Score };
        await audit.RecordAsync("LEAD_CREATED", nameof(CrmLead), lead.Id, details, cancellationToken).ConfigureAwait(false);
        if (lead.AssignedUserId is { } assignee)
        {
            await notifier.AssignedAsync(assignee, lead, cancellationToken).ConfigureAwait(false);
        }

        if (matches.Count > 0)
        {
            await NotifyDuplicateAsync(lead, cancellationToken).ConfigureAwait(false);
        }

        return new CrmCaptureOutcome(lead, "created", matches);
    }
}
