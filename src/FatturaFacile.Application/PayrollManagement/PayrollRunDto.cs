// <copyright file="PayrollRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A payroll run of a month; the detail also carries the payslips and the trail.</summary>
public sealed record PayrollRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month (1-12).</summary>
    public int Month { get; init; }

    /// <summary>Gets the country of the run.</summary>
    public string Country { get; init; } = "CH";

    /// <summary>Gets the currency of the run.</summary>
    public string Currency { get; init; } = "CHF";

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the payment day as yyyy-MM-dd.</summary>
    public string? PaymentDate { get; init; }

    /// <summary>Gets when the payslips were calculated.</summary>
    public DateTime? CalculatedAt { get; init; }

    /// <summary>Gets when the run was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets who approved the run.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when the run was closed.</summary>
    public DateTime? FinalizedAt { get; init; }

    /// <summary>Gets who closed the run.</summary>
    public Guid? FinalizedBy { get; init; }

    /// <summary>Gets when the run was reopened the last time.</summary>
    public DateTime? ReopenedAt { get; init; }

    /// <summary>Gets who reopened the run the last time.</summary>
    public Guid? ReopenedBy { get; init; }

    /// <summary>Gets the reason of the last reopening.</summary>
    public string? ReopenReason { get; init; }

    /// <summary>Gets how many times the run was reopened.</summary>
    public int ReopenCount { get; init; }

    /// <summary>Gets the number of payslips.</summary>
    public int EmployeesCount { get; init; }

    /// <summary>Gets the total of the gross salaries.</summary>
    public string TotalGross { get; init; } = "0.00";

    /// <summary>Gets the total of the net salaries.</summary>
    public string TotalNet { get; init; } = "0.00";

    /// <summary>Gets when the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the row was changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by all the companies.</summary>
    public bool IsGeneric { get; init; }

    /// <summary>Gets the payslips, in the detail of a run.</summary>
    public IReadOnlyList<PayrollPayslipDto>? Payslips { get; init; }

    /// <summary>Gets the trail of the run, in the detail of a run.</summary>
    public IReadOnlyList<PayrollRunEventDto>? Events { get; init; }
}
