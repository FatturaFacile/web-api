// <copyright file="DecideCrmMdfClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Validates <see cref="DecideCrmMdfClaimCommand"/>.</summary>
public sealed class DecideCrmMdfClaimCommandValidator : AbstractValidator<DecideCrmMdfClaimCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideCrmMdfClaimCommandValidator"/> class.</summary>
    public DecideCrmMdfClaimCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => string.Equals(c.Decision, CrmMdfClaimStatuses.Rejected, StringComparison.Ordinal)).OverridePropertyName("reason");
        _ = RuleFor(c => c.Reason).MaximumLength(2000).OverridePropertyName("reason");
    }
}
