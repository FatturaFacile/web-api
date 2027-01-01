// <copyright file="UpdateDockSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to update dock settings.</summary>
/// <param name="GracePeriodMinutes">The grace period minutes.</param>
/// <param name="LateArrivalToleranceMinutes">The late arrival tolerance minutes.</param>
/// <param name="BookingLinkTtlHours">The booking link ttl hours.</param>
public sealed record UpdateDockSettingsCommand(int? GracePeriodMinutes, int? LateArrivalToleranceMinutes, int? BookingLinkTtlHours) : ICommand<DockSettingsDto>, ITransactionalRequest;
