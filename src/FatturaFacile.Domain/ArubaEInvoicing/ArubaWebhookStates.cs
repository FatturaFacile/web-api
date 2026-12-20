// <copyright file="ArubaWebhookStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The states of a call of the webhook of Aruba.</summary>
public static class ArubaWebhookStates
{
    /// <summary>The call was accepted and is being processed.</summary>
    public const string Received = "received";

    /// <summary>The call was processed.</summary>
    public const string Processed = "processed";

    /// <summary>The call could not be processed.</summary>
    public const string Failed = "failed";

    /// <summary>The call repeats one that was processed; it was acknowledged without being applied again.</summary>
    public const string Duplicate = "duplicate";
}
