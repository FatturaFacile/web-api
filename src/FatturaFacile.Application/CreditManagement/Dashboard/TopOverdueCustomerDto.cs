// <copyright file="TopOverdueCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>A customer with a large overdue amount, on the credit dashboard.</summary>
public sealed record TopOverdueCustomerDto
{
    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the overdue amount.</summary>
    public decimal OverdueAmount { get; init; }

    /// <summary>Gets the days past due of the oldest overdue receivable.</summary>
    public int MaxDaysOverdue { get; init; }
}
