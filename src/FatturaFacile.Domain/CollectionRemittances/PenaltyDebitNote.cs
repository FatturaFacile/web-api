// <copyright file="PenaltyDebitNote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>
/// The debit note that charges the costs of a returned collection, table "collection_penalty_debit_notes" (Laravel
/// "PenaltyDebitNote"). A draft until the invoicing engine issues it.
/// </summary>
/// <param name="customerId">The customer.</param>
/// <param name="noteNumber">The number.</param>
/// <param name="issueDate">The date.</param>
/// <param name="currency">The currency.</param>
/// <param name="amount">The amount.</param>
public sealed class PenaltyDebitNote(Guid customerId, string noteNumber, DateOnly issueDate, string currency, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a new note.</summary>
    public const string Draft = "DRAFT";

    /// <summary>The note was issued.</summary>
    public const string Issued = "ISSUED";

    /// <summary>The note was recovered.</summary>
    public const string Paid = "PAID";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>Gets the number.</summary>
    public string NoteNumber { get; } = noteNumber;

    /// <summary>Gets the date.</summary>
    public DateOnly IssueDate { get; private set; } = issueDate;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; } = currency;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; } = amount;

    /// <summary>Gets the invoice the costs belong to.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = Draft;

    /// <summary>Gets the description.</summary>
    public string? Description { get; private set; }

    /// <summary>Issues the note.</summary>
    /// <param name="date">The issue day.</param>
    public void Issue(DateOnly date)
    {
        IssueDate = date;
        Status = Issued;
    }

    /// <summary>Marks the note as recovered.</summary>
    public void MarkPaid() => Status = Paid;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Says what the note charges.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="description">The description.</param>
    public void Describe(Guid? invoiceId, string description)
    {
        InvoiceId = invoiceId;
        Description = description;
    }
}
