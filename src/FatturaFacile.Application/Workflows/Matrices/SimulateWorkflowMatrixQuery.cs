// <copyright file="SimulateWorkflowMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>A dry run of the matrices; nothing is saved.</summary>
public sealed record SimulateWorkflowMatrixQuery : IQuery<WorkflowSimulationDto>
{
    /// <summary>Gets the subject type.</summary>
    public Optional<string?> SubjectType { get; init; }

    /// <summary>Gets an optional matrix to restrict to.</summary>
    public Optional<Guid?> MatrixId { get; init; }

    /// <summary>Gets the document attributes.</summary>
    public Optional<JsonElement?> Attributes { get; init; }
}
