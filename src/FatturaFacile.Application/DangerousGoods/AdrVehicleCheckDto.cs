// <copyright file="AdrVehicleCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The outcome of the check of the vehicle.</summary>
/// <param name="Checked">Whether the check applies.</param>
/// <param name="Valid">Whether it passed.</param>
/// <param name="VehicleProfileId">The vehicle profile.</param>
public sealed record AdrVehicleCheckDto(bool Checked, bool? Valid, Guid? VehicleProfileId);
