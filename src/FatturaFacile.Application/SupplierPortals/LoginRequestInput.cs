// <copyright file="LoginRequestInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a login request.</summary>
/// <param name="Email">The address.</param>
/// <param name="TenantId">The company.</param>
public sealed record LoginRequestInput(string? Email, Guid? TenantId);
