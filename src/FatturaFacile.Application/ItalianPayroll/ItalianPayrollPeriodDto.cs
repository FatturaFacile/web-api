// <copyright file="ItalianPayrollPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>A month of Italian payroll.</summary>
public sealed record ItalianPayrollPeriodDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the legal entity (null for the whole company).</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets a value indicating whether the thirteenth month salary is paid in the month.</summary>
    public bool IncludeTredicesima { get; init; }

    /// <summary>Gets a value indicating whether the fourteenth month salary is paid in the month.</summary>
    public bool IncludeQuattordicesima { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the consultant format of the export.</summary>
    public string? ExportFormat { get; init; }

    /// <summary>Gets when the attendance was validated.</summary>
    public DateTime? ValidatedAt { get; init; }

    /// <summary>Gets when the attendance was exported.</summary>
    public DateTime? ExportedAt { get; init; }

    /// <summary>Gets when the salaries were paid.</summary>
    public DateTime? PaidAt { get; init; }

    /// <summary>Gets the report of the validation of the attendance.</summary>
    public JsonElement? ValidationReport { get; init; }

    /// <summary>Gets a value indicating whether the accounting figures of the month were imported.</summary>
    public bool AccountingImported { get; init; }
}
