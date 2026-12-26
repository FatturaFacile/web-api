// <copyright file="OverdueInvoiceDriverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>An overdue receivable that weighs on the projection.</summary>
public sealed record OverdueInvoiceDriverDto
{
    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public string InvoiceNumber { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the due date.</summary>
    public string DueDate { get; init; } = string.Empty;

    /// <summary>Gets the open amount.</summary>
    public decimal OpenAmount { get; init; }

    /// <summary>Gets the days past the due date.</summary>
    public int DaysOverdue { get; init; }
}
