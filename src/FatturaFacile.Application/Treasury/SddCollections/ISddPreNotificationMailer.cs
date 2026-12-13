// <copyright file="ISddPreNotificationMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The mail transport of the SEPA advance notices.</summary>
public interface ISddPreNotificationMailer
{
    /// <summary>Sends one notice.</summary>
    /// <param name="recipient">The address.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="body">The text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken);
}
