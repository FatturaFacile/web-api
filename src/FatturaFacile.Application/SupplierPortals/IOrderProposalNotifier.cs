// <copyright file="IOrderProposalNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Tells the buyers about a new change proposal and the supplier about the decision.</summary>
public interface IOrderProposalNotifier
{
    /// <summary>Sends a message.</summary>
    /// <param name="notice">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(OrderProposalNotice notice, CancellationToken cancellationToken);
}
