// <copyright file="CatalogImportInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>An uploaded price list or discount file.</summary>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The content.</param>
/// <param name="Format">The format.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DiffThreshold">The diff threshold.</param>
/// <param name="Options">The options.</param>
public sealed record CatalogImportInput(
    Guid? SupplierId,
    string FileName,
    ReadOnlyMemory<byte> Content,
    string? Format,
    string? Currency,
    decimal? DiffThreshold,
    CatalogParseOptions Options);
