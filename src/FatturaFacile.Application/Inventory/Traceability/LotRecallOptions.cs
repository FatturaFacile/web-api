// <copyright file="LotRecallOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// What a recall does besides building the dossier.
/// </summary>
/// <param name="Quarantine">Whether to put the lot (and, with <paramref name="Cascade"/>, the lots made from it) in quarantine.</param>
/// <param name="Reason">The reason of the quarantine.</param>
/// <param name="Status">The restricted status to apply ("quarantine" or "blocked").</param>
/// <param name="Cascade">Whether the quarantine reaches the lots made from the lot.</param>
public sealed record LotRecallOptions(bool Quarantine, string? Reason, string Status, bool Cascade)
{
    /// <summary>
    /// Gets the options of a read-only dossier: nothing is restricted.
    /// </summary>
    public static LotRecallOptions ReportOnly { get; } = new(Quarantine: false, Reason: null, StockLot.ComplianceQuarantine, Cascade: true);
}
