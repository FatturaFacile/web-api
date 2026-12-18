// <copyright file="ExpenseReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>An expense report with its lines.</summary>
public sealed record ExpenseReportDto
{
    /// <summary>Gets the report.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the total.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the part to bill.</summary>
    public decimal BillableAmount { get; init; }

    /// <summary>Gets the part to reimburse.</summary>
    public decimal ReimbursableAmount { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets why the report was rejected.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets when it was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets when it was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets when it was paid.</summary>
    public DateTime? PaidAt { get; init; }

    /// <summary>Gets a value indicating whether the employee can still change it.</summary>
    public bool IsEditable { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<ExpenseItemDto> Items { get; init; } = [];
}
