// <copyright file="ReceivableLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The receivables ledger of a customer.
/// </summary>
/// <param name="Movements">The movements in the requested period.</param>
/// <param name="ClosingBalance">The balance after the last movement.</param>
public sealed record ReceivableLedgerDto(
    IReadOnlyList<LedgerMovementDto> Movements,
    [property: FixedScaleDecimal(2)] decimal ClosingBalance);
