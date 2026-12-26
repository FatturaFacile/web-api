// <copyright file="WebhookFieldRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The rules shared by the create and update validators.</summary>
public static class WebhookFieldRules
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 100;

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>Determines whether a payload version is absent or known.</summary>
    /// <param name="version">The version.</param>
    /// <returns><see langword="true"/> when acceptable.</returns>
    public static bool IsKnownVersion(string? version) =>
        version is null || string.Equals(version, WebhookPolicy.PayloadVersion, StringComparison.Ordinal);

    /// <summary>Reports the unknown and repeated events.</summary>
    /// <param name="events">The events.</param>
    /// <param name="fail">Receives the field and the message.</param>
    public static void CheckEvents(IReadOnlyList<string>? events, Action<string, string> fail)
    {
        ArgumentNullException.ThrowIfNull(fail);
        HashSet<string> seen = [with(StringComparer.Ordinal)];
        for (var index = 0; index < (events?.Count ?? 0); index++)
        {
            if (WebhookEventCatalog.Find(events![index]) is null || !seen.Add(events[index]))
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"events.{index}");
                fail(field, $"The selected {field} is invalid.");
                return;
            }
        }
    }
}
