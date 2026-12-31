// <copyright file="AbacConditionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>One attribute comparison.</summary>
/// <param name="Attribute">The attribute.</param>
/// <param name="Operator">The operator.</param>
/// <param name="Value">The compared value.</param>
public sealed record AbacConditionDto(string Attribute, string Operator, JsonElement Value);
