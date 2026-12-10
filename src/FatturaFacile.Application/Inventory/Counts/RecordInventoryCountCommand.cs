// <copyright file="RecordInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Records the quantity a counter found on one line of a count. The answer is blind-safe: it never reveals the system quantity.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record RecordInventoryCountCommand(Guid Id) : ICommand<InventoryCountRecordedDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the line (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> SessionLineId { get; init; }

    /// <summary>
    /// Gets the quantity found (required, not negative).
    /// </summary>
    public Optional<decimal?> CountedQuantity { get; init; }

    /// <summary>
    /// Gets the id the offline client gave to the entry: a resend with a known id changes nothing.
    /// </summary>
    public Optional<Guid?> ClientEntryId { get; init; }

    /// <summary>
    /// Gets the device that recorded the count (at most 100 characters).
    /// </summary>
    public Optional<string?> DeviceId { get; init; }

    /// <summary>
    /// Gets the notes (at most 1000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
