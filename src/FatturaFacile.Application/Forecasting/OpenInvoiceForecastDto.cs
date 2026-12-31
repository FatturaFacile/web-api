// <copyright file="OpenInvoiceForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The expected collection of an open invoice.</summary>
public sealed record OpenInvoiceForecastDto
{
    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the due date.</summary>
    public string DueDate { get; init; } = string.Empty;

    /// <summary>Gets the expected collection date.</summary>
    public string ExpectedCollectionDate { get; init; } = string.Empty;

    /// <summary>Gets the open amount.</summary>
    public decimal OpenAmount { get; init; }
}
