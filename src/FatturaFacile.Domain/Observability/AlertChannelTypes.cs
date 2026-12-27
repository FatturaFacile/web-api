// <copyright file="AlertChannelTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The notification channels of an alert rule. There is no e-mail: the platform has no mail transport.</summary>
public static class AlertChannelTypes
{
    /// <summary>A generic JSON webhook.</summary>
    public const string Webhook = "webhook";

    /// <summary>A Slack incoming webhook.</summary>
    public const string Slack = "slack";

    /// <summary>A Microsoft Teams incoming webhook.</summary>
    public const string Teams = "teams";

    /// <summary>Gets every channel type.</summary>
    public static IReadOnlyList<string> All { get; } = [Webhook, Slack, Teams];
}
