// <copyright file="ListInsuranceCoversQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Validates <see cref="ListInsuranceCoversQuery"/>.</summary>
public sealed class ListInsuranceCoversQueryValidator : AbstractValidator<ListInsuranceCoversQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListInsuranceCoversQueryValidator"/> class.</summary>
    public ListInsuranceCoversQueryValidator()
    {
        _ = RuleFor(q => q.PolicyId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The policy id field must be a valid UUID.")
            .OverridePropertyName("policy_id");
        _ = RuleFor(q => q.CustomerId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The customer id field must be a valid UUID.")
            .OverridePropertyName("customer_id");
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || CreditInsuranceCoverStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
    }
}
