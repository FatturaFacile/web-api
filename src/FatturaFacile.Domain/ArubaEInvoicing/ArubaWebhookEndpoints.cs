// <copyright file="ArubaWebhookEndpoints.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The endpoints Aruba calls to push events to the company.</summary>
public static class ArubaWebhookEndpoints
{
    /// <summary>A received invoice was delivered.</summary>
    public const string CreateInvoice = "createInvoice";

    /// <summary>A notification of the SDI was delivered.</summary>
    public const string CreateNotification = "createNotification";

    /// <summary>The state of an issued invoice changed.</summary>
    public const string UpdateInvoiceStatus = "updateInvoiceStatus";

    /// <summary>The space used by the company changed.</summary>
    public const string UpdateUsage = "updateUsage";

    /// <summary>Gets every endpoint.</summary>
    public static IReadOnlyList<string> All { get; } = [CreateInvoice, CreateNotification, UpdateInvoiceStatus, UpdateUsage];

    /// <summary>Tells whether an endpoint exists.</summary>
    /// <param name="endpoint">The endpoint of the address.</param>
    /// <returns><see langword="true"/> when Aruba can call it.</returns>
    public static bool IsKnown(string? endpoint) => endpoint is not null && All.Contains(endpoint, StringComparer.Ordinal);
}
