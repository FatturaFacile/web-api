// <copyright file="PreservationItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A document kept in a preservation package.</summary>
public sealed record PreservationItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the package.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets the state of the package.</summary>
    public string? PackageStatus { get; init; }

    /// <summary>Gets the position of the item in the package.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the class of document.</summary>
    public string DocumentClass { get; init; } = string.Empty;

    /// <summary>Gets the file name.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the MIME type.</summary>
    public string? MimeType { get; init; }

    /// <summary>Gets the size of the file, in bytes.</summary>
    public long Size { get; init; }

    /// <summary>Gets the SHA-256 of the file.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary>Gets the type of the document.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? DocumentDate { get; init; }

    /// <summary>Gets the number of the document.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the name of the counterpart.</summary>
    public string? CounterpartName { get; init; }

    /// <summary>Gets the VAT number of the counterpart.</summary>
    public string? CounterpartVatNumber { get; init; }

    /// <summary>Gets the VAT number of the company.</summary>
    public string? OwnVatNumber { get; init; }

    /// <summary>Gets the kind of record the document comes from.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the record the document comes from.</summary>
    public Guid SourceId { get; init; }
}
