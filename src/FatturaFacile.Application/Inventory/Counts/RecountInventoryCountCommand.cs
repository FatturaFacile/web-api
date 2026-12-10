// <copyright file="RecountInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Sends counted lines back for a recount: the first count is kept and the lines are counted again from scratch.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record RecountInventoryCountCommand(Guid Id) : ICommand<InventoryCountRecountDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the lines to count again (required, 1 to 1000 distinct ids).
    /// </summary>
    public Optional<IReadOnlyList<string>?> LineIds { get; init; }
}
