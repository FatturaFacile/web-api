// <copyright file="PosCloseResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The outcome of a closure.</summary>
/// <param name="Session">The closed shift.</param>
/// <param name="CashDifferenceAmount">The counted minus the expected cash.</param>
/// <param name="ExpectedClosingCash">The expected cash.</param>
/// <param name="CountedClosingCash">The counted cash.</param>
/// <param name="ZReport">The Z report.</param>
/// <param name="JournalEntryId">The general ledger entry.</param>
public sealed record PosCloseResultDto(PosSessionDto Session, decimal CashDifferenceAmount, decimal ExpectedClosingCash, decimal CountedClosingCash, PosZReportDto ZReport, Guid? JournalEntryId);
