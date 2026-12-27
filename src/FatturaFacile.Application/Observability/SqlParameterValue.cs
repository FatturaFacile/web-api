// <copyright file="SqlParameterValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A parameter of a captured statement, kept only in memory to request its plan.</summary>
/// <param name="Name">The name.</param>
/// <param name="Value">The value.</param>
public sealed record SqlParameterValue(string Name, object? Value);
