// <copyright file="ArubaListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The grid columns of the Aruba lists.</summary>
public static class ArubaListings
{
    /// <summary>Gets the columns of the download requests.</summary>
    public static GridColumnMap<ArubaDownload> Downloads { get; } = new GridColumnMap<ArubaDownload>()
        .Add("id", x => x.Id)
        .Add("direction", x => x.Direction)
        .Add("status", x => x.Status)
        .Add("job_id", x => x.JobId)
        .Add("requested_at", x => x.RequestedAt)
        .Add("completed_at", x => x.CompletedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the answers of the buyer.</summary>
    public static GridColumnMap<ArubaEsitoCommittente> Esiti { get; } = new GridColumnMap<ArubaEsitoCommittente>()
        .Add("id", x => x.Id)
        .Add("transmission_id", x => x.ArubaTransmissionId)
        .Add("filename", x => x.Filename)
        .Add("sdi_id", x => x.SdiId)
        .Add("esito", x => x.Esito)
        .Add("status", x => x.Status)
        .Add("submitted_at", x => x.SubmittedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the financial communications.</summary>
    public static GridColumnMap<ArubaFinancialCommunication> FinancialCommunications { get; } = new GridColumnMap<ArubaFinancialCommunication>()
        .Add("id", x => x.Id)
        .Add("comunication_type", x => x.ComunicationType)
        .Add("request_id", x => x.RequestId)
        .Add("file_name", x => x.FileName)
        .Add("status", x => x.Status)
        .Add("submitted_at", x => x.SubmittedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the invoice transmissions.</summary>
    public static GridColumnMap<ArubaTransmission> Transmissions { get; } = new GridColumnMap<ArubaTransmission>()
        .Add("id", x => x.Id)
        .Add("filename", x => x.Filename)
        .Add("sdi_id", x => x.SdiId)
        .Add("status", x => x.Status)
        .Add("invoice_number", x => x.InvoiceNumber)
        .Add("invoice_date", x => x.InvoiceDate)
        .Add("total_document", x => x.TotalDocument)
        .Add("sender_description", x => x.SenderDescription)
        .Add("receiver_description", x => x.ReceiverDescription)
        .Add("imported_at", x => x.ImportedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the companies of the account.</summary>
    public static GridColumnMap<ArubaMulticedente> Multicedenti { get; } = new GridColumnMap<ArubaMulticedente>()
        .Add("id", x => x.Id)
        .Add("aruba_id", x => x.ArubaId)
        .Add("country_code", x => x.CountryCode)
        .Add("vat_code", x => x.VatCode)
        .Add("description", x => x.Description)
        .Add("status", x => x.Status)
        .Add("used_space_kb", x => x.UsedSpaceKb)
        .Add("synced_at", x => x.SyncedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the notifications.</summary>
    public static GridColumnMap<ArubaNotification> Notifications { get; } = new GridColumnMap<ArubaNotification>()
        .Add("id", x => x.Id)
        .Add("direction", x => x.Direction)
        .Add("notify_type", x => x.NotifyType)
        .Add("filename", x => x.Filename)
        .Add("invoice_filename", x => x.InvoiceFilename)
        .Add("sdi_id", x => x.SdiId)
        .Add("result", x => x.Result)
        .Add("notified_at", x => x.NotifiedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Builds the filter of the search box of the notifications: the text is found in the file names and the SDI identifier.</summary>
    /// <param name="text">The text to find, in any case.</param>
    /// <returns>The filter.</returns>
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    public static Expression<Func<ArubaNotification, bool>> SearchNotifications(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var term = text.ToLowerInvariant();
        return n =>
            n.Filename.ToLower().Contains(term)
            || (n.InvoiceFilename ?? string.Empty).ToLower().Contains(term)
            || (n.SdiId ?? string.Empty).ToLower().Contains(term);
    }

    /// <summary>Builds the filter of the search box: the text is found in the file name, the SDI identifier, the number or a party.</summary>
    /// <param name="text">The text to find, in any case.</param>
    /// <returns>The filter.</returns>
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One condition for each searchable column.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    public static Expression<Func<ArubaTransmission, bool>> Search(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var term = text.ToLowerInvariant();
        return t =>
            t.Filename.ToLower().Contains(term)
            || (t.SdiId ?? string.Empty).ToLower().Contains(term)
            || (t.InvoiceNumber ?? string.Empty).ToLower().Contains(term)
            || (t.SenderDescription ?? string.Empty).ToLower().Contains(term)
            || (t.ReceiverDescription ?? string.Empty).ToLower().Contains(term);
    }
}
