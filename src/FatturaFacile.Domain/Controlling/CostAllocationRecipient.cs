// <copyright file="CostAllocationRecipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Controlling;

/// <summary>A recipient of an overhead allocation rule.</summary>
/// <param name="Type">"cost_center" or "job".</param>
/// <param name="Id">The cost center or the job.</param>
/// <param name="Weight">A percentage for "fixed_percentage", else a static driver quantity (headcount, square meters, machine hours).</param>
public sealed record CostAllocationRecipient(string Type, Guid Id, decimal? Weight);
