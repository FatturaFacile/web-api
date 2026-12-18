// <copyright file="PayslipBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>A payslip batch.</summary>
public sealed record PayslipBatchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the legal entity.</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets who uploaded the file.</summary>
    public Guid? UploadedByUserId { get; init; }

    /// <summary>Gets the file name.</summary>
    public string OriginalFilename { get; init; } = string.Empty;

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public int? PeriodMonth { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the number of pages.</summary>
    public int TotalPages { get; init; }

    /// <summary>Gets the number of pages delivered.</summary>
    public int MatchedPages { get; init; }

    /// <summary>Gets the number of pages to assign.</summary>
    public int UnmatchedPages { get; init; }

    /// <summary>Gets the pages to assign.</summary>
    public IReadOnlyList<UnmatchedPageDto> UnmatchedPagesReport { get; init; } = [];

    /// <summary>Gets when the batch was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the documents of the batch; filled only when one batch is read.</summary>
    public IReadOnlyList<Dossier.DocumentDeliveryDto>? Deliveries { get; init; }
}
