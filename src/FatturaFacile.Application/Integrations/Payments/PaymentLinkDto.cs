// <copyright file="PaymentLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>A payment link of an invoice.</summary>
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Returned as stored.")]
public sealed record PaymentLinkDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the payment method.</summary>
    public string? PaymentMethod { get; init; }

    /// <summary>Gets the reference at the provider.</summary>
    public string? ProviderReference { get; init; }

    /// <summary>Gets the payment page.</summary>
    public string? Url { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the booked payment.</summary>
    public Guid? PaymentId { get; init; }

    /// <summary>Gets when it was paid.</summary>
    public DateTime? PaidAt { get; init; }

    /// <summary>Gets why a person has to look at it.</summary>
    public string? ReviewReason { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
