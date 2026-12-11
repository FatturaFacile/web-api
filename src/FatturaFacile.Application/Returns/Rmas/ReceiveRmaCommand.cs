// <copyright file="ReceiveRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Records the goods of an approved return arriving in a warehouse ("POST /api/v1/returns/rmas/{id}/receive"): every line is
/// received in full unless the body gives the quantity that came.
/// </summary>
public sealed record ReceiveRmaCommand : ICommand<RmaDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse that received the goods.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the quantities received.</summary>
    public Optional<IReadOnlyList<ReceiveRmaLineInput>?> Lines { get; init; }
}
