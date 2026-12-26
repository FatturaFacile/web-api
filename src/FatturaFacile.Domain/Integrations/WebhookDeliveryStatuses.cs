// <copyright file="WebhookDeliveryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Integrations;

/// <summary>The statuses of a webhook delivery.</summary>
public static class WebhookDeliveryStatuses
{
    /// <summary>Waiting for its first attempt.</summary>
    public const string Pending = "pending";

    /// <summary>A failed attempt is waiting for the next one.</summary>
    public const string Retrying = "retrying";

    /// <summary>The receiver answered with a success status.</summary>
    public const string Succeeded = "succeeded";

    /// <summary>Dead letter: out of attempts or its endpoint was disabled.</summary>
    public const string Dead = "dead";
}
