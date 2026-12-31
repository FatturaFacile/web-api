// <copyright file="RecipientPaymentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A payment to post.</summary>
public sealed record RecipientPaymentInput
{
    /// <summary>Gets the recipient.</summary>
    public Guid? RecipientProfileId { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal? GrossAmount { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaymentDate { get; init; }

    /// <summary>Gets the service date.</summary>
    public DateOnly? ServiceDate { get; init; }

    /// <summary>Gets the document number; assigned when not set.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the payment reference.</summary>
    public string? PaymentReference { get; init; }

    /// <summary>Gets the days of the performance.</summary>
    public int? PerformanceDays { get; init; }

    /// <summary>Gets the documented acquisition expenses.</summary>
    public decimal? AcquisitionExpenses { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
