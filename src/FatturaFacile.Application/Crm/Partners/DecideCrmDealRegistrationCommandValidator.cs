// <copyright file="DecideCrmDealRegistrationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Validates <see cref="DecideCrmDealRegistrationCommand"/>.</summary>
public sealed class DecideCrmDealRegistrationCommandValidator : AbstractValidator<DecideCrmDealRegistrationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideCrmDealRegistrationCommandValidator"/> class.</summary>
    public DecideCrmDealRegistrationCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => string.Equals(c.Decision, CrmDealStatuses.Rejected, StringComparison.Ordinal)).OverridePropertyName("reason");
        _ = RuleFor(c => c.Reason).MaximumLength(2000).OverridePropertyName("reason");
    }
}
