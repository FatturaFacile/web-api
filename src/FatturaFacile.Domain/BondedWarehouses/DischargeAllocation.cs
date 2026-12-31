// <copyright file="DischargeAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// A lot named by the operator for a specific MRN discharge.
/// </summary>
/// <param name="MrnLotId">The lot.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="NetWeightKg">The net weight; proportional when omitted.</param>
public sealed record DischargeAllocation(Guid MrnLotId, decimal Quantity, decimal? NetWeightKg);
