// <copyright file="ParcelMeasure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The size and weight of a parcel.
/// </summary>
/// <param name="LengthCm">The length.</param>
/// <param name="WidthCm">The width.</param>
/// <param name="HeightCm">The height.</param>
/// <param name="TheoreticalWeightKg">The weight computed from the content.</param>
/// <param name="ActualWeightKg">The weighed weight.</param>
public sealed record ParcelMeasure(decimal? LengthCm, decimal? WidthCm, decimal? HeightCm, decimal TheoreticalWeightKg, decimal? ActualWeightKg);
