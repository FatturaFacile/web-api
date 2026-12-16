// <copyright file="CaseInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>An invoice under collection in a case.</summary>
public sealed record CaseInvoiceDto
{
    /// <summary>Gets the identifier of the row.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public string InvoiceNumber { get; init; } = string.Empty;

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueOn { get; init; }

    /// <summary>Gets the amount outstanding when last refreshed.</summary>
    public decimal OutstandingAmount { get; init; }
}
