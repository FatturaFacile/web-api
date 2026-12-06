// <copyright file="BlockPayableItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Puts an item in dispute or under administrative block: it leaves every batch until it is released.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record BlockPayableItemCommand(Guid ItemId) : ICommand<PayableItemDto>, ITransactionalRequest
{
    /// <summary>The kind of a dispute.</summary>
    public const string Dispute = "dispute";

    /// <summary>The kind of an administrative block.</summary>
    public const string Block = "block";

    /// <summary>
    /// Gets the kind of hold ("dispute" or "block").
    /// </summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>
    /// Gets the audited reason.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
