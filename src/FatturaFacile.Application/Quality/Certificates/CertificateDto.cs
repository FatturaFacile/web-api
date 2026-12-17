// <copyright file="CertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>A certificate of an inspection.</summary>
public sealed record CertificateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the inspection.</summary>
    public Guid InspectionId { get; init; }

    /// <summary>Gets the EN 10204 type.</summary>
    public string CertificateType { get; init; } = string.Empty;

    /// <summary>Gets the language.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the size of the file.</summary>
    public long FileSize { get; init; }

    /// <summary>Gets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; init; }

    /// <summary>Gets the time of generation.</summary>
    public DateTime GeneratedAt { get; init; }
}
