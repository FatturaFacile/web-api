// <copyright file="GetCustomsReconciliationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Validates <see cref="GetCustomsReconciliationQuery"/>.</summary>
public sealed class GetCustomsReconciliationQueryValidator : AbstractValidator<GetCustomsReconciliationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCustomsReconciliationQueryValidator"/> class.</summary>
    public GetCustomsReconciliationQueryValidator()
    {
        _ = RuleFor(q => q.DateFrom).NotNull().OverridePropertyName("date_from").WithMessage("The date from field is required.");
        _ = RuleFor(q => q.DateTo).NotNull().OverridePropertyName("date_to").WithMessage("The date to field is required.");
        _ = RuleFor(q => q.DateTo)
            .Must((q, to) => to is null || q.DateFrom is null || to >= q.DateFrom)
            .OverridePropertyName("date_to")
            .WithMessage("The date to field must be a date after or equal to date from.");
    }
}
