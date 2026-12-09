// <copyright file="VatTaxSettingPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettings;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatTaxSettingPresenterTests
{
    [Fact]
    public void ToDto_DescribesTheDefaultsWhenNothingWasSaved()
    {
        var dto = VatTaxSettingPresenter.ToDto(setting: null);

        Assert.Null(dto.Periodicity);
        Assert.Equal(("effective", "agreed", "100.00", "0.00"), (dto.Regime, dto.MwstBasis, dto.LipeProrataPercent, dto.LipeAdvanceAmount));
        Assert.Equal("[]", dto.FlatTaxRates);
        Assert.True(dto.CarryOverBelowMinimum);
        Assert.Null(dto.SssRate1);
        Assert.Empty(dto.OutputVatAccountIds);
        Assert.Empty(dto.InputVatAccountIds);
    }

    [Fact]
    public void ToDto_FormatsTheStoredValues()
    {
        var settlement = Guid.NewGuid();
        var setting = new VatTaxSetting();
        setting.Apply(setting.ToValues() with
        {
            Periodicity = "monthly",
            SssRate1 = 4m,
            SssRate2 = 7.5m,
            FlatTaxRatesJson = /*lang=json,strict*/ "{\"a\":1}",
            SettlementAccountId = settlement,
            OutputVatAccountIds = ["x"],
            LipeProrataPercent = 80m,
            LipeAdvanceAmount = 12.5m,
        });

        var dto = VatTaxSettingPresenter.ToDto(setting);

        Assert.Equal(("monthly", "4.00", "7.50", /*lang=json,strict*/ "{\"a\":1}"), (dto.Periodicity, dto.SssRate1, dto.SssRate2, dto.FlatTaxRates));
        Assert.Equal(settlement, dto.SettlementAccountId);
        Assert.Equal(["x"], dto.OutputVatAccountIds);
        Assert.Equal(("80.00", "12.50"), (dto.LipeProrataPercent, dto.LipeAdvanceAmount));
    }
}
