// <copyright file="GetCorridorMonitorQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="GetCorridorMonitorQuery"/>.</summary>
public sealed class GetCorridorMonitorQueryValidator : AbstractValidator<GetCorridorMonitorQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCorridorMonitorQueryValidator"/> class.</summary>
    public GetCorridorMonitorQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            TransferPricingChecks.Range(context, "fiscal_year", query.FiscalYear, 2000m, 2100m);
            TransferPricingChecks.Range(context, "buffer_pct", query.BufferPct, 0m, 100m);
        });
    }
}
