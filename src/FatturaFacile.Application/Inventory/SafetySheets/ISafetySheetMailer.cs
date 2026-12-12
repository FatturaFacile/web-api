// <copyright file="ISafetySheetMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Mails the safety data sheets of a delivery to the customer (the legacy "SafetyDataSheetsMail").
/// </summary>
public interface ISafetySheetMailer
{
    /// <summary>
    /// Sends the sheets of a delivery note as attachments.
    /// </summary>
    /// <param name="deliveryNoteNumber">The number of the delivery note.</param>
    /// <param name="recipient">The e-mail address of the customer.</param>
    /// <param name="sheets">The PDF files to attach.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message was handed to the mail transport.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.ServiceUnavailableException">There is no mail transport, or it refused the message.</exception>
    public Task SendAsync(string deliveryNoteNumber, string recipient, IReadOnlyList<SafetySheetFile> sheets, CancellationToken cancellationToken);
}
