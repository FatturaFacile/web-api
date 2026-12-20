// <copyright file="WithholdingStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The withholding tax statement of a period, open or closed.</summary>
public sealed record WithholdingStatementDto
{
    /// <summary>The status of a statement that was not closed.</summary>
    public const string Open = "open";

    /// <summary>Gets the identifier of the closed statement (null while it is open).</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the type of the period.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the number of the period inside the year.</summary>
    public int Period { get; init; }

    /// <summary>Gets the canton (null when all the cantons are included).</summary>
    public string? Canton { get; init; }

    /// <summary>Gets the status: open or closed.</summary>
    public string Status { get; init; } = Open;

    /// <summary>Gets when the statement was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the employees of the statement.</summary>
    public IReadOnlyList<PayrollFilingEmployeeDto> Employees { get; init; } = [];

    /// <summary>Gets the total gross salary.</summary>
    public string TotalGrossSalary { get; init; } = "0.00";

    /// <summary>Gets the total basis of the withholding tax.</summary>
    public string TotalWithholdingTaxBasis { get; init; } = "0.00";

    /// <summary>Gets the total withholding tax.</summary>
    public string TotalWithholdingTax { get; init; } = "0.00";
}
