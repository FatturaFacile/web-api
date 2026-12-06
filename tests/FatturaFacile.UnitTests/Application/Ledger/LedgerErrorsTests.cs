// <copyright file="LedgerErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerErrorsTests
{
    [Fact]
    public void NotFoundErrors_CarryTheirCodes()
    {
        Assert.Equal(LedgerErrors.AccountNotFound, LedgerErrors.AccountMissing().Code);
        Assert.Equal(LedgerErrors.MappingNotFound, LedgerErrors.MappingMissing().Code);
        Assert.Equal(LedgerErrors.ChartTemplateNotFound, LedgerErrors.TemplateMissing().Code);
    }

    [Fact]
    public void ConflictErrors_CarryTheCodeAndTheAccountCode()
    {
        var errors = new[]
        {
            (LedgerErrors.AccountTypeLocked, LedgerErrors.TypeLocked("1000")),
            (LedgerErrors.AccountCodeLocked, LedgerErrors.CodeLocked("1000")),
            (LedgerErrors.AccountHasPostings, LedgerErrors.HasPostings("1000")),
            (LedgerErrors.AccountHasSubAccounts, LedgerErrors.HasSubAccounts("1000")),
            (LedgerErrors.AccountIsDefaultPosting, LedgerErrors.IsDefaultPosting("1000")),
        };

        Assert.All(errors, pair =>
        {
            Assert.Equal(pair.Item1, pair.Item2.Code);
            Assert.Equal("1000", pair.Item2.Parameters["code"]);
            Assert.Contains("1000", pair.Item2.Message, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void ValidationErrors_NameTheirFields()
    {
        Assert.Contains(LedgerErrors.ParentField, LedgerErrors.ParentCycle().Errors.Keys);
        Assert.Contains("target_account_id", LedgerErrors.SelfMapping().Errors.Keys);
        Assert.Contains("target_account_code", LedgerErrors.DuplicateMapping().Errors.Keys);
        Assert.Contains("allocation_percentage", LedgerErrors.AllocationExceeded("fr_pcg").Errors.Keys);
        Assert.Contains("template", LedgerErrors.TemplateNotFound("fr_pcg").Errors.Keys);
    }
}
