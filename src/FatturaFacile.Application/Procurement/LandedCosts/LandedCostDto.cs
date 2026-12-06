// <copyright file="LandedCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// A landed cost as the landed cost resource of the procurement module shows it.
/// </summary>
/// <param name="Id">The landed cost.</param>
/// <param name="LandedCostNumber">The number of the document.</param>
/// <param name="CostType">The kind of cost.</param>
/// <param name="AllocationMethod">The allocation method.</param>
/// <param name="Status">The status.</param>
/// <param name="Amount">The amount (two decimals).</param>
/// <param name="Currency">The currency code.</param>
/// <param name="CostDate">The date of the cost.</param>
/// <param name="Description">The description.</param>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="PostedAt">When the document was posted.</param>
/// <param name="JournalEntryId">The journal entry of the posting.</param>
/// <param name="Allocations">The allocations, or <see langword="null"/> when they are not loaded.</param>
public sealed record LandedCostDto(
    Guid Id,
    string LandedCostNumber,
    string CostType,
    string AllocationMethod,
    string Status,
    string Amount,
    string Currency,
    DateOnly CostDate,
    string? Description,
    Guid? PassiveInvoiceId,
    Guid? SupplierId,
    DateTime? PostedAt,
    Guid? JournalEntryId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<LandedCostAllocationDto>? Allocations = null);
