// <copyright file="AttRegime.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The labour regime of one employee.</summary>
/// <param name="Jurisdiction">The labour law, CH or IT.</param>
/// <param name="RecordingMode">How the time is recorded: Detailed, Simplified or Waived.</param>
/// <param name="GeolocationEnabled">Whether the position may be read at the punch.</param>
/// <param name="PrivacyNoticeAcknowledgedAt">When the employee accepted the privacy notice.</param>
public sealed record AttRegime(string Jurisdiction, string RecordingMode, bool GeolocationEnabled, DateTime? PrivacyNoticeAcknowledgedAt);
