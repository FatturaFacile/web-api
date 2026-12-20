// <copyright file="CatalogueParameterRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Bounds and default value of an integer catalogue query parameter.
/// </summary>
/// <param name="Min">The inclusive minimum value.</param>
/// <param name="Max">The inclusive maximum value.</param>
/// <param name="Default">The default value used when the parameter is absent or out of bounds.</param>
public sealed record CatalogueParameterRule(int Min, int Max, int Default);
