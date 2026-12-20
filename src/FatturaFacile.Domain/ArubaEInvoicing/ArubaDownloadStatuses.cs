// <copyright file="ArubaDownloadStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The states of a request to download the documents of invoices.</summary>
public static class ArubaDownloadStatuses
{
    /// <summary>The request was sent to Aruba, which is preparing the archive.</summary>
    public const string Requested = "requested";

    /// <summary>The archive is ready and stored.</summary>
    public const string Ready = "ready";

    /// <summary>Aruba could not prepare the archive.</summary>
    public const string Failed = "failed";
}
