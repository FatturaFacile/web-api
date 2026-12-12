// <copyright file="PalletCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A closed parcel to put on a pallet.
/// </summary>
/// <param name="Id">The parcel.</param>
/// <param name="OrderId">The sales order.</param>
/// <param name="WeightKg">The weight.</param>
/// <param name="LengthCm">The length.</param>
/// <param name="WidthCm">The width.</param>
/// <param name="HeightCm">The height.</param>
/// <param name="IsStackable">Whether something may stand on it.</param>
public sealed record PalletCandidate(Guid Id, Guid OrderId, decimal WeightKg, decimal? LengthCm, decimal? WidthCm, decimal? HeightCm, bool IsStackable);
