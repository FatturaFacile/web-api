// <copyright file="UpdateVatTaxSettingCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.TaxSettings;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdateVatTaxSettingCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsAnEmptyCommand() =>
        Assert.Empty(await ErrorsAsync(new UpdateVatTaxSettingCommand()));

    [Fact]
    public async Task Validate_AcceptsEveryField()
    {
        var account = _harness.AddAccount("2200");
        var command = new UpdateVatTaxSettingCommand
        {
            Periodicity = new Optional<string?>("monthly"),
            Regime = new Optional<string?>("effective"),
            SssRate1 = new Optional<decimal?>(20m),
            SssRate2 = new Optional<decimal?>(0m),
            FlatTaxRates = new Optional<JsonElement?>(JsonElement.Parse("{\"a\": 1, \"b\": \"2.5\"}")),
            FlatRateAdjustmentAccountId = new Optional<Guid?>(account.Id),
            AcquisitionTaxAccountId = new Optional<Guid?>(account.Id),
            OutputVatAccountIds = new Optional<IReadOnlyList<string>?>([account.Id.ToString()]),
            InputVatAccountIds = new Optional<IReadOnlyList<string>?>([account.Id.ToString()]),
            SettlementAccountId = new Optional<Guid?>(account.Id),
            InterestExpenseAccountId = new Optional<Guid?>(account.Id),
            DeclarantTaxCode = new Optional<string?>("AB12CD"),
            DeclarantRoleCode = new Optional<string?>("12"),
            CarryOverBelowMinimum = new Optional<bool?>(true),
            MwstBasis = new Optional<string?>("agreed"),
            LipeProrataPercent = new Optional<decimal?>(100m),
            LipeAdvanceAmount = new Optional<decimal?>(0m),
        };

        Assert.Empty(await ErrorsAsync(command));
    }

    [Fact]
    public async Task Validate_RejectsAValueOutsideTheVocabulary()
    {
        var command = new UpdateVatTaxSettingCommand
        {
            Periodicity = new Optional<string?>("weekly"),
            Regime = new Optional<string?>("other"),
            MwstBasis = new Optional<string?>("other"),
        };

        Assert.Equal(["mwst_basis", "periodicity", "regime"], (await ErrorsAsync(command)).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_KeepsTheNumbersInRange()
    {
        var command = new UpdateVatTaxSettingCommand
        {
            SssRate1 = new Optional<decimal?>(-1m),
            SssRate2 = new Optional<decimal?>(20.01m),
            LipeProrataPercent = new Optional<decimal?>(100.01m),
            LipeAdvanceAmount = new Optional<decimal?>(-0.01m),
        };

        Assert.Equal(["lipe_advance_amount", "lipe_prorata_percent", "sss_rate_1", "sss_rate_2"], (await ErrorsAsync(command)).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsANullCarryOverFlag() =>
        Assert.Equal(["carry_over_below_minimum"], await ErrorsAsync(new UpdateVatTaxSettingCommand { CarryOverBelowMinimum = new Optional<bool?>(value: null) }));

    [Fact]
    public async Task Validate_RejectsAccountsOfAnotherTenant()
    {
        var unknown = Guid.NewGuid();
        var command = new UpdateVatTaxSettingCommand
        {
            FlatRateAdjustmentAccountId = new Optional<Guid?>(unknown),
            AcquisitionTaxAccountId = new Optional<Guid?>(unknown),
            SettlementAccountId = new Optional<Guid?>(unknown),
            InterestExpenseAccountId = new Optional<Guid?>(unknown),
        };

        Assert.Equal(["acquisition_tax_account_id", "flat_rate_adjustment_account_id", "interest_expense_account_id", "settlement_account_id"], (await ErrorsAsync(command)).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_ChecksTheAccountLists()
    {
        var known = _harness.AddAccount("2200");
        var command = new UpdateVatTaxSettingCommand
        {
            OutputVatAccountIds = new Optional<IReadOnlyList<string>?>([known.Id.ToString(), "not-a-uuid", Guid.NewGuid().ToString()]),
            InputVatAccountIds = new Optional<IReadOnlyList<string>?>([Guid.NewGuid().ToString()]),
        };

        Assert.Equal(["input_vat_account_ids.0", "output_vat_account_ids.1", "output_vat_account_ids.2"], (await ErrorsAsync(command)).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_ChecksTheFlatTaxRates()
    {
        var map = new UpdateVatTaxSettingCommand { FlatTaxRates = new Optional<JsonElement?>(JsonElement.Parse("{\"low\": -1, \"high\": 21, \"text\": \"x\", \"flag\": true}")) };
        var list = new UpdateVatTaxSettingCommand { FlatTaxRates = new Optional<JsonElement?>(JsonElement.Parse("[5, 30, null]")) };

        Assert.Equal(["flat_tax_rates.flag", "flat_tax_rates.high", "flat_tax_rates.low", "flat_tax_rates.text"], (await ErrorsAsync(map)).Order(StringComparer.Ordinal));
        Assert.Equal(["flat_tax_rates.1", "flat_tax_rates.2"], (await ErrorsAsync(list)).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_ChecksTheDeclarant()
    {
        var command = new UpdateVatTaxSettingCommand
        {
            DeclarantTaxCode = new Optional<string?>("AB 12"),
            DeclarantRoleCode = new Optional<string?>("123"),
        };
        var tooLong = new UpdateVatTaxSettingCommand { DeclarantTaxCode = new Optional<string?>(new string('A', 17)) };

        Assert.Equal(["declarant_role_code", "declarant_tax_code"], (await ErrorsAsync(command)).Order(StringComparer.Ordinal));
        Assert.Equal(["declarant_tax_code"], await ErrorsAsync(tooLong));
    }

    private async Task<IReadOnlyList<string>> ErrorsAsync(UpdateVatTaxSettingCommand command)
    {
        var result = await new UpdateVatTaxSettingCommandValidator(_harness.Accounts).ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
