// <copyright file="OaiInvoiceEventSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>Where a timeline entry of an invoice comes from.</summary>
public static class OaiInvoiceEventSources
{
    /// <summary>An answer of the service.</summary>
    public const string Api = "api";

    /// <summary>A synchronisation.</summary>
    public const string Sync = "sync";

    /// <summary>This application.</summary>
    public const string Local = "local";

    /// <summary>A callback of the service.</summary>
    public const string Webhook = "webhook";
}
