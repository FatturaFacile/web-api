// <copyright file="DischargeAllocationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// A lot named in a specific MRN discharge.
/// </summary>
/// <param name="MrnLotId">The lot.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="NetWeightKg">The net weight.</param>
public sealed record DischargeAllocationInput(Guid? MrnLotId, decimal? Quantity, decimal? NetWeightKg);
