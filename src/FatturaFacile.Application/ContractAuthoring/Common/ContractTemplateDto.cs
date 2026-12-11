// <copyright file="ContractTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A contract template with its variables and its ordered clauses (Laravel "ContractTemplateResource").
/// </summary>
/// <param name="Id">The template.</param>
/// <param name="Name">The name.</param>
/// <param name="ContractKind">The kind of contract it applies to, or null for both.</param>
/// <param name="Status">The state: draft, active or archived.</param>
/// <param name="Variables">The declared variables.</param>
/// <param name="Clauses">The clauses in position order.</param>
/// <param name="CreatedAt">When the template was created.</param>
/// <param name="UpdatedAt">When the template last changed.</param>
public sealed record ContractTemplateDto(
    Guid Id,
    string Name,
    string? ContractKind,
    string Status,
    IReadOnlyList<ContractTemplateVariableDto> Variables,
    IReadOnlyList<ContractTemplateClauseDto> Clauses,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
