// <copyright file="HoldOpenItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Puts an open item in dispute or under administrative block: it leaves every payment proposal until it is released.
/// </summary>
/// <param name="ItemId">The item.</param>
/// <param name="Dispute"><see langword="true"/> for a dispute, <see langword="false"/> for an administrative block.</param>
public sealed record HoldOpenItemCommand(Guid ItemId, bool Dispute) : ICommand<OpenItemDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the audited reason.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
