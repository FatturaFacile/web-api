// <copyright file="CompanyGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// The grid columns of the company list.
/// </summary>
public static class CompanyGridColumns
{
    /// <summary>
    /// Gets the column whitelist.
    /// </summary>
    public static GridColumnMap<Company> Map { get; } = new GridColumnMap<Company>()
        .Add("id", c => c.Id)
        .Add("parent_company_id", c => c.ParentCompanyId)
        .Add("code", c => c.Code)
        .Add("legal_name", c => c.LegalName)
        .Add("trade_name", c => c.TradeName)
        .Add("vat_number", c => c.VatNumber)
        .Add("tax_code", c => c.TaxCode)
        .Add("country", c => c.Country)
        .Add("currency", c => c.Currency)
        .Add("is_active", c => c.IsActive)
        .Add("name", c => c.LegalName)
        .Add("consolidation_method", c => c.ConsolidationMethod)
        .Add("created_at", c => c.CreatedAt);
}
