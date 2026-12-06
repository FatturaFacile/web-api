// <copyright file="UpdateLedgerSettingsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdateLedgerSettingsCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ChangesNothingForAnEmptyCommand()
    {
        var dto = await CreateHandler().Handle(new UpdateLedgerSettingsCommand(), CancellationToken.None);

        Assert.Empty(_harness.DefaultPostings.Items);
        Assert.Empty(_harness.LedgerSettings.Items);
        Assert.Equal(20, dto.PostingAccounts.Count);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_BindsARoleToAnAccountOfAnAcceptedType()
    {
        var revenue = _harness.AddAccount("4000", type: LedgerAccountTypes.Revenue);

        var dto = await CreateHandler().Handle(Roles((PostingAccountRoles.SalesRevenue, revenue.Id)), CancellationToken.None);

        var binding = Assert.Single(_harness.DefaultPostings.Items);
        Assert.Equal((PostingAccountRoles.SalesRevenue, revenue.Id), (binding.Role, binding.AccountId));
        Assert.Equal("4000", dto.PostingAccounts[PostingAccountRoles.SalesRevenue].AccountCode);
    }

    [Fact]
    public async Task Handle_ReplacesTheAccountOfARoleThatIsAlreadyBound()
    {
        var first = _harness.AddAccount("4000", type: LedgerAccountTypes.Revenue);
        var second = _harness.AddAccount("4100", type: LedgerAccountTypes.Revenue);
        _harness.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.SalesRevenue, first.Id));

        _ = await CreateHandler().Handle(Roles((PostingAccountRoles.SalesRevenue, second.Id)), CancellationToken.None);

        Assert.Equal(second.Id, Assert.Single(_harness.DefaultPostings.Items).AccountId);
    }

    [Fact]
    public async Task Handle_ClearsARoleWithANullAccount()
    {
        var revenue = _harness.AddAccount("4000", type: LedgerAccountTypes.Revenue);
        _harness.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.SalesRevenue, revenue.Id));

        _ = await CreateHandler().Handle(Roles((PostingAccountRoles.SalesRevenue, null)), CancellationToken.None);

        Assert.Empty(_harness.DefaultPostings.Items);
    }

    [Fact]
    public async Task Handle_ClearingARoleThatIsNotBoundIsHarmless()
    {
        _ = await CreateHandler().Handle(Roles((PostingAccountRoles.SalesRevenue, null)), CancellationToken.None);

        Assert.Empty(_harness.DefaultPostings.Items);
    }

    [Fact]
    public async Task Handle_RefusesAnAccountOfTheWrongType()
    {
        var asset = _harness.AddAccount("1000");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateHandler().Handle(Roles((PostingAccountRoles.SalesRevenue, asset.Id)), CancellationToken.None));

        Assert.Contains("posting_accounts.sales_revenue", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesAnAccountThatDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateHandler().Handle(Roles((PostingAccountRoles.Receivables, Guid.NewGuid())), CancellationToken.None));

        Assert.Contains("posting_accounts.receivables", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_CreatesTheSettingWithThePolicy()
    {
        var provision = _harness.AddAccount("2900", type: LedgerAccountTypes.Liability);
        var command = new UpdateLedgerSettingsCommand
        {
            ManualJournalApprovalRequired = new Optional<bool?>(true),
            ManualJournalApprovalThreshold = new Optional<decimal?>(500.5m),
            FxUnrealisedGainProvisionAccountId = new Optional<Guid?>(provision.Id),
            EnforceSwissImparityPrinciple = new Optional<bool?>(false),
            UnrealisedGainTreatment = new Optional<string?>(UnrealisedGainTreatments.Provision),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var setting = Assert.Single(_harness.LedgerSettings.Items);
        Assert.Equal((true, 500.5m, provision.Id, false, "provision"), (setting.ManualJournalApprovalRequired, setting.ManualJournalApprovalThreshold, setting.FxUnrealisedGainProvisionAccountId, setting.EnforceSwissImparityPrinciple, setting.UnrealisedGainTreatment));
        Assert.Equal("500.5000", dto.ManualJournalApprovalThreshold);
    }

    [Fact]
    public async Task Handle_ChangesOnlyThePolicyFieldsThatAreSentAndCanClearThem()
    {
        var provision = _harness.AddAccount("2900", type: LedgerAccountTypes.Liability);
        var setting = new LedgerSetting();
        setting.SetApprovalRequired(required: true);
        setting.SetApprovalThreshold(100m);
        setting.SetFxProvisionAccount(provision.Id);
        setting.SetGainTreatment(UnrealisedGainTreatments.Suppress);
        _harness.LedgerSettings.Items.Add(setting);
        var command = new UpdateLedgerSettingsCommand
        {
            ManualJournalApprovalThreshold = new Optional<decimal?>(value: null),
            FxUnrealisedGainProvisionAccountId = new Optional<Guid?>(value: null),
            UnrealisedGainTreatment = new Optional<string?>(value: null),
            ManualJournalApprovalRequired = new Optional<bool?>(value: null),
            EnforceSwissImparityPrinciple = new Optional<bool?>(value: null),
        };

        _ = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Single(_harness.LedgerSettings.Items);
        Assert.Null(setting.ManualJournalApprovalThreshold);
        Assert.Null(setting.FxUnrealisedGainProvisionAccountId);
        Assert.Null(setting.UnrealisedGainTreatment);
        Assert.False(setting.ManualJournalApprovalRequired);
        Assert.False(setting.EnforceSwissImparityPrinciple);
    }

    [Fact]
    public async Task Handle_RefusesAProvisionAccountOfTheWrongType()
    {
        var asset = _harness.AddAccount("1000");
        var command = new UpdateLedgerSettingsCommand { FxUnrealisedGainProvisionAccountId = new Optional<Guid?>(asset.Id) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreateHandler().Handle(command, CancellationToken.None));

        Assert.Contains("fx_unrealised_gain_provision_account_id", error.Errors.Keys);
        Assert.Empty(_harness.LedgerSettings.Items);
    }

    [Fact]
    public async Task Handle_RefusesAProvisionAccountThatDoesNotExist()
    {
        var command = new UpdateLedgerSettingsCommand { FxUnrealisedGainProvisionAccountId = new Optional<Guid?>(Guid.NewGuid()) };

        await Assert.ThrowsAsync<RequestValidationException>(() => CreateHandler().Handle(command, CancellationToken.None));
    }

    private static UpdateLedgerSettingsCommand Roles(params (string Role, Guid? Account)[] bindings) => new()
    {
        PostingAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(bindings.ToDictionary(b => b.Role, b => b.Account, StringComparer.Ordinal)),
    };

    private UpdateLedgerSettingsCommandHandler CreateHandler() =>
        new(_harness.DefaultPostings, _harness.LedgerSettings, _harness.Accounts, _harness.Composer, _harness.UnitOfWork.Object);
}
