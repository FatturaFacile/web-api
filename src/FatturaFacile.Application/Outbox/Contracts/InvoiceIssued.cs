// <copyright file="InvoiceIssued.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox.Contracts;

/// <summary>Version 1 of "invoicing.invoice.issued". The aggregate is the invoice.</summary>
public sealed record InvoiceIssued : DomainEvent
{
    /// <summary>The event type.</summary>
    public const string Name = "invoicing.invoice.issued";

    /// <summary>The contract version.</summary>
    public const int ContractVersion = 1;

    /// <inheritdoc/>
    public override string EventType => Name;

    /// <inheritdoc/>
    public override int Version => ContractVersion;

    /// <summary>Gets the number printed on the invoice.</summary>
    public required string InvoiceNumber { get; init; }

    /// <summary>Gets the customer.</summary>
    public required Guid CustomerId { get; init; }

    /// <summary>Gets the ISO 4217 currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the gross total; negative for a credit note.</summary>
    public required decimal TotalAmount { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }
}
