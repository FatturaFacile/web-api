// <copyright file="InspectRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Inspects the received goods and decides the disposition of every received line ("POST /api/v1/returns/rmas/{id}/inspect"):
/// restock and return to supplier book the stock movement, scrap and refurbish move no stock.
/// </summary>
public sealed record InspectRmaCommand : ICommand<RmaDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the inspected lines.</summary>
    public Optional<IReadOnlyList<InspectRmaLineInput>?> Lines { get; init; }
}
