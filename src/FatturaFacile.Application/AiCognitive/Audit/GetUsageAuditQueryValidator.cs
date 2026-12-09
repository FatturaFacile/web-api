// <copyright file="GetUsageAuditQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// Validates <see cref="GetUsageAuditQuery"/> (the rules of the Laravel "AiListRequest": the period is made of dates, the end is not
/// before the start, the event type is short and the verification flag is a boolean).
/// </summary>
public sealed class GetUsageAuditQueryValidator : AbstractValidator<GetUsageAuditQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetUsageAuditQueryValidator"/> class.
    /// </summary>
    public GetUsageAuditQueryValidator()
    {
        _ = RuleFor(q => q.From)
            .Must(text => UsageAuditPeriod.TryParseDay(text, out _))
            .WithMessage("The from field must be a valid date.")
            .When(q => !string.IsNullOrWhiteSpace(q.From))
            .OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .Must(text => UsageAuditPeriod.TryParseDay(text, out _))
            .WithMessage("The to field must be a valid date.")
            .When(q => !string.IsNullOrWhiteSpace(q.To))
            .OverridePropertyName("to");
        _ = RuleFor(q => q.To)
            .Must((query, to) => !UsageAuditPeriod.TryParseDay(to, out var end) || !UsageAuditPeriod.TryParseDay(query.From, out var start) || end >= start)
            .WithMessage("The to field must be a date after or equal to from.")
            .When(q => !string.IsNullOrWhiteSpace(q.To) && !string.IsNullOrWhiteSpace(q.From))
            .OverridePropertyName("to");
        _ = RuleFor(q => q.EventType)
            .MaximumLength(AiAuditTrail.EventTypeMaxLength)
            .WithMessage($"The event type field must not be greater than {AiAuditTrail.EventTypeMaxLength} characters.")
            .OverridePropertyName("event_type");
        _ = RuleFor(q => q.VerifyChain)
            .Must(UsageAuditPeriod.IsFlag)
            .WithMessage("The verify chain field must be true or false.")
            .When(q => !string.IsNullOrWhiteSpace(q.VerifyChain))
            .OverridePropertyName("verify_chain");
    }
}
