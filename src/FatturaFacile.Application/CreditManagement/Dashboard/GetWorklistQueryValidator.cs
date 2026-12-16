// <copyright file="GetWorklistQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>Validates <see cref="GetWorklistQuery"/>.</summary>
public sealed class GetWorklistQueryValidator : AbstractValidator<GetWorklistQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetWorklistQueryValidator"/> class.</summary>
    public GetWorklistQueryValidator()
    {
        _ = RuleFor(q => q.CollectorId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The collector id field must be a valid UUID.")
            .OverridePropertyName("collector_id");
    }
}
