// <copyright file="IRfqNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Delivers the notices of an RFQ to the invited suppliers (the queued Laravel mails). A transport that fails must not make
/// the RFQ operation fail: the operation is already stored when the notices are sent.
/// </summary>
public interface IRfqNotifier
{
    /// <summary>
    /// Delivers one notice.
    /// </summary>
    /// <param name="notice">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notice is handed to the transport.</returns>
    public Task NotifyAsync(RfqNotice notice, CancellationToken cancellationToken);
}
