// <copyright file="IDunningNoticeTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dispatch;

/// <summary>
/// The transport of the dunning notices: e-mail, text message and WhatsApp through the communication drivers of the company, and the
/// certified mailbox for PEC. A failure is reported in the result, never thrown, so a batch carries on with the other notices.
/// </summary>
public interface IDunningNoticeTransport
{
    /// <summary>Hands a message to its channel.</summary>
    /// <param name="delivery">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<DunningDeliveryResult> DeliverAsync(DunningDelivery delivery, CancellationToken cancellationToken);
}
