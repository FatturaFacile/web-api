// <copyright file="GrantCreditOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Validates <see cref="GrantCreditOverrideCommand"/> with the rules of Laravel "GrantCreditOverrideRequest".
/// </summary>
public sealed class GrantCreditOverrideCommandValidator : OptionalFieldValidator<GrantCreditOverrideCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GrantCreditOverrideCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public GrantCreditOverrideCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        RequiredChoice(c => c.Scope, "scope", CreditWireValues.OverrideScopes, _ => true);
        RequiredText(
            c => c.Reason,
            "reason",
            CreditWireValues.NoteMaxLength,
            _ => true);
        _ = RuleFor(c => c.Reason.Value)
            .Must(reason => reason!.Length >= CreditWireValues.OverrideReasonMinLength)
            .WithMessage("The reason field must be at least 5 characters.")
            .When(c => !string.IsNullOrWhiteSpace(c.Reason.Value))
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.ExpiresAt.Value)
            .Must(expiresAt => expiresAt > clock.UtcNow)
            .WithMessage("The expires at field must be a date after now.")
            .When(c => c.ExpiresAt.Value is not null)
            .OverridePropertyName("expires_at");
    }
}
