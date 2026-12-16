// <copyright file="ListPromisesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Validates <see cref="ListPromisesQuery"/>.</summary>
public sealed class ListPromisesQueryValidator : AbstractValidator<ListPromisesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPromisesQueryValidator"/> class.</summary>
    public ListPromisesQueryValidator()
    {
        _ = RuleFor(q => q.CaseId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The case id field must be a valid UUID.")
            .OverridePropertyName("case_id");
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || CreditPromiseStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
    }
}
