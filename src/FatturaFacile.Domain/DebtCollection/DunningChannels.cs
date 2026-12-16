// <copyright file="DunningChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The channels a dunning notice is sent through.</summary>
public static class DunningChannels
{
    /// <summary>E-mail.</summary>
    public const string Email = "email";

    /// <summary>Text message.</summary>
    public const string Sms = "sms";

    /// <summary>WhatsApp message.</summary>
    public const string WhatsApp = "whatsapp";

    /// <summary>Certified e-mail (PEC).</summary>
    public const string Pec = "pec";

    /// <summary>Registered mail.</summary>
    public const string RegisteredMail = "registered_mail";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Email, Sms, WhatsApp, Pec, RegisteredMail];

    /// <summary>Splits the stored list of channels.</summary>
    /// <param name="stored">The comma-separated list.</param>
    /// <returns>The channels.</returns>
    public static IReadOnlyList<string> Split(string? stored) =>
        string.IsNullOrWhiteSpace(stored) ? [] : [.. stored.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

    /// <summary>Joins channels into the stored list.</summary>
    /// <param name="channels">The channels.</param>
    /// <returns>The comma-separated list.</returns>
    public static string Join(IEnumerable<string>? channels) => channels is null ? string.Empty : string.Join(',', channels);
}
