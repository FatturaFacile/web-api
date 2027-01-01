// <copyright file="DockSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The settings of the module.</summary>
/// <param name="GracePeriodMinutes">The grace period minutes.</param>
/// <param name="LateArrivalToleranceMinutes">The late arrival tolerance minutes.</param>
/// <param name="BookingLinkTtlHours">The booking link ttl hours.</param>
public sealed record DockSettingsDto(
    int GracePeriodMinutes, int LateArrivalToleranceMinutes, int BookingLinkTtlHours);
