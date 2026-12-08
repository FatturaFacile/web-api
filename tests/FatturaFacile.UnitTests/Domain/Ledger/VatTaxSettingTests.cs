// <copyright file="VatTaxSettingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class VatTaxSettingTests
{
    [Fact]
    public void NewSetting_HasTheLaravelDefaults()
    {
        var setting = new VatTaxSetting();

        Assert.Null(setting.Periodicity);
        Assert.Equal("effective", setting.Regime);
        Assert.True(setting.CarryOverBelowMinimum);
        Assert.Equal("agreed", setting.MwstBasis);
        Assert.Equal(100m, setting.LipeProrataPercent);
        Assert.Equal(0m, setting.LipeAdvanceAmount);
        Assert.Empty(setting.OutputVatAccountIds);
        Assert.Empty(setting.InputVatAccountIds);
        Assert.Null(setting.FlatTaxRatesJson);
    }

    [Fact]
    public void Apply_ReplacesEveryAttributeAndToValuesReadsThemBack()
    {
        var setting = new VatTaxSetting();
        var settlement = Guid.NewGuid();
        var values = setting.ToValues() with
        {
            Periodicity = "quarterly",
            Regime = "net_tax_rate",
            SssRate1 = 5.555m,
            SssRate2 = 0m,
            FlatTaxRatesJson = "[1,2]",
            SettlementAccountId = settlement,
            OutputVatAccountIds = ["a", "b"],
            InputVatAccountIds = ["c"],
            DeclarantTaxCode = " AB12 ",
            DeclarantRoleCode = "1",
            CarryOverBelowMinimum = false,
            MwstBasis = "received",
            LipeProrataPercent = 50.005m,
            LipeAdvanceAmount = 10.125m,
        };

        setting.Apply(values);
        var read = setting.ToValues();

        Assert.Equal(("quarterly", "net_tax_rate", 5.56m, 0m), (read.Periodicity, read.Regime, read.SssRate1, read.SssRate2));
        Assert.Equal("[1,2]", read.FlatTaxRatesJson);
        Assert.Equal(settlement, read.SettlementAccountId);
        Assert.Equal(["a", "b"], read.OutputVatAccountIds);
        Assert.Equal(["c"], read.InputVatAccountIds);
        Assert.Equal(("AB12", "1", false, "received"), (read.DeclarantTaxCode, read.DeclarantRoleCode, read.CarryOverBelowMinimum, read.MwstBasis));
        Assert.Equal((50.01m, 10.13m), (read.LipeProrataPercent, read.LipeAdvanceAmount));
    }

    [Fact]
    public void Apply_ClearsWhatTheNewValuesLeaveOut()
    {
        var setting = new VatTaxSetting();
        setting.Apply(setting.ToValues() with { OutputVatAccountIds = ["a"], FlatTaxRatesJson = "[1]", SssRate1 = 1m });

        setting.Apply(setting.ToValues() with { OutputVatAccountIds = [], FlatTaxRatesJson = " ", SssRate1 = null });

        Assert.Empty(setting.OutputVatAccountIds);
        Assert.Null(setting.FlatTaxRatesJson);
        Assert.Null(setting.SssRate1);
    }

    [Fact]
    public void Apply_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new VatTaxSetting().Apply(null!));

    [Fact]
    public void Apply_RejectsAValueOutsideTheVocabulary()
    {
        var setting = new VatTaxSetting();
        var good = setting.ToValues();

        Assert.Throws<ArgumentException>(() => setting.Apply(good with { Periodicity = "weekly" }));
        Assert.Throws<ArgumentException>(() => setting.Apply(good with { Regime = "other" }));
        Assert.Throws<ArgumentException>(() => setting.Apply(good with { Regime = null! }));
        Assert.Throws<ArgumentException>(() => setting.Apply(good with { MwstBasis = "other" }));
    }

    [Fact]
    public void Apply_RejectsAnOutOfRangeNumber()
    {
        var setting = new VatTaxSetting();
        var good = setting.ToValues();

        Assert.Throws<ArgumentOutOfRangeException>(() => setting.Apply(good with { SssRate1 = -1m }));
        Assert.Throws<ArgumentOutOfRangeException>(() => setting.Apply(good with { SssRate2 = 20.01m }));
        Assert.Throws<ArgumentOutOfRangeException>(() => setting.Apply(good with { LipeProrataPercent = 100.01m }));
        Assert.Throws<ArgumentException>(() => setting.Apply(good with { LipeAdvanceAmount = -0.01m }));
    }

    [Fact]
    public void Apply_RejectsATooLongDeclarantCode()
    {
        var setting = new VatTaxSetting();
        var good = setting.ToValues();

        Assert.Throws<ArgumentOutOfRangeException>(() => setting.Apply(good with { DeclarantTaxCode = new string('A', 17) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => setting.Apply(good with { DeclarantRoleCode = "123" }));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var tenant = Guid.NewGuid();
        var setting = new VatTaxSetting();

        setting.AssignTenant(tenant);

        Assert.Equal(tenant, setting.TenantId);
    }

    [Fact]
    public void Apply_OfItsOwnValuesKeepsTheAccountLists()
    {
        var setting = new VatTaxSetting();
        setting.Apply(setting.ToValues() with { OutputVatAccountIds = ["a"], InputVatAccountIds = ["b"] });

        setting.Apply(setting.ToValues() with { MwstBasis = setting.MwstBasis });

        Assert.Equal(["a"], setting.OutputVatAccountIds);
        Assert.Equal(["b"], setting.InputVatAccountIds);
    }
}
