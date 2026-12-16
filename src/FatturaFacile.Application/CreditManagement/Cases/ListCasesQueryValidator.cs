// <copyright file="ListCasesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Validates <see cref="ListCasesQuery"/>.</summary>
public sealed class ListCasesQueryValidator : AbstractValidator<ListCasesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCasesQueryValidator"/> class.</summary>
    public ListCasesQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || CreditCaseStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
        _ = RuleFor(q => q.CustomerId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The customer id field must be a valid UUID.")
            .OverridePropertyName("customer_id");
        _ = RuleFor(q => q.CollectorId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The collector id field must be a valid UUID.")
            .OverridePropertyName("collector_id");
        _ = RuleFor(q => q.Priority)
            .Must(value => string.IsNullOrEmpty(value) || CreditCasePriorities.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected priority is invalid.")
            .OverridePropertyName("priority");
    }
}
