// <copyright file="VerifyLoginInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a verification.</summary>
/// <param name="Email">The address.</param>
/// <param name="Code">The code.</param>
/// <param name="Token">The link token.</param>
public sealed record VerifyLoginInput(string? Email, string? Code, string? Token);
