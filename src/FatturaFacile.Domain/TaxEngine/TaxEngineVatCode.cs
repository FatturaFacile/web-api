// <copyright file="TaxEngineVatCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>A VAT / MWST code of the tax engine ("tax_engine_vat_codes"); a row without tenant is shared reference data.</summary>
public sealed class TaxEngineVatCode : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code string; a company code replaces the shared one with the same string.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the ISO code of the jurisdiction.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the category, see <see cref="TaxCategories"/>.</summary>
    public string Category { get; set; } = TaxCategories.Standard;

    /// <summary>Gets or sets the preference among the codes of a country and category; the lowest wins.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets a value indicating whether the code is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the names by language, as a JSON object.</summary>
    public string Names { get; set; } = "{}";

    /// <summary>Gets or sets the mandatory invoice wordings by language, as a JSON object.</summary>
    public string Wordings { get; set; } = "{}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
