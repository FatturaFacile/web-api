// <copyright file="YearEndChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The rules of a year-end adjustment.</summary>
public static class YearEndChecks
{
    /// <summary>Validates an input.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="input">The input.</param>
    /// <param name="context">The validation context.</param>
    public static void Validate<T>(YearEndInput input, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(context);
        if (input.FiscalYear is null)
        {
            TransferPricingChecks.Missing(context, "fiscal_year");
        }

        TransferPricingChecks.Range(context, "fiscal_year", input.FiscalYear, 2000m, 2100m);
        TransferPricingChecks.OneOf(context, "indicator", input.Indicator, TransferPricingVocabulary.ProfitLevelIndicators);
        TransferPricingChecks.MaxLength(context, "notes", input.Notes, 2000);
    }
}
