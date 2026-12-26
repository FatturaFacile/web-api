// <copyright file="WebhookEndpointStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Integrations;

/// <summary>The statuses of a webhook endpoint.</summary>
public static class WebhookEndpointStatuses
{
    /// <summary>Events are sent.</summary>
    public const string Active = "active";

    /// <summary>Nothing but test pings is sent.</summary>
    public const string Disabled = "disabled";
}
