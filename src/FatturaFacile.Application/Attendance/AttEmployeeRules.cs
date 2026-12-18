// <copyright file="AttEmployeeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Attendance;

/// <summary>The labour rules of an employee: the working time profile of human resources, the attendance rules and the defaults of the company.</summary>
/// <param name="UserId">The person.</param>
/// <param name="StoredId">The stored attendance rules, null without.</param>
/// <param name="IsDefault">Whether neither profile was ever saved.</param>
/// <param name="Jurisdiction">The labour regime, CH or IT.</param>
/// <param name="RecordingMode">The recording mode (Detailed, Simplified or Waived).</param>
/// <param name="Regime">The recording regime of a Swiss employee, null for Italy.</param>
/// <param name="Canton">The canton that decides the public holidays.</param>
/// <param name="WeeklyContractualMinutes">The contractual week.</param>
/// <param name="DailyContractualMinutes">The contractual day.</param>
/// <param name="LegalMaxWeeklyMinutes">The legal weekly maximum.</param>
/// <param name="Extras">The attendance rules.</param>
/// <param name="GeolocationEnabled">Whether the position may be read at the punch.</param>
/// <param name="PrivacyNoticeAcknowledgedAt">The instant the privacy notice was accepted.</param>
/// <param name="AgreementDate">The day the agreement on the recording was signed.</param>
/// <param name="AnnualGrossSalaryChf">The annual gross salary in francs, null when unknown.</param>
public sealed record AttEmployeeRules(
    Guid UserId,
    Guid? StoredId,
    bool IsDefault,
    string Jurisdiction,
    string RecordingMode,
    string? Regime,
    string? Canton,
    int WeeklyContractualMinutes,
    int DailyContractualMinutes,
    int LegalMaxWeeklyMinutes,
    AttEmployeeProfile Extras,
    bool GeolocationEnabled,
    DateTime? PrivacyNoticeAcknowledgedAt,
    DateOnly? AgreementDate,
    decimal? AnnualGrossSalaryChf)
{
    /// <summary>Gets a value indicating whether the employee waived the recording (art. 73a OLL 1).</summary>
    public bool IsWaiver => string.Equals(Regime, AttRecordingRegimes.WaiverArt73a, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether the labour law is the Italian one.</summary>
    public bool IsItalian => string.Equals(Jurisdiction, AttJurisdictions.Italy, StringComparison.Ordinal);
}
