// <copyright file="ArubaMulticedenteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A company managed through the Aruba account.</summary>
public sealed record ArubaMulticedenteDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the identifier at Aruba.</summary>
    public string ArubaId { get; init; } = string.Empty;

    /// <summary>Gets the country of the company.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets the VAT number of the company.</summary>
    public string? VatCode { get; init; }

    /// <summary>Gets the name of the company.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the state at Aruba.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the space used, in kilobytes.</summary>
    public int? UsedSpaceKb { get; init; }

    /// <summary>Gets when Aruba created the company.</summary>
    public DateTime? ArubaCreatedAt { get; init; }

    /// <summary>Gets the last usage report of the company.</summary>
    public IReadOnlyDictionary<string, string?> Report { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets when the row was last aligned with Aruba.</summary>
    public DateTime? SyncedAt { get; init; }
}
