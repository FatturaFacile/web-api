// <copyright file="ListMealBookingsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeReports;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>Validates <see cref="ListMealBookingsQuery"/>.</summary>
public sealed class ListMealBookingsQueryValidator : AbstractValidator<ListMealBookingsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMealBookingsQueryValidator"/> class.</summary>
    public ListMealBookingsQueryValidator()
    {
        this.Check<ListMealBookingsQuery>((query, failures) => TimePeriodRules.Check(failures, query.From, query.To, limitToYear: true));
    }
}
