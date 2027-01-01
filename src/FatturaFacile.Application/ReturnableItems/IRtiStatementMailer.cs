// <copyright file="IRtiStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Mails the portal link and the statement to a counterparty.</summary>
public interface IRtiStatementMailer
{
    /// <summary>Sends the statement; false when no mail transport delivered it.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="body">The body.</param>
    /// <param name="pdf">The pdf.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with true when the message was delivered.</returns>
    public Task<bool> SendAsync(string recipient, string subject, string body, byte[] pdf, CancellationToken cancellationToken);
}
