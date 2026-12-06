// <copyright file="ContractBalanceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The balance of one line of a framework agreement.
/// </summary>
/// <param name="LineId">The agreement line.</param>
/// <param name="Description">The description of the item.</param>
/// <param name="UnitPrice">The agreed unit price, with four decimals.</param>
/// <param name="CommittedQuantity">The committed quantity, with four decimals.</param>
/// <param name="ReleasedQuantity">The released quantity, with four decimals.</param>
/// <param name="RemainingQuantity">The remaining quantity, with four decimals.</param>
/// <param name="OrderedAmount">The amount ordered on the line, with two decimals.</param>
public sealed record ContractBalanceLineDto(
    Guid LineId,
    string Description,
    string UnitPrice,
    string? CommittedQuantity,
    string ReleasedQuantity,
    string? RemainingQuantity,
    string OrderedAmount);
