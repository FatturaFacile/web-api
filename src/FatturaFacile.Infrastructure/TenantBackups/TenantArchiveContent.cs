// <copyright file="TenantArchiveContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP007 // The content owns the parsed document and disposes it.

using System.Text.Json;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// The verified content of an archive: the tables of its data file, read in place from the parsed document.
/// </summary>
/// <param name="document">The parsed data file; disposed with this object.</param>
/// <param name="tables">The tables of the data file with the columns of their rows.</param>
public sealed class TenantArchiveContent(JsonDocument document, IReadOnlyDictionary<string, TenantArchiveTable> tables) : IDisposable
{
    /// <summary>Gets the tables of the data file.</summary>
    public IReadOnlyDictionary<string, TenantArchiveTable> Tables { get; } = tables;

    /// <inheritdoc/>
    public void Dispose() => document.Dispose();
}
