// <copyright file="ArubaSimulatorTypesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The notifications the simulator can produce.</summary>
/// <param name="NotificationTypes">The types, see <see cref="Domain.ArubaEInvoicing.ArubaNotificationTypes"/>.</param>
public sealed record ArubaSimulatorTypesDto(IReadOnlyList<string> NotificationTypes);
