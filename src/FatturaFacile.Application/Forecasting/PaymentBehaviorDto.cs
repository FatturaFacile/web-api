// <copyright file="PaymentBehaviorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The payment behaviour of a customer with the expected collection of its open invoices.</summary>
public sealed record PaymentBehaviorDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the number of settled invoices.</summary>
    public int SampleSize { get; init; }

    /// <summary>Gets the average days late.</summary>
    public decimal AverageDaysLate { get; init; }

    /// <summary>Gets the standard deviation of the delay.</summary>
    public decimal StdDevDaysLate { get; init; }

    /// <summary>Gets the probability of paying on time.</summary>
    public decimal OnTimePaymentProbability { get; init; }

    /// <summary>Gets the days a collection is expected after the due date.</summary>
    public int PredictedCollectionDateOffsetDays { get; init; }

    /// <summary>Gets the risk tier.</summary>
    public string PaymentRiskTier { get; init; } = string.Empty;

    /// <summary>Gets when the model was trained.</summary>
    public DateTime? LastTrainedAt { get; init; }

    /// <summary>Gets the open invoices.</summary>
    public IReadOnlyList<OpenInvoiceForecastDto> OpenInvoices { get; init; } = [];
}
