// <copyright file="BillingEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>One billing of a project.</summary>
public sealed record BillingEventDto
{
    /// <summary>Gets the event.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the milestone, certificate or contract of the event.</summary>
    public Guid? SourceReferenceId { get; init; }

    /// <summary>Gets the amount billed.</summary>
    public decimal BillingAmount { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the sales invoice.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets when the event was recorded.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Describes an event.</summary>
    /// <param name="entry">The event.</param>
    /// <returns>The description.</returns>
    public static BillingEventDto From(PrjBillingEvent entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new BillingEventDto
        {
            Id = entry.Id,
            EventType = entry.EventType,
            SourceReferenceId = entry.SourceReferenceId,
            BillingAmount = entry.BillingAmount,
            Status = entry.Status,
            InvoiceId = entry.InvoiceId,
            CreatedAt = entry.CreatedAt,
        };
    }
}
