// <copyright file="SupplierTwoFactorInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>The body of the second factor actions.</summary>
/// <param name="Method">"totp" or "email".</param>
/// <param name="Code">The code.</param>
public sealed record SupplierTwoFactorInput(string? Method, string? Code);
