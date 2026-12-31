// <copyright file="IssueGiftCardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.FiscalRetail;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="IssueGiftCardCommand"/>.</summary>
public sealed class IssueGiftCardCommandValidator : AbstractValidator<IssueGiftCardCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IssueGiftCardCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public IssueGiftCardCommandValidator(IDateTimeProvider clock)
    {
        _ = RuleFor(c => c.Type).Must(t => t is not null && RetailGiftCardTypes.All.Contains(t, StringComparer.Ordinal)).OverridePropertyName("type");
        _ = RuleFor(c => c.Amount).NotNull().GreaterThan(0m).LessThanOrEqualTo(99_999m).PrecisionScale(7, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
        _ = RuleFor(c => c.Code)
            .Length(4, 40)
            .Must(code => code.All(c => char.IsLetterOrDigit(c) || c is '_' or '-'))
            .When(c => c.Code is not null)
            .OverridePropertyName("code");
        _ = RuleFor(c => c.ExpiresAt).Must(e => e is null || e.Value.UtcDateTime > clock.UtcNow).OverridePropertyName("expires_at");
    }
}
