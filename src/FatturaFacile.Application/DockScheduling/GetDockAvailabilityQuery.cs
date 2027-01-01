// <copyright file="GetDockAvailabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dock availability.</summary>
/// <param name="Date">The date.</param>
/// <param name="LoadingDockId">The loading dock id.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="PalletCount">The pallet count.</param>
/// <param name="ParcelCount">The parcel count.</param>
/// <param name="RequiresColdChain">The requires cold chain.</param>
/// <param name="Equipment">The equipment.</param>
/// <param name="ExcludeAppointmentId">The exclude appointment id.</param>
public sealed record GetDockAvailabilityQuery(string? Date, Guid? LoadingDockId, Guid? WarehouseId, int? PalletCount, int? ParcelCount, bool RequiresColdChain, IReadOnlyList<string> Equipment, Guid? ExcludeAppointmentId) : IQuery<DockAvailabilityDto>;
