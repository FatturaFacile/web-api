// <copyright file="LockVatPeriodSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Calculates a VAT period and locks its figures (Laravel "VatPeriodSettlementController@store", "VatPeriodSettlementService::lock").
/// </summary>
public sealed record LockVatPeriodSettlementCommand : ICommand<VatPeriodSettlementDto>, ITransactionalRequest, IVatPeriodRequest
{
    /// <inheritdoc/>
    public string? PeriodType { get; init; }

    /// <inheritdoc/>
    public int? Year { get; init; }

    /// <inheritdoc/>
    public int? Period { get; init; }
}
