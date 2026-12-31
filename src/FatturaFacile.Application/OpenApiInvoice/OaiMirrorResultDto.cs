// <copyright file="OaiMirrorResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The outcome of a mirror of a remote list.</summary>
/// <param name="Created">The rows added.</param>
/// <param name="Updated">The rows that were known.</param>
/// <param name="Pages">The remote pages read.</param>
public sealed record OaiMirrorResultDto(int Created, int Updated, int Pages)
{
    /// <summary>Gets the number of pages a reading of <see cref="OaiRemotePages"/> took.</summary>
    /// <param name="rows">The rows read.</param>
    /// <param name="maxPages">The most pages read.</param>
    /// <returns>The pages.</returns>
    public static int PagesRead(int rows, int maxPages) => Math.Min(Math.Max(1, maxPages), (rows / OaiRemotePages.Size) + 1);
}
