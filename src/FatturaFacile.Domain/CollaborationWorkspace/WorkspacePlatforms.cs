// <copyright file="WorkspacePlatforms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>The external platforms a company connects.</summary>
public static class WorkspacePlatforms
{
    /// <summary>Microsoft Teams and Outlook through Entra ID and Graph.</summary>
    public const string Teams = "microsoft_teams_entra_graph";

    /// <summary>The Slack app.</summary>
    public const string Slack = "slack_app";

    /// <summary>Google Workspace.</summary>
    public const string Google = "google_workspace";

    /// <summary>The longest platform value.</summary>
    public const int MaxLength = 40;

    private static readonly (string Name, string Platform)[] Names =
    [
        ("teams", Teams),
        ("slack", Slack),
        ("google", Google),
        (Teams, Teams),
        (Slack, Slack),
        (Google, Google),
    ];

    /// <summary>Gets every platform.</summary>
    public static IReadOnlyList<string> All { get; } = [Google, Teams, Slack];

    /// <summary>Reads a route segment (teams, slack, google) or a platform value, whatever the case.</summary>
    /// <param name="value">The segment or value.</param>
    /// <returns>The platform, or null when unknown.</returns>
    public static string? Parse(string? value) => Names.FirstOrDefault(n => string.Equals(n.Name, value, StringComparison.OrdinalIgnoreCase)).Platform;

    /// <summary>Determines whether the platform has a chat (cards, channels).</summary>
    /// <param name="platform">The platform.</param>
    /// <returns>True for Teams and Slack.</returns>
    public static bool IsChat(string platform) => !string.Equals(platform, Google, StringComparison.Ordinal);

    /// <summary>Gets the calendar reached with the accounts of a platform.</summary>
    /// <param name="platform">The platform.</param>
    /// <returns>The calendar provider, or null for Slack.</returns>
    public static string? CalendarProviderOf(string platform) => platform switch
    {
        Teams => CalendarProviders.MicrosoftOutlook,
        Google => CalendarProviders.GoogleCalendar,
        _ => null,
    };
}
