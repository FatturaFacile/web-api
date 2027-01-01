// <copyright file="SeedRequirementsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a seeding.</summary>
/// <param name="Country">The country.</param>
public sealed record SeedRequirementsInput(string? Country);
