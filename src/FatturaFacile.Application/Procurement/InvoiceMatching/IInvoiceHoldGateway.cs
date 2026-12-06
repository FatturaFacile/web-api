// <copyright file="IInvoiceHoldGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Blocks and releases the open item of a supplier invoice in the supplier ledger when its matching blocks or clears (Laravel
/// "InvoiceHoldGatewayInterface"). A hold somebody else placed is left alone.
/// </summary>
public interface IInvoiceHoldGateway
{
    /// <summary>
    /// The prefix of the reason of a hold placed by the matching.
    /// </summary>
    public const string ReasonPrefix = "3-way match: ";

    /// <summary>
    /// Blocks the open item of an invoice, or puts it in dispute with the supplier.
    /// </summary>
    /// <param name="passiveInvoiceId">The supplier invoice.</param>
    /// <param name="dispute"><see langword="true"/> to put the item in dispute, <see langword="false"/> to block it.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the item was held.</returns>
    public Task<bool> HoldAsync(Guid passiveInvoiceId, bool dispute, string reason, CancellationToken cancellationToken);

    /// <summary>
    /// Releases the hold the matching placed on the open item of an invoice.
    /// </summary>
    /// <param name="passiveInvoiceId">The supplier invoice.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a hold was released.</returns>
    public Task<bool> ReleaseAsync(Guid passiveInvoiceId, string reason, CancellationToken cancellationToken);
}
