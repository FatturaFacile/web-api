// <copyright file="ApproveRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Authorises a requested return ("POST /api/v1/returns/rmas/{id}/approve"); only an approver can.
/// </summary>
public sealed record ApproveRmaCommand : ICommand<RmaDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse the goods come back to.</summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
