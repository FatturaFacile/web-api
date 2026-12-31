// <copyright file="ProtocolEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>A registration of the protocol of the correspondence; the storage path of its document is never exposed.</summary>
public sealed record ProtocolEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the year of the number.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the sequence inside the year.</summary>
    public int SequentialNumber { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the day of registration.</summary>
    public DateOnly RegisteredOn { get; init; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? DocumentDate { get; init; }

    /// <summary>Gets the sender or recipient.</summary>
    public string? Correspondent { get; init; }

    /// <summary>Gets the subject.</summary>
    public string Subject { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the related meeting.</summary>
    public Guid? MeetingId { get; init; }

    /// <summary>Gets the file name of the document.</summary>
    public string? OriginalName { get; init; }

    /// <summary>Gets the MIME type of the document.</summary>
    public string? MimeType { get; init; }

    /// <summary>Gets the size of the document.</summary>
    public long? Size { get; init; }

    /// <summary>Gets when the entry was cancelled.</summary>
    public DateTime? CancelledAt { get; init; }

    /// <summary>Gets why the entry was cancelled.</summary>
    public string? CancellationReason { get; init; }
}
