// <copyright file="ReleaseOpenItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lifts the dispute or the administrative block of an open item with an audited reason.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record ReleaseOpenItemCommand(Guid ItemId) : ICommand<OpenItemDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the audited reason.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
