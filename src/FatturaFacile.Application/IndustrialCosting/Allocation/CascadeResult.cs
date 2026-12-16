// <copyright file="CascadeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>The outcome of the secondary allocation.</summary>
/// <param name="Transfers">The transfers.</param>
/// <param name="Received">The amount received per center.</param>
/// <param name="Ceded">The amount passed on per center.</param>
/// <param name="Gross">The primary plus received amount per center.</param>
/// <param name="Net">The amount left per center.</param>
/// <param name="Unallocated">The service costs without any receiver.</param>
public sealed record CascadeResult(
    IReadOnlyList<CascadeTransfer> Transfers,
    IReadOnlyDictionary<Guid, decimal> Received,
    IReadOnlyDictionary<Guid, decimal> Ceded,
    IReadOnlyDictionary<Guid, decimal> Gross,
    IReadOnlyDictionary<Guid, decimal> Net,
    decimal Unallocated);
