// <copyright file="DecideCrmQuoteConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Validates <see cref="DecideCrmQuoteConfigurationCommand"/>.</summary>
public sealed class DecideCrmQuoteConfigurationCommandValidator : AbstractValidator<DecideCrmQuoteConfigurationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideCrmQuoteConfigurationCommandValidator"/> class.</summary>
    public DecideCrmQuoteConfigurationCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => string.Equals(c.Decision, CrmQuoteStatuses.Rejected, StringComparison.Ordinal)).OverridePropertyName("reason");
        _ = RuleFor(c => c.Reason).MaximumLength(2000).OverridePropertyName("reason");
    }
}
