// <copyright file="AllocationPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>A posting of the month as the allocation reads it.</summary>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="JobId">The job.</param>
/// <param name="NatureType">The nature.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record AllocationPosting(Guid? CostCenterId, Guid? JobId, string NatureType, decimal Amount, decimal Quantity);
