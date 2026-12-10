// <copyright file="CpqFieldChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// The value of a field in two revisions.
/// </summary>
/// <param name="From">The value in the first revision.</param>
/// <param name="To">The value in the second revision.</param>
public sealed record CpqFieldChangeDto(JsonElement? From, JsonElement? To);
