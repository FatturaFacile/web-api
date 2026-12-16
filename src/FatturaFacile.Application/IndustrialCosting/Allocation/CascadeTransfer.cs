// <copyright file="CascadeTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>A cost passed from a center to another.</summary>
/// <param name="From">The supplying center.</param>
/// <param name="To">The receiving center.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Share">The share of the supplier.</param>
/// <param name="Step">The step of the waterfall.</param>
public sealed record CascadeTransfer(Guid From, Guid To, decimal Amount, decimal Share, int Step);
