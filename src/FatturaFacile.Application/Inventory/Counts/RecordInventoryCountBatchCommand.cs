// <copyright file="RecordInventoryCountBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Records several counts at once (the offline sync of a device). Each entry has a client entry id, so a resend changes nothing; the
/// answer lists every entry with its outcome and never carries system quantities.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record RecordInventoryCountBatchCommand(Guid Id) : ICommand<IReadOnlyList<InventoryCountBatchResultDto>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the device that recorded the counts (at most 100 characters).
    /// </summary>
    public Optional<string?> DeviceId { get; init; }

    /// <summary>
    /// Gets the entries (required, 1 to 500).
    /// </summary>
    public Optional<IReadOnlyList<CountEntryInput>?> Entries { get; init; }
}
