// <copyright file="LoginRequestedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The answer to a login request, the same whether or not an account exists.</summary>
/// <param name="Status">The fixed status.</param>
/// <param name="ExpiresInSeconds">The code lifetime.</param>
public sealed record LoginRequestedDto(string Status, int ExpiresInSeconds);
