// <copyright file="PrivacySettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Compliance.Deadlines;

/// <summary>
/// The privacy settings of the company.
/// </summary>
/// <param name="DsrDeadlineDays">The days in which a data subject request must be answered.</param>
/// <param name="DefaultDeadlineDays">The default of the system.</param>
/// <param name="ToBeConfirmed">Always <see langword="true"/>: the period has to be confirmed by the data protection officer.</param>
/// <param name="Note">The legal note.</param>
public sealed record PrivacySettingsDto(int DsrDeadlineDays, int DefaultDeadlineDays, bool ToBeConfirmed, string Note)
{
    /// <summary>
    /// The legal note of the settings.
    /// </summary>
    public const string StandardNote = "Statutory answer period of data subject requests: 30 days is the default of the system (GDPR art. 12(3) one month, nLPD art. 25(7) 30 days). To be confirmed by the data protection officer or counsel.";

    /// <summary>
    /// Builds the settings for an answer period.
    /// </summary>
    /// <param name="days">The days in force.</param>
    /// <returns>The settings.</returns>
    public static PrivacySettingsDto For(int days) => new(days, PrivacyDeadlines.DefaultDeadlineDays, ToBeConfirmed: true, StandardNote);
}
