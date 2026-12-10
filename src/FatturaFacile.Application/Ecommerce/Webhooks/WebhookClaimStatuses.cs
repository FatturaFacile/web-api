// <copyright file="WebhookClaimStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Webhooks;

/// <summary>
/// The outcomes of claiming a webhook delivery.
/// </summary>
public static class WebhookClaimStatuses
{
    /// <summary>The delivery is new and may be processed.</summary>
    public const string Accepted = "accepted";

    /// <summary>The delivery was received before.</summary>
    public const string Replayed = "replayed";

    /// <summary>The delivery is older than the tolerance.</summary>
    public const string Expired = "expired";
}
