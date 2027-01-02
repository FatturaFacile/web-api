// <copyright file="SurveyScheduler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Turns an ERP event into an invitation: picks the first matching rule, applies the fatigue rules and schedules it. Throttled
/// and suppressed invitations are stored too; the same rule never surveys the same source record twice.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="dispatches">The invitations.</param>
/// <param name="optOuts">The opt-outs.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SurveyScheduler(
    IRepository<SurveyTemplate> templates,
    IRepository<SurveyDispatch> dispatches,
    IRepository<SurveyOptOut> optOuts,
    IRepository<Contact> contacts,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Schedules the invitation of an event.</summary>
    /// <param name="context">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitation, or null when no rule matches.</returns>
    public Task<SurveyDispatch?> ScheduleAsync(SurveyTriggerContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return ScheduleCoreAsync(context, cancellationToken);
    }

    private static (string Channel, bool Reachable) ChannelFor(SurveyTemplate template, Contact? contact)
    {
        var channel = template.Channels.Find(c => !string.IsNullOrWhiteSpace(Address(c, contact)));
        if (channel is not null)
        {
            return (channel, true);
        }

        return (template.Channels.Count > 0 ? template.Channels[0] : SurveyVocabulary.Email, false);
    }

    private static string? Address(string channel, Contact? contact) =>
        string.Equals(channel, SurveyVocabulary.Email, StringComparison.Ordinal) ? contact?.Email : contact?.Phone;

    private async Task<SurveyTemplate?> RuleAsync(SurveyTriggerContext context, CancellationToken cancellationToken)
    {
        var rules = await templates.ListAsync(t => t.TriggerEvent == context.TriggerEvent && t.IsActive, cancellationToken).ConfigureAwait(false);
        return rules
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.Code, StringComparer.Ordinal)
            .FirstOrDefault(t => t.TriggerFilters.Accepts(context.Facts));
    }

    private async Task<string?> ThrottleAsync(SurveyTemplate template, Guid customerId, string channel, CancellationToken cancellationToken)
    {
        if (await optOuts.AnyAsync(o => o.CustomerId == customerId && (o.Channel == null || o.Channel == channel), cancellationToken).ConfigureAwait(false))
        {
            return SurveyVocabulary.OptOut;
        }

        if (template.CooldownDays <= 0)
        {
            return null;
        }

        var since = clock.UtcNow.AddDays(-template.CooldownDays);
        var counting = SurveyVocabulary.CountingStatuses.ToList();
        var recent = await dispatches
            .AnyAsync(d => d.CustomerId == customerId && counting.Contains(d.Status) && d.CreatedAt >= since, cancellationToken)
            .ConfigureAwait(false);
        return recent ? SurveyVocabulary.CooldownActive : null;
    }

    private async Task<SurveyDispatch?> ScheduleCoreAsync(SurveyTriggerContext context, CancellationToken cancellationToken)
    {
        var template = await RuleAsync(context, cancellationToken).ConfigureAwait(false);
        if (template is null)
        {
            return null;
        }

        if (context.SourceEntityId is { } source)
        {
            var existing = await dispatches
                .ListAsync(d => d.SurveyTemplateId == template.Id && d.SourceEntityId == source && d.SourceEntityType == context.SourceEntityType, cancellationToken)
                .ConfigureAwait(false);
            if (existing.Count > 0)
            {
                return existing[0];
            }
        }

        var contact = await contacts.GetByIdAsync(context.CustomerId, cancellationToken).ConfigureAwait(false);
        var dispatch = await NewAsync(template, contact, context, cancellationToken).ConfigureAwait(false);
        await dispatches.AddAsync(dispatch, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return dispatch;
    }

    private async Task<SurveyDispatch> NewAsync(SurveyTemplate template, Contact? contact, SurveyTriggerContext context, CancellationToken cancellationToken)
    {
        var (channel, reachable) = ChannelFor(template, contact);
        var reason = reachable
            ? await ThrottleAsync(template, context.CustomerId, channel, cancellationToken).ConfigureAwait(false)
            : SurveyVocabulary.MissingContact;
        var status = reason switch
        {
            null => SurveyVocabulary.Scheduled,
            SurveyVocabulary.CooldownActive => SurveyVocabulary.Throttled,
            _ => SurveyVocabulary.Suppressed,
        };
        var dispatch = new SurveyDispatch
        {
            SurveyTemplateId = template.Id,
            CustomerId = context.CustomerId,
            TriggerEvent = context.TriggerEvent,
            SourceEntityType = context.SourceEntityType,
            SourceEntityId = context.SourceEntityId,
            Channel = channel,
            Locale = SurveyLocales.Normalize(context.Locale ?? SurveyLocales.ForCountry(contact?.Country)),
            DispatchToken = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(24)),
            Status = status,
            ThrottleReason = reason,
            ScheduledFor = clock.UtcNow.AddHours(template.DelayHours),
            Metadata = new SurveyDispatchMetadata
            {
                Dimensions = new SurveyDispatchDimensions
                {
                    DepartmentCode = context.Facts.DepartmentCode ?? template.Dimensions.DepartmentCode,
                    TechnicianId = context.Facts.TechnicianId,
                    ProductLineCode = context.Facts.ProductLineCode ?? template.Dimensions.ProductLineCode,
                    BranchCode = context.Facts.BranchCode ?? template.Dimensions.BranchCode,
                },
                CooldownDays = template.CooldownDays,
                EvaluatedAt = clock.UtcNow,
            },
        };
        dispatch.AssignTenant(tenantProvider.TenantId);
        return dispatch;
    }
}
