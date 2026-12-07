// <copyright file="ConsolidationErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationErrorsTests
{
    [Fact]
    public void NotFoundErrors_CarryTheirCodes()
    {
        Assert.Equal(ConsolidationErrors.GroupNotFound, ConsolidationErrors.MissingGroup().Code);
        Assert.Equal(ConsolidationErrors.MemberNotFound, ConsolidationErrors.MissingMember().Code);
        Assert.Equal(ConsolidationErrors.RelationNotFound, ConsolidationErrors.MissingRelation().Code);
        Assert.Equal(ConsolidationErrors.IntercompanyMappingNotFound, ConsolidationErrors.MissingIntercompanyMapping().Code);
        Assert.Equal(ConsolidationErrors.AccountMappingNotFound, ConsolidationErrors.MissingAccountMapping().Code);
        Assert.Equal(ConsolidationErrors.AcquisitionNotFound, ConsolidationErrors.MissingAcquisition().Code);
    }

    [Fact]
    public void Codes_AreTheTranslationKeys()
    {
        Assert.Equal("consolidation_group_not_found", ConsolidationErrors.GroupNotFound);
        Assert.Equal("consolidation_member_not_found", ConsolidationErrors.MemberNotFound);
        Assert.Equal("intercompany_relation_not_found", ConsolidationErrors.RelationNotFound);
        Assert.Equal("intercompany_mapping_not_found", ConsolidationErrors.IntercompanyMappingNotFound);
        Assert.Equal("consolidation_account_mapping_not_found", ConsolidationErrors.AccountMappingNotFound);
        Assert.Equal("consolidation_acquisition_not_found", ConsolidationErrors.AcquisitionNotFound);
    }

    [Fact]
    public void RunErrors_CarryTheirCodes()
    {
        Assert.Equal(ConsolidationErrors.RunNotFound, ConsolidationErrors.MissingRun().Code);
        Assert.Equal(ConsolidationErrors.DividendNotFound, ConsolidationErrors.MissingDividend().Code);
        Assert.Equal(ConsolidationErrors.TransactionNotFound, ConsolidationErrors.MissingTransaction().Code);
        Assert.Equal(ConsolidationErrors.RunLocked, ConsolidationErrors.LockedRun().Code);
        Assert.Equal(ConsolidationErrors.RunAlreadyLocked, ConsolidationErrors.AlreadyLockedRun().Code);
        Assert.Equal(ConsolidationErrors.GroupHasLockedRun, ConsolidationErrors.LockedRunInGroup().Code);
    }

    [Fact]
    public void RunCodes_AreTheTranslationKeys()
    {
        Assert.Equal("consolidation_run_not_found", ConsolidationErrors.RunNotFound);
        Assert.Equal("intragroup_dividend_not_found", ConsolidationErrors.DividendNotFound);
        Assert.Equal("intragroup_transaction_not_found", ConsolidationErrors.TransactionNotFound);
        Assert.Equal("consolidation_run_locked", ConsolidationErrors.RunLocked);
        Assert.Equal("consolidation_run_already_locked", ConsolidationErrors.RunAlreadyLocked);
        Assert.Equal("consolidation_group_has_locked_run", ConsolidationErrors.GroupHasLockedRun);
    }

    [Fact]
    public void Invalid_ReportsTheMessageUnderTheField()
    {
        var error = ConsolidationErrors.Invalid("name", ConsolidationErrors.NameTakenMessage);

        Assert.Equal([ConsolidationErrors.NameTakenMessage], error.Errors["name"]);
    }
}
