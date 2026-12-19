// <copyright file="SalaryDeclarationValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The outcome of the check of a salary declaration.</summary>
public sealed record SalaryDeclarationValidationDto
{
    /// <summary>Gets a value indicating whether the document has no problems.</summary>
    public bool Valid { get; init; }

    /// <summary>Gets the version the document declares.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the problems found.</summary>
    public IReadOnlyList<SalaryDeclarationIssueDto> Errors { get; init; } = [];
}
