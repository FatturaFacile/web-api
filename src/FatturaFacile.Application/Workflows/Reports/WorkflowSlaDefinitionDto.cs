// <copyright file="WorkflowSlaDefinitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The service level of one definition code.</summary>
public sealed record WorkflowSlaDefinitionDto : WorkflowSlaFiguresDto
{
    /// <summary>Gets the code.</summary>
    public string DefinitionCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string DefinitionName { get; init; } = string.Empty;
}
