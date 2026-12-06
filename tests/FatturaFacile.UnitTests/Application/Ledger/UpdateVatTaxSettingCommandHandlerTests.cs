// <copyright file="UpdateVatTaxSettingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.TaxSettings;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdateVatTaxSettingCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    public UpdateVatTaxSettingCommandHandlerTests()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_CreatesTheSettingOnTheFirstUpdate()
    {
        var dto = await CreateHandler().Handle(new UpdateVatTaxSettingCommand { Periodicity = new Optional<string?>("monthly") }, CancellationToken.None);

        var setting = Assert.Single(_harness.VatSettings.Items);
        Assert.Equal("monthly", setting.Periodicity);
        Assert.Equal("monthly", dto.Periodicity);
        Assert.Equal("effective", dto.Regime);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ChangesEveryFieldThatIsSent()
    {
        var account = Guid.NewGuid();
        var other = Guid.NewGuid();
        var command = new UpdateVatTaxSettingCommand
        {
            Periodicity = new Optional<string?>("semiannual"),
            Regime = new Optional<string?>("flat_tax_rate"),
            SssRate1 = new Optional<decimal?>(3m),
            SssRate2 = new Optional<decimal?>(6m),
            FlatTaxRates = new Optional<JsonElement?>(JsonElement.Parse("[1.5, 2]")),
            FlatRateAdjustmentAccountId = new Optional<Guid?>(account),
            AcquisitionTaxAccountId = new Optional<Guid?>(account),
            OutputVatAccountIds = new Optional<IReadOnlyList<string>?>([account.ToString().ToUpperInvariant()]),
            InputVatAccountIds = new Optional<IReadOnlyList<string>?>([other.ToString()]),
            SettlementAccountId = new Optional<Guid?>(account),
            InterestExpenseAccountId = new Optional<Guid?>(other),
            DeclarantTaxCode = new Optional<string?>("AB12"),
            DeclarantRoleCode = new Optional<string?>("1"),
            CarryOverBelowMinimum = new Optional<bool?>(false),
            MwstBasis = new Optional<string?>("received"),
            LipeProrataPercent = new Optional<decimal?>(55m),
            LipeAdvanceAmount = new Optional<decimal?>(9m),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("semiannual", "flat_tax_rate", "3.00", "6.00", "[1.5, 2]"), (dto.Periodicity, dto.Regime, dto.SssRate1, dto.SssRate2, dto.FlatTaxRates));
        Assert.Equal([account.ToString()], dto.OutputVatAccountIds);
        Assert.Equal([other.ToString()], dto.InputVatAccountIds);
        Assert.Equal((account, account, account, other), (dto.FlatRateAdjustmentAccountId, dto.AcquisitionTaxAccountId, dto.SettlementAccountId, dto.InterestExpenseAccountId));
        Assert.Equal(("AB12", "1", false, "received", "55.00", "9.00"), (dto.DeclarantTaxCode, dto.DeclarantRoleCode, dto.CarryOverBelowMinimum, dto.MwstBasis, dto.LipeProrataPercent, dto.LipeAdvanceAmount));
    }

    [Fact]
    public async Task Handle_KeepsTheFieldsThatAreNotSent()
    {
        var setting = new VatTaxSetting();
        setting.Apply(setting.ToValues() with { Periodicity = "quarterly", DeclarantTaxCode = "KEEP", OutputVatAccountIds = ["a"], InputVatAccountIds = ["b"] });
        _harness.VatSettings.Items.Add(setting);

        var dto = await CreateHandler().Handle(new UpdateVatTaxSettingCommand { Regime = new Optional<string?>("net_tax_rate") }, CancellationToken.None);

        Assert.Equal(("quarterly", "KEEP", "net_tax_rate"), (dto.Periodicity, dto.DeclarantTaxCode, dto.Regime));
        Assert.Equal(["a"], dto.OutputVatAccountIds);
        Assert.Equal(["b"], dto.InputVatAccountIds);
        Assert.Single(_harness.VatSettings.Items);
    }

    [Fact]
    public async Task Handle_ClearsTheNullableFieldsAndRestoresTheDefaultsOfTheOthers()
    {
        var account = Guid.NewGuid();
        var setting = new VatTaxSetting();
        setting.Apply(setting.ToValues() with
        {
            Periodicity = "monthly",
            Regime = "net_tax_rate",
            SssRate1 = 1m,
            SssRate2 = 2m,
            FlatTaxRatesJson = "[1]",
            SettlementAccountId = account,
            OutputVatAccountIds = ["a"],
            InputVatAccountIds = ["b"],
            DeclarantTaxCode = "X",
            DeclarantRoleCode = "1",
            CarryOverBelowMinimum = false,
            MwstBasis = "received",
            LipeProrataPercent = 10m,
            LipeAdvanceAmount = 5m,
        });
        _harness.VatSettings.Items.Add(setting);
        var command = new UpdateVatTaxSettingCommand
        {
            Periodicity = new Optional<string?>(value: null),
            Regime = new Optional<string?>(value: null),
            SssRate1 = new Optional<decimal?>(value: null),
            SssRate2 = new Optional<decimal?>(value: null),
            FlatTaxRates = new Optional<JsonElement?>(value: null),
            SettlementAccountId = new Optional<Guid?>(value: null),
            OutputVatAccountIds = new Optional<IReadOnlyList<string>?>(value: null),
            InputVatAccountIds = new Optional<IReadOnlyList<string>?>(value: null),
            DeclarantTaxCode = new Optional<string?>(value: null),
            DeclarantRoleCode = new Optional<string?>(value: null),
            CarryOverBelowMinimum = new Optional<bool?>(value: null),
            MwstBasis = new Optional<string?>(value: null),
            LipeProrataPercent = new Optional<decimal?>(value: null),
            LipeAdvanceAmount = new Optional<decimal?>(value: null),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Null(dto.Periodicity);
        Assert.Equal(("effective", "agreed", "100.00", "5.00"), (dto.Regime, dto.MwstBasis, dto.LipeProrataPercent, dto.LipeAdvanceAmount));
        Assert.Null(dto.SssRate1);
        Assert.Equal("[]", dto.FlatTaxRates);
        Assert.Null(dto.SettlementAccountId);
        Assert.Empty(dto.OutputVatAccountIds);
        Assert.Empty(dto.InputVatAccountIds);
        Assert.Null(dto.DeclarantTaxCode);
        Assert.True(dto.CarryOverBelowMinimum);
    }

    [Fact]
    public async Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.Memberships.Items.Clear();
        _ = _harness.AddMembership(TenantRoles.Member);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new UpdateVatTaxSettingCommand(), CancellationToken.None));

        Assert.Empty(_harness.VatSettings.Items);
    }

    private UpdateVatTaxSettingCommandHandler CreateHandler() => new(_harness.VatSettings, _harness.Access, _harness.UnitOfWork.Object);
}
