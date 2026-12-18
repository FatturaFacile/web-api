// <copyright file="ClockSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>The geolocation and privacy state the clock screen needs (art. 4 L. 300/1970).</summary>
/// <param name="GeolocationEnabled">Whether the position of a clock event may be stored.</param>
/// <param name="PrivacyNoticeAcknowledged">Whether the employee acknowledged the privacy notice.</param>
public sealed record ClockSettingsDto(bool GeolocationEnabled, bool PrivacyNoticeAcknowledged);
