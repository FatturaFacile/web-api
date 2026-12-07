// <copyright file="UsTaxJurisdictionDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsTaxJurisdictionDtoTests
{
    [Fact]
    public void From_CopiesTheFieldsAndOrdersTheRatesLatestFirst()
    {
        var jurisdiction = new UsTaxJurisdiction("C-1", "Kern", "ca", "county", county: "Kern");
        var older = new UsTaxRate(jurisdiction.Id, 1m, new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31), appliesToShipping: false);
        var newer = new UsTaxRate(jurisdiction.Id, 2m, new DateOnly(2026, 1, 1), null, appliesToShipping: false);

        var dto = UsTaxJurisdictionDto.From(jurisdiction, [older, newer]);

        Assert.Equal((jurisdiction.Id, "C-1", "Kern", "CA", "county", "Kern", null, null, true), (dto.Id, dto.Code, dto.Name, dto.State, dto.Level, dto.County, dto.City, dto.ZipPrefix, dto.IsActive));
        Assert.Equal([newer.Id, older.Id], dto.Rates.Select(r => r.Id));
    }

    [Fact]
    public void From_RejectsMissingArguments()
    {
        var jurisdiction = new UsTaxJurisdiction("S", "S", "CA", "state");

        _ = Assert.Throws<ArgumentNullException>(() => UsTaxJurisdictionDto.From(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => UsTaxJurisdictionDto.From(jurisdiction, null!));
    }
}
