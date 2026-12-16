// <copyright file="ListInsurancePoliciesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Validates <see cref="ListInsurancePoliciesQuery"/>.</summary>
public sealed class ListInsurancePoliciesQueryValidator : AbstractValidator<ListInsurancePoliciesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListInsurancePoliciesQueryValidator"/> class.</summary>
    public ListInsurancePoliciesQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || CreditInsurancePolicyStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
    }
}
