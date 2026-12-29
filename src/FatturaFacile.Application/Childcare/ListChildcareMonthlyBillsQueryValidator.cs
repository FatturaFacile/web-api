// <copyright file="ListChildcareMonthlyBillsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="ListChildcareMonthlyBillsQuery"/>.</summary>
public sealed class ListChildcareMonthlyBillsQueryValidator : AbstractValidator<ListChildcareMonthlyBillsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListChildcareMonthlyBillsQueryValidator"/> class.</summary>
    public ListChildcareMonthlyBillsQueryValidator()
    {
        _ = RuleFor(x => x.Period).Must(period => ChildcareClock.TryParseMonth(period, out _)).WithMessage("The period must have the format yyyy-MM.");
    }
}
