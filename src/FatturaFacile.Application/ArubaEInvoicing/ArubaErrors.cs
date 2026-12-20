// <copyright file="ArubaErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The business errors of the Aruba module.</summary>
public static class ArubaErrors
{
    /// <summary>The invoice does not exist in the company, or has the other direction.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TransmissionNotFound() =>
        new("aruba_transmission_not_found", "Aruba invoice not found.", parameters: null);

    /// <summary>The download request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DownloadNotFound() =>
        new("aruba_download_not_found", "Aruba download not found.", parameters: null);

    /// <summary>The answer of the buyer does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EsitoNotFound() =>
        new("aruba_esito_not_found", "Buyer outcome not found.", parameters: null);

    /// <summary>The financial communication does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException FinancialCommunicationNotFound() =>
        new("aruba_financial_communication_not_found", "Financial communication not found.", parameters: null);

    /// <summary>The archive of a download is not available.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException FileNotFound() =>
        new("aruba_file_not_found", "The file is not available.", parameters: null);

    /// <summary>The proof of preservation of a financial communication is not available.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ProofNotAvailable() =>
        new("aruba_pdd_not_available", "The proof of preservation is not available.", parameters: null);

    /// <summary>The file of the invoice is neither stored nor available at Aruba.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DocumentUnavailable() =>
        new("aruba_document_unavailable", "The invoice file is not available.", parameters: null);

    /// <summary>The notification does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException NotificationNotFound() =>
        new("aruba_notification_not_found", "Aruba notification not found.", parameters: null);

    /// <summary>The company does not send its invoices through Aruba.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ChannelNotSelected() =>
        new("aruba_channel_not_selected", "The company does not send its invoices through Aruba.");

    /// <summary>The invoice has no identifier at the SDI, so it cannot be answered.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException EsitoNotSendable() =>
        new("aruba_esito_not_sendable", "The invoice has no SDI identifier yet, so it cannot be answered.");

    /// <summary>The invoice already has an answer that was not refused.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException EsitoAlreadySent() =>
        new("aruba_esito_already_sent", "The invoice was already answered.");

    /// <summary>Some invoices of a download request do not exist, have the other direction or are not stored at Aruba.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidDownloadInvoices() =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["ids"] = ["The selected ids are invalid."] });
}
