// <copyright file="RetentionEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>A movement of the guarantee retention.</summary>
public sealed record RetentionEntryDto
{
    /// <summary>Gets the movement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the certificate that withheld the amount.</summary>
    public Guid? SalCertificateId { get; init; }

    /// <summary>Gets the type: withheld or released.</summary>
    public string EntryType { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly EntryDate { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the billing event.</summary>
    public Guid? BillingEventId { get; init; }

    /// <summary>Describes a movement.</summary>
    /// <param name="entry">The movement.</param>
    /// <returns>The description.</returns>
    public static RetentionEntryDto From(PrjRetentionLedgerEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new RetentionEntryDto
        {
            Id = entry.Id,
            SalCertificateId = entry.SalCertificateId,
            EntryType = entry.EntryType,
            Amount = entry.Amount,
            EntryDate = entry.EntryDate,
            Reason = entry.Reason,
            BillingEventId = entry.BillingEventId,
        };
    }
}
