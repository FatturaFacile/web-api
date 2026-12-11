// <copyright file="ResolveRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Settles an inspected return with a refund, a credit note reference, a replacement or a repair
/// ("POST /api/v1/returns/rmas/{id}/resolve"); only an approver can.
/// </summary>
public sealed record ResolveRmaCommand : ICommand<RmaDto>, ITransactionalRequest
{
    /// <summary>The largest refund.</summary>
    public const decimal MaxRefund = 9_999_999_999m;

    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets how the return is settled.</summary>
    public Optional<string?> ResolutionType { get; init; }

    /// <summary>Gets the amount refunded or credited (default the value of the inspected goods).</summary>
    public Optional<decimal?> RefundAmount { get; init; }

    /// <summary>Gets the reference of the credit note.</summary>
    public Optional<string?> CreditNoteReference { get; init; }

    /// <summary>Gets the warehouse a replacement leaves.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the notes of the resolution.</summary>
    public Optional<string?> Notes { get; init; }
}
