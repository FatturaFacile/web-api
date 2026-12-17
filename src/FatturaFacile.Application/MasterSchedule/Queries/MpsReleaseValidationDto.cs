// <copyright file="MpsReleaseValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>The pre-release check.</summary>
/// <param name="CanRelease">Whether nothing blocks.</param>
/// <param name="RequiresAcknowledgement">Whether findings must be accepted.</param>
/// <param name="Blocking">The blocking findings.</param>
/// <param name="Receipts">The receipts.</param>
/// <param name="NegativePab">The negative balances.</param>
/// <param name="BelowSafetyStock">The balances below safety stock.</param>
/// <param name="RccpOverloads">The overloads.</param>
public sealed record MpsReleaseValidationDto(
    bool CanRelease,
    bool RequiresAcknowledgement,
    IReadOnlyList<string> Blocking,
    MpsReceiptsDto Receipts,
    IReadOnlyList<MpsBalanceFindingDto> NegativePab,
    IReadOnlyList<MpsBalanceFindingDto> BelowSafetyStock,
    IReadOnlyList<MpsOverloadFindingDto> RccpOverloads);
