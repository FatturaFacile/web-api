// <copyright file="PayrollPaymentBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A payment batch created for the salaries of a payroll run.</summary>
public sealed record PayrollPaymentBatchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the bank account the batch is paid from.</summary>
    public Guid BankAccountId { get; init; }

    /// <summary>Gets the reference of the batch.</summary>
    public string BatchReference { get; init; } = string.Empty;

    /// <summary>Gets the total amount.</summary>
    public string TotalAmount { get; init; } = "0.00";

    /// <summary>Gets the number of payments.</summary>
    public int ItemCount { get; init; }

    /// <summary>Gets the status of the batch.</summary>
    public string Status { get; init; } = string.Empty;
}
