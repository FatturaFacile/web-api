// <copyright file="DocumentDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>A document delivered to an employee.</summary>
public sealed record DocumentDeliveryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the batch.</summary>
    public Guid? BatchId { get; init; }

    /// <summary>Gets the type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public int? PeriodMonth { get; init; }

    /// <summary>Gets the file hash.</summary>
    public string FileHashSha256 { get; init; } = string.Empty;

    /// <summary>Gets the size.</summary>
    public long FileSizeBytes { get; init; }

    /// <summary>Gets how the employee was matched.</summary>
    public string MatchedIdentifierType { get; init; } = string.Empty;

    /// <summary>Gets when it was published.</summary>
    public DateTime? PublishedAt { get; init; }

    /// <summary>Gets when it was viewed.</summary>
    public DateTime? ViewedAt { get; init; }

    /// <summary>Gets when it was downloaded.</summary>
    public DateTime? DownloadedAt { get; init; }
}
