// <copyright file="GetSalesTargetAttainmentQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Validates <see cref="GetSalesTargetAttainmentQuery"/> with the period rules of Laravel "CommissionPeriodRequest".
/// </summary>
public sealed class GetSalesTargetAttainmentQueryValidator : AbstractValidator<GetSalesTargetAttainmentQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSalesTargetAttainmentQueryValidator"/> class.
    /// </summary>
    public GetSalesTargetAttainmentQueryValidator()
    {
        _ = RuleFor(q => q.From)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The from field is required.")
            .Must(value => CommissionPeriodRules.TryParseDate(value, out _))
            .WithMessage("The from field must match the format Y-m-d.")
            .OverridePropertyName("from");

        _ = RuleFor(q => q.To)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The to field is required.")
            .Must(value => CommissionPeriodRules.TryParseDate(value, out _))
            .WithMessage("The to field must match the format Y-m-d.")
            .Must((query, value) => !CommissionPeriodRules.TryParseDate(query.From, out var start) || (CommissionPeriodRules.TryParseDate(value, out var end) && end >= start))
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
