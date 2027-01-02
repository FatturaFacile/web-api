// <copyright file="SupplierSecondFactorInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>The body of the second step of a sign-in.</summary>
/// <param name="SecondFactorToken">The token of the sign-in.</param>
/// <param name="Code">The code.</param>
public sealed record SupplierSecondFactorInput([property: JsonPropertyName("second_factor_token")] string? SecondFactorToken, string? Code);
