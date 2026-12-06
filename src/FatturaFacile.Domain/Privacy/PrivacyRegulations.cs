// <copyright file="PrivacyRegulations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The data protection regulations a request or a notification refers to.
/// </summary>
public static class PrivacyRegulations
{
    /// <summary>
    /// The Swiss revised Federal Act on Data Protection (default of a request).
    /// </summary>
    public const string Nlpd = "nLPD";

    /// <summary>
    /// The EU General Data Protection Regulation.
    /// </summary>
    public const string Gdpr = "GDPR";

    /// <summary>
    /// Both regulations (data subject requests only).
    /// </summary>
    public const string Both = "both";

    /// <summary>
    /// Gets the regulations of an authority notification.
    /// </summary>
    public static IReadOnlyList<string> Notification { get; } = [Nlpd, Gdpr];

    /// <summary>
    /// Gets the regulations of a data subject request.
    /// </summary>
    public static IReadOnlyList<string> Request { get; } = [Nlpd, Gdpr, Both];
}
