// <copyright file="SurveyViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Builds the views of the rules and of the invitations.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="contacts">The contacts.</param>
public sealed class SurveyViews(IRepository<SurveyTemplate> templates, IRepository<Contact> contacts)
{
    /// <summary>The view of a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The view.</returns>
    public static SurveyTemplateDto Template(SurveyTemplate rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        var scale = SurveyScale.For(rule.SurveyType);
        return new SurveyTemplateDto
        {
            Id = rule.Id,
            Code = rule.Code,
            Name = rule.Name,
            Description = rule.Description,
            SurveyType = rule.SurveyType,
            Scale = new SurveyScaleDto(scale.Min, scale.Max),
            TriggerEvent = rule.TriggerEvent,
            TriggerFilters = rule.TriggerFilters,
            Priority = rule.Priority,
            Channels = rule.Channels,
            DelayHours = rule.DelayHours,
            CooldownDays = rule.CooldownDays,
            DetractorThreshold = rule.DetractorThreshold,
            EffectiveDetractorThreshold = rule.EffectiveDetractorThreshold,
            SlaHours = rule.SlaHours,
            AllowVoiceComment = rule.AllowVoiceComment,
            Messages = rule.Messages,
            FollowUpConfig = rule.FollowUpConfig,
            Dimensions = rule.Dimensions,
            IsActive = rule.IsActive,
            CreatedAt = rule.CreatedAt,
            UpdatedAt = rule.UpdatedAt,
        };
    }

    /// <summary>The views of invitations, with the rule and the customer.</summary>
    /// <param name="rows">The invitations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views in the same order.</returns>
    public Task<IReadOnlyList<SurveyDispatchDto>> DispatchesAsync(IReadOnlyList<SurveyDispatch> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return DispatchesCoreAsync(rows, cancellationToken);
    }

    private static SurveyDispatchDto Dispatch(SurveyDispatch row, SurveyTemplate? template, Contact? customer) => new()
    {
        Id = row.Id,
        SurveyTemplateId = row.SurveyTemplateId,
        TemplateCode = template?.Code,
        SurveyType = template?.SurveyType,
        CustomerId = row.CustomerId,
        CustomerName = customer?.DisplayName,
        TriggerEvent = row.TriggerEvent,
        SourceEntityType = row.SourceEntityType,
        SourceEntityId = row.SourceEntityId,
        Channel = row.Channel,
        Locale = row.Locale,
        Status = row.Status,
        ThrottleReason = row.ThrottleReason,
        ScheduledFor = row.ScheduledFor,
        SentAt = row.SentAt,
        RespondedAt = row.RespondedAt,
        Metadata = row.Metadata,
        CreatedAt = row.CreatedAt,
    };

    private async Task<IReadOnlyList<SurveyDispatchDto>> DispatchesCoreAsync(IReadOnlyList<SurveyDispatch> rows, CancellationToken cancellationToken)
    {
        var templateIds = rows.Select(r => r.SurveyTemplateId).Distinct().ToList();
        var customerIds = rows.Select(r => r.CustomerId).Distinct().ToList();
        var rules = (await templates.ListAsync(t => templateIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var customers = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return [.. rows.Select(r => Dispatch(r, rules.GetValueOrDefault(r.SurveyTemplateId), customers.GetValueOrDefault(r.CustomerId)))];
    }
}
