// <copyright file="OssXmlBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.UnitTests.TaxEngine;

/// <summary>Tests of the OSS / IOSS XML document.</summary>
public sealed class OssXmlBuilderTests
{
    /// <summary>A built document passes the schema; a wrong country does not; junk is reported.</summary>
    [Fact]
    public void Build_IsValidAgainstTheSchema()
    {
        var row = new TaxEngineOssReturn
        {
            RegimeType = OssRegimeTypes.Ioss,
            QuarterPeriod = "2026-Q2",
            PeriodStartDate = new DateOnly(2026, 4, 1),
            PeriodEndDate = new DateOnly(2026, 6, 30),
            TotalTaxableBaseEur = 10m,
            TotalOssVatPayableEur = 1.9m,
        };
        var line = new TaxEngineOssReturnLine { CountryIso2 = "DE", TaxCategory = TaxCategories.Standard, VatRateApplied = 19m, TaxableBaseEur = 10m, VatAmountEur = 1.9m, InvoiceCount = 1 };

        var xml = OssXmlBuilder.Build(row, [line], "IT01234567890", new DateTime(2026, 7, 1, 8, 0, 0, DateTimeKind.Utc));

        Assert.Empty(OssXmlBuilder.Validate(xml));
        Assert.NotEmpty(OssXmlBuilder.Validate(xml.Replace(">DE<", ">Germany<", StringComparison.Ordinal)));
        Assert.NotEmpty(OssXmlBuilder.Validate("not xml"));
        Assert.Equal("ioss_IT_2026Q2.xml", OssXmlBuilder.FileName(row));
    }
}
