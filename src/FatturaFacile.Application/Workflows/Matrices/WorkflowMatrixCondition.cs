// <copyright file="WorkflowMatrixCondition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>One condition of a matrix.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Field">The document attribute.</param>
/// <param name="Operator">The comparison.</param>
/// <param name="Value">The expected value.</param>
public sealed record WorkflowMatrixCondition(Guid Id, string Field, string Operator, JsonElement Value);
