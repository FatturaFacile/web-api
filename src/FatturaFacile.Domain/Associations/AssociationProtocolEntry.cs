// <copyright file="AssociationProtocolEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A registration of the protocol of the correspondence, numbered per year. It is cancelled, never deleted.</summary>
public sealed class AssociationProtocolEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year of the number.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the sequence inside the year.</summary>
    public int SequentialNumber { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the direction: incoming, outgoing or internal.</summary>
    public string Direction { get; set; } = "incoming";

    /// <summary>Gets or sets the day of registration.</summary>
    public DateOnly RegisteredOn { get; set; }

    /// <summary>Gets or sets the date of the document.</summary>
    public DateOnly? DocumentDate { get; set; }

    /// <summary>Gets or sets the encrypted sender or recipient.</summary>
    public string CorrespondentProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string? Category { get; set; }

    /// <summary>Gets or sets the related meeting.</summary>
    public Guid? MeetingId { get; set; }

    /// <summary>Gets or sets the stored document.</summary>
    public string? Path { get; set; }

    /// <summary>Gets or sets the file name of the document.</summary>
    public string? OriginalName { get; set; }

    /// <summary>Gets or sets the MIME type of the document.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size of the document.</summary>
    public long? Size { get; set; }

    /// <summary>Gets or sets when the entry was cancelled.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets why the entry was cancelled.</summary>
    public string? CancellationReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
