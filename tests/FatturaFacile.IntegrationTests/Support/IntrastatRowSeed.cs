// <copyright file="IntrastatRowSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A row of an invoice that the INTRASTAT tests store.</summary>
/// <param name="Description">The description.</param>
/// <param name="Total">The total of the row.</param>
/// <param name="Taric">The TARIC code, when the row is goods.</param>
/// <param name="Origin">The country of origin.</param>
public sealed record IntrastatRowSeed(string Description, decimal Total, string? Taric = null, string? Origin = null);
