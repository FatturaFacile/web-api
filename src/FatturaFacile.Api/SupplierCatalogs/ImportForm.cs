// <copyright file="ImportForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.SupplierCatalogs;

/// <summary>The multipart form of an import.</summary>
public sealed class ImportForm
{
    /// <summary>Gets or sets the file.</summary>
    [FromForm(Name = "file")]
    public IFormFile? File { get; set; }

    /// <summary>Gets or sets the supplier id.</summary>
    [FromForm(Name = "supplier_id")]
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the format.</summary>
    [FromForm(Name = "format")]
    public string? Format { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    [FromForm(Name = "currency")]
    public string? Currency { get; set; }

    /// <summary>Gets or sets the diff threshold.</summary>
    [FromForm(Name = "diff_threshold")]
    public decimal? DiffThreshold { get; set; }

    /// <summary>Gets or sets the mapping.</summary>
    [FromForm(Name = "mapping")]
    public string? Mapping { get; set; }

    /// <summary>Gets or sets the options.</summary>
    [FromForm(Name = "options")]
    public string? Options { get; set; }
}
