// <copyright file="AssociationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Reads the text values of the requests.</summary>
public static class AssociationInput
{
    private const string Format = "yyyy-MM-dd";

    /// <summary>Tells whether a value is absent or an ISO day.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when blank or a valid day.</returns>
    public static bool IsOptionalDay(string? value) => string.IsNullOrWhiteSpace(value) || Day(value) is not null;

    /// <summary>Parses an ISO day.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The day, <see langword="null"/> when blank or invalid.</returns>
    public static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Tells whether a value is absent or an identifier.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when blank or a GUID.</returns>
    public static bool IsOptionalId(string? value) => string.IsNullOrWhiteSpace(value) || Guid.TryParse(value, out _);

    /// <summary>Parses an identifier.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The identifier, <see langword="null"/> when blank or invalid.</returns>
    public static Guid? Id(string? value) => Guid.TryParse(value, out var id) ? id : null;

    /// <summary>Builds the storage path of an uploaded file, keeping only its extension.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="folder">The folder of the module.</param>
    /// <param name="fileName">The original file name.</param>
    /// <returns>The original name, shortened to the column size, and the relative path.</returns>
    public static (string Name, string Path) Upload(Guid? tenantId, string folder, string? fileName)
    {
        var name = System.IO.Path.GetFileName(fileName ?? string.Empty);
        var extension = System.IO.Path.GetExtension(name).ToLowerInvariant();
        return (name.Length > 255 ? name[^255..] : name, $"tenants/{tenantId:N}/associations/{folder}/{Guid.NewGuid():N}{extension}");
    }
}
