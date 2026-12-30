// <copyright file="UpdateLedgerSettingsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdateLedgerSettingsCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsAnEmptyCommand() =>
        Assert.Empty(await ErrorsAsync(new UpdateLedgerSettingsCommand()));

    [Fact]
    public async Task Validate_AcceptsAFullCommand()
    {
        var account = _harness.AddAccount("4000", type: LedgerAccountTypes.Revenue);
        var command = new UpdateLedgerSettingsCommand
        {
            PostingAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(new Dictionary<string, Guid?>(StringComparer.Ordinal) { [PostingAccountRoles.SalesRevenue] = account.Id, [PostingAccountRoles.Payables] = null }),
            ManualJournalApprovalRequired = new Optional<bool?>(true),
            ManualJournalApprovalThreshold = new Optional<decimal?>(0m),
            FxUnrealisedGainProvisionAccountId = new Optional<Guid?>(account.Id),
            EnforceSwissImparityPrinciple = new Optional<bool?>(false),
            UnrealisedGainTreatment = new Optional<string?>("recognise"),
        };

        Assert.Empty(await ErrorsAsync(command));
    }

    [Fact]
    public async Task Validate_RejectsAKeyThatIsNotAPostingRole() =>
        Assert.Equal(["posting_accounts"], await ErrorsAsync(new UpdateLedgerSettingsCommand { HasUnknownPostingRoles = true }));

    [Fact]
    public async Task Validate_RejectsAnAccountOfAnotherTenant()
    {
        var command = new UpdateLedgerSettingsCommand
        {
            PostingAccounts = new Optional<IReadOnlyDictionary<string, Guid?>?>(new Dictionary<string, Guid?>(StringComparer.Ordinal) { [PostingAccountRoles.Receivables] = Guid.NewGuid() }),
        };

        Assert.Equal(["posting_accounts.receivables"], await ErrorsAsync(command));
    }

    [Fact]
    public async Task Validate_RejectsANullBooleanAndAnUnknownTreatment()
    {
        var command = new UpdateLedgerSettingsCommand
        {
            ManualJournalApprovalRequired = new Optional<bool?>(value: null),
            EnforceSwissImparityPrinciple = new Optional<bool?>(value: null),
            UnrealisedGainTreatment = new Optional<string?>("later"),
        };

        Assert.Equal(["enforce_swiss_imparity_principle", "manual_journal_approval_required", "unrealised_gain_treatment"], (await ErrorsAsync(command)).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100_000_000_000)]
    public async Task Validate_KeepsTheThresholdInRange(double threshold) =>
        Assert.Equal(["manual_journal_approval_threshold"], await ErrorsAsync(new UpdateLedgerSettingsCommand { ManualJournalApprovalThreshold = new Optional<decimal?>(Math.Round((decimal)threshold, 8, MidpointRounding.ToEven)) }));

    [Fact]
    public async Task Validate_RejectsAProvisionAccountOfAnotherTenant() =>
        Assert.Equal(["fx_unrealised_gain_provision_account_id"], await ErrorsAsync(new UpdateLedgerSettingsCommand { FxUnrealisedGainProvisionAccountId = new Optional<Guid?>(Guid.NewGuid()) }));

    private async Task<IReadOnlyList<string>> ErrorsAsync(UpdateLedgerSettingsCommand command)
    {
        var result = await new UpdateLedgerSettingsCommandValidator(_harness.Accounts).ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
