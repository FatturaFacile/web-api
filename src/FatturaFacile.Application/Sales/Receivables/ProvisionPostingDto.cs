// <copyright file="ProvisionPostingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A booked adjustment of the bad debt provision.
/// </summary>
/// <param name="Id">The posting identifier.</param>
/// <param name="AsOf">The date of the calculation.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalProvision">The provision that was due.</param>
/// <param name="PreviousProvision">The provision booked before.</param>
/// <param name="AdjustmentAmount">The booked adjustment.</param>
/// <param name="JournalEntryId">The journal entry of the general ledger.</param>
/// <param name="Breakdown">The provision by bucket.</param>
/// <param name="CreatedAt">When it was booked.</param>
public sealed record ProvisionPostingDto(
    Guid Id,
    DateOnly AsOf,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TotalProvision,
    [property: FixedScaleDecimal(2)] decimal PreviousProvision,
    [property: FixedScaleDecimal(2)] decimal AdjustmentAmount,
    Guid? JournalEntryId,
    JsonElement? Breakdown,
    DateTime? CreatedAt);
