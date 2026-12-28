// <copyright file="EvaluateCustomFieldFormulaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Evaluates a formula against sample values.</summary>
/// <param name="EntityType">The entity.</param>
/// <param name="Expression">The formula.</param>
/// <param name="Context">The sample values.</param>
public sealed record EvaluateCustomFieldFormulaQuery(string? EntityType, string? Expression, JsonElement? Context) : IRequest<CustomFieldFormulaResultDto>;
