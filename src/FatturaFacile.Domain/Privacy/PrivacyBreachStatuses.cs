// <copyright file="PrivacyBreachStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The statuses of a personal data breach.
/// </summary>
public static class PrivacyBreachStatuses
{
    /// <summary>
    /// The breach is being analysed (initial status).
    /// </summary>
    public const string Investigating = "investigating";

    /// <summary>
    /// The breach is contained.
    /// </summary>
    public const string Contained = "contained";

    /// <summary>
    /// The authority was notified.
    /// </summary>
    public const string Notified = "notified";

    /// <summary>
    /// The breach is closed.
    /// </summary>
    public const string Closed = "closed";
}
