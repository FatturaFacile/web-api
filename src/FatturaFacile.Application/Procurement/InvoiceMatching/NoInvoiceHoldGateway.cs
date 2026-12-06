// <copyright file="NoInvoiceHoldGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The default hold gateway: there is no supplier ledger to block (used where the payables module is not registered).
/// </summary>
public sealed class NoInvoiceHoldGateway : IInvoiceHoldGateway
{
    /// <inheritdoc/>
    public Task<bool> HoldAsync(Guid passiveInvoiceId, bool dispute, string reason, CancellationToken cancellationToken) => Task.FromResult(false);

    /// <inheritdoc/>
    public Task<bool> ReleaseAsync(Guid passiveInvoiceId, string reason, CancellationToken cancellationToken) => Task.FromResult(false);
}
