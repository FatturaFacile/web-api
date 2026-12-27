// <copyright file="SiemPaging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The paging of the SIEM lists.</summary>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 1 to 100.</param>
public sealed record SiemPaging(string? Page = null, string? PerPage = null)
{
    /// <summary>The default page size.</summary>
    public const int DefaultPerPage = 25;

    /// <summary>The largest page size.</summary>
    public const int MaxPerPage = 100;

    /// <summary>Gets the page number.</summary>
    public int Number => int.TryParse(Page, System.Globalization.CultureInfo.InvariantCulture, out var page) && page > 0 ? page : 1;

    /// <summary>Gets the size of a page.</summary>
    public int Size => int.TryParse(PerPage, System.Globalization.CultureInfo.InvariantCulture, out var size) && size > 0 ? Math.Min(size, MaxPerPage) : DefaultPerPage;
}
