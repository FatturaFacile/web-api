// <copyright file="AllocatedNumberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A number taken from a sequence.</summary>
public sealed record AllocatedNumberDto
{
    /// <summary>Gets the sequence.</summary>
    public Guid SequenceId { get; init; }

    /// <summary>Gets the branch.</summary>
    public Guid BranchId { get; init; }

    /// <summary>Gets the code of the branch.</summary>
    public string BranchCode { get; init; } = string.Empty;

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the progressive number.</summary>
    public int Number { get; init; }

    /// <summary>Gets the number as printed.</summary>
    public string FormattedNumber { get; init; } = string.Empty;

    /// <summary>Gets the date of the document.</summary>
    public DateOnly DocumentDate { get; init; }

    /// <summary>Gets the SDI series.</summary>
    public string? SdiSeriesCode { get; init; }

    /// <summary>Gets the FatturaPA document type, for Italian companies.</summary>
    public string? DocumentTypeCode { get; init; }

    /// <summary>Gets the code of the separate VAT activity.</summary>
    public string? ActivityCode { get; init; }
}
