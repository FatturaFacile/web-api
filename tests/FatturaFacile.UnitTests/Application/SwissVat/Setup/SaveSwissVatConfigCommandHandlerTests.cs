// <copyright file="SaveSwissVatConfigCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SaveSwissVatConfigCommandHandlerTests
{
    private readonly InMemoryRepository<SwissVatConfig> _configs = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public SaveSwissVatConfigCommandHandlerTests()
    {
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Handle_CreatesTheRowOnTheFirstSaveFromTheDefaults()
    {
        var dto = await Handler().Handle(Required() with { SssRatePrimary = Some<decimal?>(6.2m), Canton = Some<string?>("ZH"), GlAccounts = Some<JsonElement?>(JsonElement.Parse("[\"1170\"]")) }, CancellationToken.None);

        var stored = Assert.Single(_configs.Added);
        Assert.Equal(("saldosteuersatz", "received", "monthly", "6.20", "ZH", "chf_005", "10000.00"), (dto.AccountingMethod, dto.ConsiderationBasis, dto.ReportingFrequency, dto.SssRatePrimary, dto.Canton, dto.RoundingMode, dto.BezugsteuerThresholdChf));
        Assert.Equal("[\"1170\"]", stored.GlAccountsJson);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UpdatesTheStoredRowAndKeepsTheFieldsThatAreNotSent()
    {
        var config = new SwissVatConfig(SwissVatConfigValues.Defaults with { UidMwst = "CHE-1", SssRatePrimary = 6.2m, Canton = "ZH", GlAccountsJson = "[1]", AutoDetectBezugsteuer = false, BezugsteuerThresholdChf = 5m, DefaultCurrency = "EUR", RoundingMode = "standard_001" });
        _configs.Items.Add(config);

        var dto = await Handler().Handle(Required(), CancellationToken.None);

        Assert.Empty(_configs.Added);
        Assert.Equal((config.Id, "CHE-1", "6.20", "ZH", false, "5.00", "EUR", "standard_001"), (dto.Id, dto.UidMwst, dto.SssRatePrimary, dto.Canton, dto.AutoDetectBezugsteuer, dto.BezugsteuerThresholdChf, dto.DefaultCurrency, dto.RoundingMode));
        Assert.Equal("[1]", config.GlAccountsJson);
    }

    [Fact]
    public async Task Handle_ANullClearsTheNullableFieldsAndResetsTheOthersToTheirDefault()
    {
        var config = new SwissVatConfig(SwissVatConfigValues.Defaults with { UidMwst = "CHE-1", SssRatePrimary = 6.2m, SssRateSecondary = 1.3m, SssSectorPrimary = "a", SssSectorSecondary = "b", Canton = "ZH", GlAccountsJson = "[1]", AutoDetectBezugsteuer = false, BezugsteuerThresholdChf = 5m, DefaultCurrency = "EUR", RoundingMode = "standard_001" });
        _configs.Items.Add(config);

        _ = await Handler().Handle(
            Required() with
            {
                UidMwst = Some<string?>(null),
                SssRatePrimary = Some<decimal?>(null),
                SssRateSecondary = Some<decimal?>(null),
                SssSectorPrimary = Some<string?>(null),
                SssSectorSecondary = Some<string?>(null),
                Canton = Some<string?>(null),
                GlAccounts = Some<JsonElement?>(null),
                AutoDetectBezugsteuer = Some<bool?>(null),
                BezugsteuerThresholdChf = Some<decimal?>(null),
                DefaultCurrency = Some<string?>(null),
                RoundingMode = Some<string?>(null),
            },
            CancellationToken.None);

        Assert.Equal((null, null, null, null, null, null, null), (config.UidMwst, config.SssRatePrimary, config.SssRateSecondary, config.SssSectorPrimary, config.SssSectorSecondary, config.Canton, config.GlAccountsJson));
        Assert.Equal((true, 10000m, "CHF", "chf_005"), (config.AutoDetectBezugsteuer, config.BezugsteuerThresholdChf, config.DefaultCurrency, config.RoundingMode));
    }

    [Fact]
    public async Task Handle_ReplacesTheValuesThatAreSent()
    {
        var config = new SwissVatConfig(SwissVatConfigValues.Defaults);
        _configs.Items.Add(config);

        _ = await Handler().Handle(
            Required() with
            {
                UidMwst = Some<string?>("CHE-2"),
                SssRateSecondary = Some<decimal?>(1.3m),
                SssSectorPrimary = Some<string?>("a"),
                SssSectorSecondary = Some<string?>("b"),
                AutoDetectBezugsteuer = Some<bool?>(false),
                BezugsteuerThresholdChf = Some<decimal?>(7m),
                DefaultCurrency = Some<string?>("eur"),
                RoundingMode = Some<string?>("standard_001"),
            },
            CancellationToken.None);

        Assert.Equal(("CHE-2", 1.3m, "a", "b", false, 7m, "EUR", "standard_001"), (config.UidMwst, config.SssRateSecondary, config.SssSectorPrimary, config.SssSectorSecondary, config.AutoDetectBezugsteuer, config.BezugsteuerThresholdChf, config.DefaultCurrency, config.RoundingMode));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveSwissVatConfigCommand Required() => new()
    {
        AccountingMethod = Some<string?>("saldosteuersatz"),
        ConsiderationBasis = Some<string?>("received"),
        ReportingFrequency = Some<string?>("monthly"),
    };

    private SaveSwissVatConfigCommandHandler Handler() => new(new SwissVatConfigProvider(_configs), _configs, _unitOfWork.Object);
}
