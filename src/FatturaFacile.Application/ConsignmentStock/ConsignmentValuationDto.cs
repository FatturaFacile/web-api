// <copyright file="ConsignmentValuationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The inventory valuation: balance sheet versus insurance only.
/// </summary>
/// <param name="Currency">The currency.</param>
/// <param name="BalanceSheet">The goods we own.</param>
/// <param name="InsuranceOnly">The goods we only insure.</param>
/// <param name="Lines">The lines per agreement and product.</param>
/// <param name="LegalBasisNoteKey">The key of the legal basis text.</param>
public sealed record ConsignmentValuationDto(
    string Currency,
    ConsignmentOwnStockDto BalanceSheet,
    ConsignmentThirdPartyStockDto InsuranceOnly,
    IReadOnlyList<ConsignmentValuationLineDto> Lines,
    string LegalBasisNoteKey);
