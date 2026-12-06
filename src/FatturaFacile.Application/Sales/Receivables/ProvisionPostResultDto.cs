// <copyright file="ProvisionPostResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The result of a provision posting request.
/// </summary>
/// <param name="Posted">Whether an adjustment was booked.</param>
/// <param name="TotalProvision">The provision that is due.</param>
/// <param name="PreviousProvision">The provision booked before.</param>
/// <param name="AdjustmentAmount">The adjustment.</param>
/// <param name="Posting">The booked posting, when there is one.</param>
public sealed record ProvisionPostResultDto(
    bool Posted,
    [property: FixedScaleDecimal(2)] decimal TotalProvision,
    [property: FixedScaleDecimal(2)] decimal PreviousProvision,
    [property: FixedScaleDecimal(2)] decimal AdjustmentAmount,
    ProvisionPostingDto? Posting);
