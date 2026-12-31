// <copyright file="ExportSdsDeliveriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates the dispatch ledger export.</summary>
public sealed class ExportSdsDeliveriesQueryValidator : SdsLedgerFilterValidator<ExportSdsDeliveriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportSdsDeliveriesQueryValidator"/> class.</summary>
    public ExportSdsDeliveriesQueryValidator()
        : base(q => q.Filter)
    {
        _ = RuleFor(q => q.Format)
            .Must(f => string.Equals(f, "csv", StringComparison.Ordinal) || string.Equals(f, "pdf", StringComparison.Ordinal))
            .OverridePropertyName("format")
            .WithMessage("The selected format is invalid.");
    }
}
