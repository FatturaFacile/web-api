// <copyright file="WorkflowMatrixConditionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>A condition as sent.</summary>
public sealed record WorkflowMatrixConditionInput
{
    /// <summary>Gets the field.</summary>
    public Optional<string?> Field { get; init; }

    /// <summary>Gets the operator.</summary>
    public Optional<string?> Operator { get; init; }

    /// <summary>Gets the value; it must be sent, null included.</summary>
    public Optional<JsonElement?> Value { get; init; }
}
