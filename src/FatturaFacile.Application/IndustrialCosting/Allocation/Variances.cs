// <copyright file="Variances.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>Standard versus actual of a cost center; positive is unfavorable.</summary>
/// <param name="Price">The spending variance.</param>
/// <param name="Efficiency">The efficiency variance.</param>
/// <param name="Volume">The idle capacity variance.</param>
/// <param name="ActualRate">The actual hourly rate.</param>
public sealed record Variances(decimal Price, decimal Efficiency, decimal Volume, decimal ActualRate);
