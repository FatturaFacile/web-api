// <copyright file="UrgencyLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Traffic light of a deadline: expired (black), critical (red) within five days or when the act takes effect at once,
/// warning (amber) within fifteen days and normal (green) beyond.
/// </summary>
public static class UrgencyLevels
{
    /// <summary>Five days or fewer.</summary>
    public const string CriticalRed = "critical_red";

    /// <summary>Fifteen days or fewer.</summary>
    public const string WarningAmber = "warning_amber";

    /// <summary>More than fifteen days.</summary>
    public const string NormalGreen = "normal_green";

    /// <summary>Expired.</summary>
    public const string ExpiredBlack = "expired_black";

    private const int CriticalDays = 5;

    private const int WarningDays = 15;

    /// <summary>Gets the levels.</summary>
    public static IReadOnlyList<string> All { get; } = [CriticalRed, WarningAmber, NormalGreen, ExpiredBlack];

    /// <summary>The sorting rank, the most urgent first.</summary>
    /// <param name="level">The level.</param>
    /// <returns>The rank.</returns>
    public static int Rank(string level) => level switch
    {
        ExpiredBlack => 0,
        CriticalRed => 1,
        WarningAmber => 2,
        _ => 3,
    };

    /// <summary>Whole calendar days from today to the due day, negative once it has passed.</summary>
    /// <param name="now">The current instant.</param>
    /// <param name="dueAt">The end of the term.</param>
    /// <returns>The days.</returns>
    public static int DaysRemaining(DateTime now, DateTime dueAt) => (dueAt.Date - now.Date).Days;

    /// <summary>Classifies a deadline.</summary>
    /// <param name="now">The current instant.</param>
    /// <param name="dueAt">The end of the term.</param>
    /// <param name="immediate">Whether the act takes effect at once.</param>
    /// <param name="resolved">Whether the deadline is resolved.</param>
    /// <returns>The level.</returns>
    public static string Classify(DateTime now, DateTime dueAt, bool immediate, bool resolved)
    {
        var days = DaysRemaining(now, dueAt);
        var open = days <= WarningDays ? WarningAmber : NormalGreen;
        var pressing = immediate || days <= CriticalDays ? CriticalRed : open;
        var late = !resolved && days < 0 ? ExpiredBlack : pressing;
        return immediate && !resolved ? CriticalRed : late;
    }
}
