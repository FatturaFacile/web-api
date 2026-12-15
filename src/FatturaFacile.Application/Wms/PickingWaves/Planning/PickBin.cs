// <copyright file="PickBin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>The physical position of a bin.</summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The code.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="ZoneCode">The zone code.</param>
/// <param name="Aisle">The aisle code.</param>
/// <param name="WalkSequence">The pick sequence of the bin.</param>
/// <param name="X">The measured X.</param>
/// <param name="Y">The measured Y.</param>
/// <param name="Z">The measured height.</param>
public sealed record PickBin(Guid Id, string Code, string Barcode, Guid ZoneId, string ZoneCode, string Aisle, int? WalkSequence, double? X, double? Y, double? Z);
