// <copyright file="ValidationReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The validation of an XBRL instance. It checks structure and reconciliation, not the official taxonomy.</summary>
public sealed record ValidationReportDto
{
    /// <summary>Gets valid, warnings or invalid.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the taxonomy release.</summary>
    public string TaxonomyVersion { get; init; } = string.Empty;

    /// <summary>Gets the schema of the instance.</summary>
    public string EntryPoint { get; init; } = string.Empty;

    /// <summary>Gets the number of facts.</summary>
    public int Facts { get; init; }

    /// <summary>Gets the errors.</summary>
    public IReadOnlyList<ValidationIssueDto> Errors { get; init; } = [];

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<ValidationIssueDto> Warnings { get; init; } = [];

    /// <summary>Gets the notices.</summary>
    public IReadOnlyList<ValidationIssueDto> Info { get; init; } = [];

    /// <summary>Gets what was validated.</summary>
    public string Scope { get; init; } = "local_structure_and_reconciliation";

    /// <summary>Gets when.</summary>
    public DateTime ValidatedAt { get; init; }
}
