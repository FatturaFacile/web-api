// <copyright file="ArubaSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The figures of the Aruba dashboard.</summary>
public sealed record ArubaSummaryDto
{
    /// <summary>Gets the issued invoices.</summary>
    public int OutTotal { get; init; }

    /// <summary>Gets the received invoices.</summary>
    public int InTotal { get; init; }

    /// <summary>Gets the received invoices that were not imported yet.</summary>
    public int InToImport { get; init; }

    /// <summary>Gets the received invoices that were imported.</summary>
    public int InImported { get; init; }

    /// <summary>Gets the received invoices that could not be imported.</summary>
    public int InImportFailed { get; init; }

    /// <summary>Gets the issued invoices that wait for a final state.</summary>
    public int OutPending { get; init; }

    /// <summary>Gets the invoices of each direction and state.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> ByStatus { get; init; } = new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal);

    /// <summary>Gets the notifications of the SDI.</summary>
    public int Notifications { get; init; }

    /// <summary>Gets the download requests that are not ready yet.</summary>
    public int DownloadsPending { get; init; }

    /// <summary>Gets the answers of the buyer that wait for the SDI.</summary>
    public int EsitiPending { get; init; }

    /// <summary>Gets the financial communications that wait for the Tax Agency.</summary>
    public int FinancialCommunicationsPending { get; init; }

    /// <summary>Gets when the received invoices were last read.</summary>
    public DateTime? LastSyncInAt { get; init; }

    /// <summary>Gets when the issued invoices were last aligned.</summary>
    public DateTime? LastSyncOutAt { get; init; }
}
