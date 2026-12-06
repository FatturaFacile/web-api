// <copyright file="ToleranceRuleSettingsFactoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ToleranceRuleSettingsFactoryTests
{
    [Fact]
    public void Build_AppliesTheDefaultsAndTrimsTheText()
    {
        var settings = ToleranceRuleSettingsFactory.Build(new ToleranceRuleInput { Name = " Rule ", Scope = " tenant ", ItemCategory = " ", MatchType = string.Empty, Currency = " ", Notes = " " });

        Assert.Equal("Rule", settings.Name);
        Assert.Equal("tenant", settings.Scope);
        Assert.Null(settings.ItemCategory);
        Assert.Null(settings.MatchType);
        Assert.Null(settings.Currency);
        Assert.Null(settings.Notes);
        Assert.Equal(InvoiceMatchToleranceRule.DefaultPriority, settings.Priority);
        Assert.True(settings.IsActive);
        Assert.Equal(0m, settings.PriceTolerancePercent);
    }

    [Fact]
    public void Build_KeepsTheGivenValuesRounded()
    {
        var supplier = Guid.NewGuid();

        var settings = ToleranceRuleSettingsFactory.Build(new ToleranceRuleInput
        {
            Name = "R",
            Scope = "supplier",
            SupplierId = supplier,
            ItemCategory = " Steel ",
            MatchType = "3_way",
            Priority = 3,
            PriceTolerancePercent = 2.555m,
            PriceToleranceAmount = 1.005m,
            QuantityTolerancePercent = 1m,
            QuantityToleranceAmount = 0.12345m,
            Currency = " EUR ",
            IsActive = false,
            Notes = " Note ",
        });

        Assert.Equal(supplier, settings.SupplierId);
        Assert.Equal("Steel", settings.ItemCategory);
        Assert.Equal(2.56m, settings.PriceTolerancePercent);
        Assert.Equal(1.01m, settings.PriceToleranceAmount);
        Assert.Equal(0.1235m, settings.QuantityToleranceAmount);
        Assert.Equal("EUR", settings.Currency);
        Assert.False(settings.IsActive);
        Assert.Equal("Note", settings.Notes);
        Assert.Equal(3, settings.Priority);
    }

    [Fact]
    public void Build_RejectsANullInput() => _ = Assert.Throws<ArgumentNullException>(() => ToleranceRuleSettingsFactory.Build(null!));
}
