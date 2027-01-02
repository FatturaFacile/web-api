// <copyright file="CrmConsentValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>The closed lists of the CRM consent register and their codes in the privacy ledger.</summary>
public static class CrmConsentValues
{
    /// <summary>The status of an opt-in.</summary>
    public const string Granted = "granted";

    /// <summary>The status of an opt-out.</summary>
    public const string Withdrawn = "withdrawn";

    /// <summary>Gets the channels.</summary>
    public static IReadOnlyList<string> Channels { get; } = ["email", "sms", "phone", "post"];

    /// <summary>Gets the purposes.</summary>
    public static IReadOnlyList<string> Purposes { get; } = ["marketing", "newsletter", "profiling"];

    /// <summary>Gets the sources.</summary>
    public static IReadOnlyList<string> Sources { get; } = ["web_form", "import", "phone", "in_person", "api", "unsubscribe_link", "lead_conversion", "contact_merge"];

    /// <summary>Gets the purpose code of the ledger.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="purpose">The purpose.</param>
    /// <returns>The code, for example MARKETING_EMAIL.</returns>
    public static string Code(string channel, string purpose) => $"{purpose}_{channel}".ToUpperInvariant();
}
