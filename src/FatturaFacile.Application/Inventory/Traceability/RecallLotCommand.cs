// <copyright file="RecallLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Recalls a lot: builds its recall dossier and, by default, puts the lot and every lot made from it in quarantine at once.
/// Needs the "inventory.lots.recall" permission.
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record RecallLotCommand(Guid Id) : ICommand<LotRecallReportDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets a value indicating whether to quarantine the lots (the default).
    /// </summary>
    public Optional<bool?> Quarantine { get; init; }

    /// <summary>
    /// Gets the reason of the quarantine (at most 1000 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the status to apply: "quarantine" (the default) or "blocked".
    /// </summary>
    public Optional<string?> ComplianceStatus { get; init; }

    /// <summary>
    /// Gets a value indicating whether the lots made from the lot are restricted too (the default).
    /// </summary>
    public Optional<bool?> CascadeDownstream { get; init; }
}
