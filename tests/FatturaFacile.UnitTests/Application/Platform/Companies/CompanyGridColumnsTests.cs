// <copyright file="CompanyGridColumnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Companies;

namespace FatturaFacile.UnitTests.Application.Platform.Companies;

public sealed class CompanyGridColumnsTests
{
    [Fact]
    public void Map_ExposesEveryCompanyColumn() =>
        Assert.Equal(
            ["id", "parent_company_id", "code", "legal_name", "trade_name", "vat_number", "tax_code", "country", "currency", "is_active", "name", "consolidation_method", "created_at"],
            CompanyGridColumns.Map.Columns.Select(c => c.Name));
}
