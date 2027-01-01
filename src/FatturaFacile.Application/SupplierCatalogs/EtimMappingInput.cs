// <copyright file="EtimMappingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The fields of an ETIM mapping.</summary>
public sealed class EtimMappingInput
{
    /// <summary>Gets or sets the etim class code.</summary>
    public string? EtimClassCode { get; set; }

    /// <summary>Gets or sets the etim version.</summary>
    public string? EtimVersion { get; set; }

    /// <summary>Gets or sets the product category id.</summary>
    public Guid? ProductCategoryId { get; set; }

    /// <summary>Gets or sets a value indicating whether is active.</summary>
    public bool? IsActive { get; set; }
}
