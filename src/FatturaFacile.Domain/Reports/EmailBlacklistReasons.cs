// <copyright file="EmailBlacklistReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// Why an address is on the e-mail suppression list.
/// </summary>
public static class EmailBlacklistReasons
{
    /// <summary>The recipient unsubscribed.</summary>
    public const string Unsubscribed = "unsubscribed";

    /// <summary>The address bounced permanently.</summary>
    public const string HardBounce = "hard_bounce";

    /// <summary>The recipient reported the mail as spam.</summary>
    public const string SpamComplaint = "spam_complaint";

    /// <summary>An administrator added the address.</summary>
    public const string Manual = "manual";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Unsubscribed, HardBounce, SpamComplaint, Manual];
}
