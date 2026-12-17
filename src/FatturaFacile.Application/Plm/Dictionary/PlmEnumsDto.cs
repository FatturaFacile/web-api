// <copyright file="PlmEnumsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Dictionary;

/// <summary>The values of the PLM forms.</summary>
public sealed record PlmEnumsDto
{
    /// <summary>Gets the lifecycle states.</summary>
    public IReadOnlyList<string> LifecycleStates { get; init; } = [];

    /// <summary>Gets the workflow stages.</summary>
    public IReadOnlyList<string> WorkflowStages { get; init; } = [];

    /// <summary>Gets the change reasons.</summary>
    public IReadOnlyList<string> ChangeReasons { get; init; } = [];

    /// <summary>Gets the stock rules.</summary>
    public IReadOnlyList<string> StockDispositionRules { get; init; } = [];

    /// <summary>Gets the departments.</summary>
    public IReadOnlyList<string> ApprovalDepartments { get; init; } = [];

    /// <summary>Gets the CAD systems.</summary>
    public IReadOnlyList<string> CadSourceSystems { get; init; } = [];

    /// <summary>Gets the document categories.</summary>
    public IReadOnlyList<string> DocumentCategories { get; init; } = [];

    /// <summary>Gets the document statuses.</summary>
    public IReadOnlyList<string> DocumentStatuses { get; init; } = [];

    /// <summary>Gets the document extensions.</summary>
    public IReadOnlyList<string> DocumentExtensions { get; init; } = [];
}
