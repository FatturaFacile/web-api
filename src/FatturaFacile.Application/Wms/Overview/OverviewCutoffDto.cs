// <copyright file="OverviewCutoffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// The daily cutoff of a carrier service.
/// </summary>
/// <param name="ServiceId">The carrier service.</param>
/// <param name="ServiceCode">The code of the service.</param>
/// <param name="ServiceName">The name of the service.</param>
/// <param name="CarrierName">The name of the carrier.</param>
/// <param name="CutoffTime">The cutoff ("HH:mm").</param>
/// <param name="SecondsRemaining">The seconds left until the cutoff today; null when it has passed.</param>
/// <param name="OpenShipments">The shipments of the service that are not dispatched yet.</param>
public sealed record OverviewCutoffDto(Guid ServiceId, string ServiceCode, string ServiceName, string? CarrierName, string CutoffTime, int? SecondsRemaining, int OpenShipments);
