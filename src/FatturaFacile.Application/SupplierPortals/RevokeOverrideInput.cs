// <copyright file="RevokeOverrideInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a revocation.</summary>
/// <param name="Reason">Why.</param>
public sealed record RevokeOverrideInput(string? Reason);
