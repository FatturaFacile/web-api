// <copyright file="GetAgingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>Validates <see cref="GetAgingQuery"/>.</summary>
public sealed class GetAgingQueryValidator : AbstractValidator<GetAgingQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetAgingQueryValidator"/> class.</summary>
    public GetAgingQueryValidator()
    {
        _ = RuleFor(q => q.CustomerId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The customer id field must be a valid UUID.")
            .OverridePropertyName("customer_id");
    }
}
