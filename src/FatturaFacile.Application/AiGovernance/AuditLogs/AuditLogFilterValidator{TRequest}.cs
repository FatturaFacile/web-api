// <copyright file="AuditLogFilterValidator{TRequest}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The validation rules of the filters of the register, shared by the list and the export. The Laravel register ignores a filter
/// it cannot read; the migrated API reports it.
/// </summary>
/// <typeparam name="TRequest">The validated request.</typeparam>
public abstract class AuditLogFilterValidator<TRequest> : AbstractValidator<TRequest>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AuditLogFilterValidator{TRequest}"/> class.
    /// </summary>
    /// <param name="filter">Reads the filters of the request.</param>
    protected AuditLogFilterValidator(Func<TRequest, AuditLogFilter> filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        _ = RuleFor(r => filter(r).UserId)
            .Must(text => Guid.TryParse(text, out _))
            .WithMessage("The user id field must be a valid UUID.")
            .When(r => !string.IsNullOrWhiteSpace(filter(r).UserId))
            .OverridePropertyName("user_id");
        _ = RuleFor(r => filter(r).RequiresHitl)
            .Must(text => AuditLogFilter.TryParseFlag(text, out _))
            .WithMessage("The requires hitl field must be true or false.")
            .When(r => !string.IsNullOrWhiteSpace(filter(r).RequiresHitl))
            .OverridePropertyName("requires_hitl");
        _ = RuleFor(r => filter(r).From)
            .Must(text => AuditLogFilter.TryParseMoment(text, out _))
            .WithMessage("The from field must be a valid date.")
            .When(r => !string.IsNullOrWhiteSpace(filter(r).From))
            .OverridePropertyName("from");
        _ = RuleFor(r => filter(r).To)
            .Must(text => AuditLogFilter.TryParseMoment(text, out _))
            .WithMessage("The to field must be a valid date.")
            .When(r => !string.IsNullOrWhiteSpace(filter(r).To))
            .OverridePropertyName("to");
        _ = RuleFor(r => filter(r).To)
            .Must((request, to) => !AuditLogFilter.TryParseMoment(filter(request).From, out var from) || !AuditLogFilter.TryParseMoment(to, out var end) || end >= from)
            .WithMessage("The to field must be a date after or equal to from.")
            .When(r => AuditLogFilter.TryParseMoment(filter(r).From, out _) && AuditLogFilter.TryParseMoment(filter(r).To, out _))
            .OverridePropertyName("to");
    }
}
