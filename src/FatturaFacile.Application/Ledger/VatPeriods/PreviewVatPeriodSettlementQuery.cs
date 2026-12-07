// <copyright file="PreviewVatPeriodSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Calculates a VAT period without storing it (Laravel "VatPeriodSettlementController@preview").
/// </summary>
public sealed record PreviewVatPeriodSettlementQuery : IQuery<VatSettlementDto>, IVatPeriodRequest
{
    /// <inheritdoc/>
    public string? PeriodType { get; init; }

    /// <inheritdoc/>
    public int? Year { get; init; }

    /// <inheritdoc/>
    public int? Period { get; init; }
}
