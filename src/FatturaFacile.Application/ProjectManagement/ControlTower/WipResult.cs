// <copyright file="WipResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>The outcome of a work in progress valuation under a national standard.</summary>
/// <param name="Standard">The standard applied.</param>
/// <param name="PocPct">The percentage of completion.</param>
/// <param name="RecognizedRevenue">The recognized revenue.</param>
/// <param name="AccruedWipAsset">The work in progress asset.</param>
/// <param name="DeferredRevenueLiability">The deferred revenue liability.</param>
/// <param name="OnerousLossProvision">The onerous contract loss provision.</param>
/// <param name="JournalLines">The proposed journal lines.</param>
/// <param name="TaxSchedule">The tax schedule of the contract.</param>
public sealed record WipResult(
    string Standard,
    decimal PocPct,
    decimal RecognizedRevenue,
    decimal AccruedWipAsset,
    decimal DeferredRevenueLiability,
    decimal OnerousLossProvision,
    IReadOnlyList<WipJournalLine> JournalLines,
    IReadOnlyDictionary<string, object?> TaxSchedule);
