// <copyright file="UpdateLedgerSettingsCommandTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdateLedgerSettingsCommandTests
{
    [Fact]
    public void HasPolicyChange_IsFalseForAnEmptyCommand() =>
        Assert.False(new UpdateLedgerSettingsCommand().HasPolicyChange);

    [Fact]
    public void HasPolicyChange_IsFalseForPostingAccountsAlone() =>
        Assert.False(new UpdateLedgerSettingsCommand { PostingAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(new Dictionary<string, Guid?>(StringComparer.Ordinal)) }.HasPolicyChange);

    [Fact]
    public void HasPolicyChange_IsTrueWhenAnyPolicyFieldIsPresent()
    {
        Assert.True(new UpdateLedgerSettingsCommand { ManualJournalApprovalRequired = new Optional<bool?>(true) }.HasPolicyChange);
        Assert.True(new UpdateLedgerSettingsCommand { ManualJournalApprovalThreshold = new Optional<decimal?>(value: null) }.HasPolicyChange);
        Assert.True(new UpdateLedgerSettingsCommand { FxUnrealisedGainProvisionAccountId = new Optional<Guid?>(value: null) }.HasPolicyChange);
        Assert.True(new UpdateLedgerSettingsCommand { EnforceSwissImparityPrinciple = new Optional<bool?>(false) }.HasPolicyChange);
        Assert.True(new UpdateLedgerSettingsCommand { UnrealisedGainTreatment = new Optional<string?>(value: null) }.HasPolicyChange);
    }
}
