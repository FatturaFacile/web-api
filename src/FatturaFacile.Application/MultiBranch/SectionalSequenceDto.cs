// <copyright file="SectionalSequenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A sectional sequence of a branch.</summary>
public sealed record SectionalSequenceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the branch.</summary>
    public Guid BranchId { get; init; }

    /// <summary>Gets the code of the branch.</summary>
    public string? BranchCode { get; init; }

    /// <summary>Gets the separate VAT activity.</summary>
    public Guid? SeparateVatActivityArt36Id { get; init; }

    /// <summary>Gets the code of the separate VAT activity.</summary>
    public string? ActivityCode { get; init; }

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the pattern.</summary>
    public string PrefixPattern { get; init; } = string.Empty;

    /// <summary>Gets the digits of the number.</summary>
    public int PaddingLength { get; init; }

    /// <summary>Gets the last number issued.</summary>
    public int CurrentLastNumber { get; init; }

    /// <summary>Gets the date of the newest document.</summary>
    public DateOnly? LastIssuedDocumentDate { get; init; }

    /// <summary>Gets a value indicating whether the chronological lock is on.</summary>
    public bool StrictChronologicalLock { get; init; }

    /// <summary>Gets the SDI series.</summary>
    public string? SdiSeriesCode { get; init; }

    /// <summary>Gets the last number as printed, when one was issued.</summary>
    public string? LastFormattedNumber { get; init; }

    /// <summary>Gets the next number as printed.</summary>
    public string? NextFormattedNumber { get; init; }

    /// <summary>Gets when the sequence was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
