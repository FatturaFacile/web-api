// <copyright file="ListSweepsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Validates <see cref="ListSweepsQuery"/>: the day must be a date.</summary>
public sealed class ListSweepsQueryValidator : AbstractValidator<ListSweepsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSweepsQueryValidator"/> class.</summary>
    public ListSweepsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrWhiteSpace(query.Date) && FxQueryValues.Day(query.Date) is null)
            {
                ContractRules.Add(failures, "date", "The date field must be a valid date.");
            }
        });
    }
}
