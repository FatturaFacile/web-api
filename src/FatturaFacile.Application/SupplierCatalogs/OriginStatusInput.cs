// <copyright file="OriginStatusInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The fields of a declared origin.</summary>
public sealed class OriginStatusInput
{
    /// <summary>Gets or sets the supplier id.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the item id.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the origin country.</summary>
    public string? OriginCountry { get; set; }

    /// <summary>Gets or sets the preferential status.</summary>
    public string? PreferentialStatus { get; set; }

    /// <summary>Gets or sets the agreement code.</summary>
    public string? AgreementCode { get; set; }

    /// <summary>Gets or sets the hs code.</summary>
    public string? HsCode { get; set; }

    /// <summary>Gets or sets the duty rate percent.</summary>
    public decimal? DutyRatePercent { get; set; }

    /// <summary>Gets or sets the preferential duty rate percent.</summary>
    public decimal? PreferentialDutyRatePercent { get; set; }

    /// <summary>Gets or sets the valid from.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }
}
