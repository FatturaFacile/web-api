// <copyright file="ListDisputesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Validates <see cref="ListDisputesQuery"/>.</summary>
public sealed class ListDisputesQueryValidator : AbstractValidator<ListDisputesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDisputesQueryValidator"/> class.</summary>
    public ListDisputesQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || CreditDisputeStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
        _ = RuleFor(q => q.CustomerId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The customer id field must be a valid UUID.")
            .OverridePropertyName("customer_id");
        _ = RuleFor(q => q.CaseId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The case id field must be a valid UUID.")
            .OverridePropertyName("case_id");
    }
}
