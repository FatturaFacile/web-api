// <copyright file="IntercompanyTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A transaction link.
/// </summary>
public sealed record IntercompanyTransactionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the identifier shared by the two documents.</summary>
    public Guid PairId { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the issuing entity.</summary>
    public Guid SourceTenantId { get; init; }

    /// <summary>Gets the name of the issuing entity.</summary>
    public string SourceTenantName { get; init; } = string.Empty;

    /// <summary>Gets the issued document.</summary>
    public Guid SourceDocumentId { get; init; }

    /// <summary>Gets the number of the issued document.</summary>
    public string SourceDocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the receiving entity.</summary>
    public Guid MirrorTenantId { get; init; }

    /// <summary>Gets the name of the receiving entity.</summary>
    public string MirrorTenantName { get; init; } = string.Empty;

    /// <summary>Gets the mirror document.</summary>
    public Guid? MirrorDocumentId { get; init; }

    /// <summary>Gets the number of the mirror document.</summary>
    public string? MirrorDocumentNumber { get; init; }

    /// <summary>Gets the state of the mirror.</summary>
    public string? MirrorStatus { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the net amount.</summary>
    public string NetAmount { get; init; } = string.Empty;

    /// <summary>Gets the tax amount.</summary>
    public string TaxAmount { get; init; } = string.Empty;

    /// <summary>Gets the gross amount.</summary>
    public string GrossAmount { get; init; } = string.Empty;

    /// <summary>Gets the payment status.</summary>
    public string PaymentStatus { get; init; } = string.Empty;

    /// <summary>Gets the paid amount carried to the mirror.</summary>
    public string SyncedPaidAmount { get; init; } = string.Empty;

    /// <summary>Gets the paid amount that could not be carried.</summary>
    public string PaidVariance { get; init; } = string.Empty;

    /// <summary>Gets the date of the issued document.</summary>
    public DateOnly DocumentDate { get; init; }

    /// <summary>Gets the failure message.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the idempotency key.</summary>
    public string IdempotencyKey { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the log, present when a single transaction is read.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IntercompanySyncEventDto>? Events { get; init; }
}
