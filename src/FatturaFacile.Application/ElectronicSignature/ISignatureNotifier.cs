// <copyright file="ISignatureNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Delivers the e-mails of the signature workflow (request, reminder, completion, refusal). The platform has no mail transport yet:
/// the default implementation only logs that a message was produced (never the link) and discards it.
/// </summary>
public interface ISignatureNotifier
{
    /// <summary>Sends a message.</summary>
    /// <param name="mail">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message was handed to the transport.</returns>
    public Task SendAsync(SignatureMail mail, CancellationToken cancellationToken);
}
