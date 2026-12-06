// <copyright file="LedgerConstantsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class LedgerConstantsTests
{
    [Fact]
    public void AccountTypes_AreValidated()
    {
        Assert.All(LedgerAccountTypes.All, t => Assert.True(LedgerAccountTypes.IsValid(t)));
        Assert.False(LedgerAccountTypes.IsValid("bogus"));
        Assert.False(LedgerAccountTypes.IsValid(null));
    }

    [Fact]
    public void NormalBalances_AreValidated()
    {
        Assert.True(NormalBalances.IsValid(NormalBalances.Debit));
        Assert.True(NormalBalances.IsValid(NormalBalances.Credit));
        Assert.False(NormalBalances.IsValid("bogus"));
        Assert.False(NormalBalances.IsValid(null));
    }

    [Fact]
    public void ReportingClasses_AreValidated()
    {
        Assert.All(ReportingClasses.All, c => Assert.True(ReportingClasses.IsValid(c)));
        Assert.False(ReportingClasses.IsValid("bogus"));
        Assert.False(ReportingClasses.IsValid(null));
    }

    [Fact]
    public void MappingTypes_AreValidated()
    {
        Assert.All(MappingTypes.All, t => Assert.True(MappingTypes.IsValid(t)));
        Assert.False(MappingTypes.IsValid("bogus"));
        Assert.False(MappingTypes.IsValid(null));
    }

    [Fact]
    public void ChartTemplateKeys_AreKnown()
    {
        Assert.All(ChartTemplateKeys.All, k => Assert.True(ChartTemplateKeys.IsKnown(k)));
        Assert.False(ChartTemplateKeys.IsKnown("bogus"));
        Assert.False(ChartTemplateKeys.IsKnown(null));
    }
}
