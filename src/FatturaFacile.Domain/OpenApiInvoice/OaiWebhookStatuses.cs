// <copyright file="OaiWebhookStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The states of a callback.</summary>
public static class OaiWebhookStatuses
{
    /// <summary>Stored, waiting to be applied.</summary>
    public const string Received = "received";

    /// <summary>Applied.</summary>
    public const string Processed = "processed";

    /// <summary>Nothing to apply.</summary>
    public const string Ignored = "ignored";

    /// <summary>The last attempt failed.</summary>
    public const string Failed = "failed";
}
