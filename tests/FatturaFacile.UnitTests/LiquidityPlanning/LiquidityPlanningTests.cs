// <copyright file="LiquidityPlanningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.ManualItems;
using FatturaFacile.Application.LiquidityPlanning.Scenarios;
using FatturaFacile.Application.LiquidityPlanning.Settings;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.LiquidityPlanning;

/// <summary>The levers, the forms, the settings defaults and the maps of the liquidity planning module.</summary>
public sealed class LiquidityPlanningTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<LiquidityPlanningMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<LiquidityPlanningMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void Levers_AreNeutral_WhenNothingIsSet()
    {
        Assert.True(new Levers().IsNeutral);
        Assert.True(Levers.From(input: null).IsNeutral);
        Assert.True(Levers.FromJson(json: null).IsNeutral);
        Assert.True(Levers.FromJson("  ").IsNeutral);
        Assert.True(Levers.FromJson("[1,2]").IsNeutral);
        Assert.Equal(100, Levers.FromJson("{}").CollectionDelaySharePercent);
        Assert.False(new Levers { RawMaterialIncreasePercent = 1m }.IsNeutral);
    }

    [Fact]
    public void Levers_AreClampedToTheirRange()
    {
        var levers = Levers.From(new LeversInput
        {
            CollectionDelayDays = new Optional<int?>(900),
            CollectionDelaySharePercent = new Optional<int?>(-4),
            InflowChangePercent = new Optional<decimal?>(-500m),
            OutflowChangePercent = new Optional<decimal?>(500m),
            RawMaterialIncreasePercent = new Optional<decimal?>(-1m),
            CapexAccelerationDays = new Optional<int?>(4000),
            CapexChangePercent = new Optional<decimal?>(12.345m),
            AdditionalFinancingAmount = new Optional<decimal?>(-9m),
            AdditionalFinancingDate = new Optional<DateOnly?>(new DateOnly(2027, 2, 3)),
        });

        Assert.Equal((180, 0, "-100.00", "300.00", "0.00", 365, "12.35", "0.00", "2027-02-03"), (levers.CollectionDelayDays, levers.CollectionDelaySharePercent, LiquidityFormat.Money(levers.InflowChangePercent), LiquidityFormat.Money(levers.OutflowChangePercent), LiquidityFormat.Money(levers.RawMaterialIncreasePercent), levers.CapexAccelerationDays, LiquidityFormat.Money(levers.CapexChangePercent), LiquidityFormat.Money(levers.AdditionalFinancingAmount), levers.AdditionalFinancingDate!.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void Levers_KeepTheDefaultShare_WhenTheFormLeavesItOut()
    {
        var levers = Levers.From(new LeversInput { CollectionDelayDays = new Optional<int?>(30) });

        Assert.Equal(100, levers.CollectionDelaySharePercent);
        Assert.False(levers.IsNeutral);
    }

    [Fact]
    public void Levers_RoundTripThroughTheStoredJson()
    {
        var original = new Levers { CollectionDelayDays = 30, CollectionDelaySharePercent = 20, OutflowChangePercent = 5.5m, AdditionalFinancingAmount = 1000m, AdditionalFinancingDate = new DateOnly(2027, 1, 31) };

        var json = original.ToJson();
        var restored = Levers.FromJson(json);

        Assert.Contains("\"collection_delay_days\":30", json, StringComparison.Ordinal);
        Assert.Contains("\"additional_financing_date\":\"2027-01-31\"", json, StringComparison.Ordinal);
        Assert.Equal(original, restored);
        Assert.Equal("5.50", original.ToDto().OutflowChangePercent);
    }

    [Fact]
    public void Levers_ReadTheLaravelRows_Leniently()
    {
        var levers = Levers.FromJson(/*lang=json,strict*/ """{"collection_delay_days":"45","collection_delay_share_percent":250,"inflow_change_percent":"abc","outflow_change_percent":true,"raw_material_increase_percent":"15.00","capex_acceleration_days":12.9,"additional_financing_amount":"2500.5","additional_financing_date":"not a date"}""");

        Assert.Equal(45, levers.CollectionDelayDays);
        Assert.Equal(100, levers.CollectionDelaySharePercent);
        Assert.Equal(0m, levers.InflowChangePercent);
        Assert.Equal(0m, levers.OutflowChangePercent);
        Assert.Equal(15m, levers.RawMaterialIncreasePercent);
        Assert.Equal(12, levers.CapexAccelerationDays);
        Assert.Equal(2500.5m, levers.AdditionalFinancingAmount);
        Assert.Null(levers.AdditionalFinancingDate);
    }

    [Fact]
    public void LeversInput_IsEmpty_UntilALeverIsSent()
    {
        Assert.True(new LeversInput().IsEmpty);
        Assert.False(new LeversInput { AdditionalFinancingDate = new Optional<DateOnly?>(value: null) }.IsEmpty);
    }

    [Fact]
    public void Presets_AreTheThreeBuiltInOnes()
    {
        var presets = ScenarioPreset.All;

        Assert.Equal(["collection_delay_20", "raw_material_spike", "capex_acceleration"], presets.Select(p => p.Code));
        Assert.Equal("lpApi.preset.collection_delay_20.name", presets[0].NameKey);
        Assert.Equal("lpApi.preset.capex_acceleration.description", presets[2].DescriptionKey);
        Assert.All(presets, p => Assert.False(p.Levers.IsNeutral));
    }

    [Fact]
    public async Task PresetsHandler_ListsThePresetsWithTheirLevers()
    {
        var result = await new ListScenarioPresetsQueryHandler().Handle(new ListScenarioPresetsQuery(), CancellationToken.None);

        Assert.Equal(3, result.Count);
        Assert.Equal("15.00", result[1].Levers.RawMaterialIncreasePercent);
        Assert.Equal(90, result[2].Levers.CapexAccelerationDays);
    }

    [Fact]
    public void Format_WritesAmountsWithTwoDecimals()
    {
        Assert.Equal("1234.50", LiquidityFormat.Money(1234.5m));
        Assert.Equal("0.01", LiquidityFormat.Money(0.005m));
        Assert.Equal("-0.01", LiquidityFormat.Money(-0.005m));
        Assert.Null(LiquidityFormat.OptionalMoney(value: null));
        Assert.Equal("3.00", LiquidityFormat.OptionalMoney(3m));
        Assert.Equal(2.35m, LiquidityFormat.Round2(2.345m));
        Assert.Null(LiquidityFormat.Round2(value: null));
        Assert.Equal(2.35m, LiquidityFormat.Round2((decimal?)2.345m));
    }

    [Fact]
    public void Format_ReadsAndWritesTheJsonColumns()
    {
        Assert.Empty(LiquidityFormat.Emails(json: null));
        Assert.Empty(LiquidityFormat.Emails("{}"));
        Assert.Equal(["a@x.test", "b@x.test"], LiquidityFormat.Emails("""["a@x.test", 4, "b@x.test"]"""));
        Assert.Equal("""["a@x.test","b@x.test"]""", LiquidityFormat.EmailsJson(["a@x.test", "b@x.test", "a@x.test"]));
        Assert.Empty(LiquidityFormat.AlertParams(json: null));
        Assert.Empty(LiquidityFormat.AlertParams("[1]"));
        var values = LiquidityFormat.AlertParams(/*lang=json,strict*/ """{"amount":"-12.00","days":3}""");
        Assert.Equal("-12.00", values["amount"].GetString());
        Assert.Equal(3, values["days"].GetInt32());
    }

    [Fact]
    public void Mapping_WritesTheSettingsAsStrings()
    {
        var settings = new LiquiditySettings
        {
            Jurisdiction = "CH",
            ShareCapital = 100_000m,
            MinimumLiquidity = 5000m,
            NotifyEmailsJson = """["cfo@x.test"]""",
            PayrollMonthlyOverride = 12000.5m,
        };

        var dto = Mapper.Map<LiquiditySettingsDto>(settings);

        Assert.Equal(("CH", "100000.00", "5000.00", "1.00", "1.20", "3.50", "12000.50", 27), (dto.Jurisdiction, dto.ShareCapital, dto.MinimumLiquidity, dto.DscrCriticalThreshold, dto.DscrWarningThreshold, dto.MaxPfnEbitda, dto.PayrollMonthlyOverride, dto.PayrollPayDay));
        Assert.Null(dto.LegalMinimumCapital);
        Assert.Equal(["cfo@x.test"], dto.NotifyEmails);
        Assert.Null(dto.EbitdaOverride);
        Assert.Null(dto.NetEquityOverride);
        Assert.Null(dto.TaxMonthlyEstimate);
    }

    [Fact]
    public void Mapping_ReadsTheStoredScenarioAlertAndItem()
    {
        var scenario = Mapper.Map<WhatIfScenarioDto>(new WhatIfScenario { Name = "Stress", LeversJson = new Levers { CollectionDelayDays = 10 }.ToJson() });
        var alert = Mapper.Map<LiquidityAlertDto>(new LiquidityAlert { Type = "dscr_below_threshold", ParamsJson = /*lang=json,strict*/ """{"value":"0.80"}""" });
        var bare = Mapper.Map<LiquidityAlertDto>(new LiquidityAlert());
        var item = Mapper.Map<ManualItemDto>(new ForecastManualItem { Amount = 10.5m });

        Assert.Equal(10, scenario.Levers.CollectionDelayDays);
        Assert.Equal("0.80", alert.Params["value"].GetString());
        Assert.Empty(bare.Params);
        Assert.Equal("10.50", item.Amount);
    }

    [Fact]
    public void Lookups_ListTheClosedValues()
    {
        Assert.Equal(12, LiquidityLookups.Categories.Count);
        Assert.Contains("other", LiquidityLookups.Categories);
        Assert.Equal(["certain", "probable", "estimated"], LiquidityLookups.Tiers);
        Assert.Equal(["inflow", "outflow"], LiquidityLookups.Directions);
        Assert.Equal(5, LiquidityLookups.Frequencies.Count);
        Assert.Equal(["CH", "IT"], LiquidityLookups.Jurisdictions);
        Assert.Equal(["open", "acknowledged", "resolved"], LiquidityAlertStatuses.All);
    }

    [Fact]
    public void ManualItemRules_AcceptAValidItem_AndApplyIt()
    {
        var body = ValidItem();
        var failures = new List<ValidationFailure>();

        ManualItemRules.Check(failures, body);
        var item = new ForecastManualItem();
        ManualItemRules.Apply(item, body);

        Assert.Empty(failures);
        Assert.Equal(("Rent", "chf", "CHF", 1200.55m, true), (item.Label, "chf", item.Currency, item.Amount, item.IsActive));
        Assert.Null(item.EndDate);
    }

    [Fact]
    public void ManualItemRules_ReportEveryWrongField()
    {
        var failures = new List<ValidationFailure>();

        ManualItemRules.Check(failures, new CreateManualItemCommand
        {
            Label = new Optional<string?>(new string('l', 151)),
            Tier = new Optional<string?>("sure"),
            Category = new Optional<string?>("misc"),
            Direction = new Optional<string?>("sideways"),
            Amount = new Optional<decimal?>(0m),
            Currency = new Optional<string?>("EU"),
            FirstDate = new Optional<DateOnly?>(new DateOnly(2027, 5, 1)),
            Frequency = new Optional<string?>("daily"),
            EndDate = new Optional<DateOnly?>(new DateOnly(2027, 4, 1)),
            Notes = new Optional<string?>(new string('n', 2001)),
        });

        Assert.Equal(["amount", "category", "currency", "direction", "end_date", "frequency", "label", "notes", "tier"], failures.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ManualItemRules_RequireTheMandatoryFields_AndCapTheAmount()
    {
        var empty = new List<ValidationFailure>();
        var capped = new List<ValidationFailure>();

        ManualItemRules.Check(empty, new CreateManualItemCommand());
        ManualItemRules.Check(capped, ValidItem() with { Amount = new Optional<decimal?>(1_000_000_000_000m) });

        Assert.Equal(["amount", "category", "currency", "direction", "first_date", "frequency", "label", "tier"], empty.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal("amount", Assert.Single(capped).PropertyName);
    }

    [Fact]
    public void ScenarioRules_RequireAtLeastOneLever()
    {
        var missing = new List<ValidationFailure>();
        var emptyLevers = new List<ValidationFailure>();

        ScenarioRules.Check(missing, new CreateScenarioCommand());
        ScenarioRules.Check(emptyLevers, new CreateScenarioCommand { Name = new Optional<string?>("Stress"), Levers = new Optional<LeversInput?>(new LeversInput()) });

        Assert.Equal(["levers", "name"], missing.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal("levers", Assert.Single(emptyLevers).PropertyName);
    }

    [Fact]
    public void ScenarioRules_ReportEveryLeverOutOfRange()
    {
        var failures = new List<ValidationFailure>();

        ScenarioRules.Check(failures, new CreateScenarioCommand
        {
            Name = new Optional<string?>(new string('n', 121)),
            Description = new Optional<string?>(new string('d', 2001)),
            Levers = new Optional<LeversInput?>(new LeversInput
            {
                CollectionDelayDays = new Optional<int?>(181),
                CollectionDelaySharePercent = new Optional<int?>(101),
                InflowChangePercent = new Optional<decimal?>(101m),
                OutflowChangePercent = new Optional<decimal?>(301m),
                RawMaterialIncreasePercent = new Optional<decimal?>(-1m),
                CapexAccelerationDays = new Optional<int?>(366),
                CapexChangePercent = new Optional<decimal?>(-101m),
                AdditionalFinancingAmount = new Optional<decimal?>(-1m),
            }),
        });

        Assert.Equal(
            [
                "description",
                "levers.additional_financing_amount",
                "levers.capex_acceleration_days",
                "levers.capex_change_percent",
                "levers.collection_delay_days",
                "levers.collection_delay_share_percent",
                "levers.inflow_change_percent",
                "levers.outflow_change_percent",
                "levers.raw_material_increase_percent",
                "name",
            ],
            failures.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ScenarioRules_AcceptAScenario_AndStoreTheClampedLevers()
    {
        var failures = new List<ValidationFailure>();
        var command = new CreateScenarioCommand
        {
            Name = new Optional<string?>("Stress"),
            Description = new Optional<string?>("Slow payers"),
            Levers = new Optional<LeversInput?>(new LeversInput { CollectionDelayDays = new Optional<int?>(30), CollectionDelaySharePercent = new Optional<int?>(20) }),
        };

        ScenarioRules.Check(failures, command);
        var scenario = new WhatIfScenario();
        ScenarioRules.Apply(scenario, command);

        Assert.Empty(failures);
        Assert.Equal(("Stress", "Slow payers"), (scenario.Name, scenario.Description));
        Assert.Equal(30, Levers.FromJson(scenario.LeversJson).CollectionDelayDays);
    }

    [Fact]
    public void SettingsValidator_AcceptsAValidForm()
    {
        var result = new UpdateSettingsCommandValidator().Validate(ValidSettings());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void SettingsValidator_ReportsEveryWrongField()
    {
        var command = ValidSettings() with
        {
            Jurisdiction = new Optional<string?>("DE"),
            ShareCapital = new Optional<decimal?>(-1m),
            LegalMinimumCapital = new Optional<decimal?>(1_000_000_000_000m),
            MinimumLiquidity = new Optional<decimal?>(-1m),
            DscrCriticalThreshold = new Optional<decimal?>(101m),
            MaxPfnEbitda = new Optional<decimal?>(1001m),
            EbitdaOverride = new Optional<decimal?>(-1_000_000_000_000m),
            NetEquityOverride = new Optional<decimal?>(1_000_000_000_000m),
            AlertCooldownHours = new Optional<int?>(0),
            CollectionBehaviorDays = new Optional<int?>(181),
            PayrollMonthlyOverride = new Optional<decimal?>(-1m),
            PayrollPayDay = new Optional<int?>(29),
            TaxMonthlyEstimate = new Optional<decimal?>(-1m),
        };

        var failures = new UpdateSettingsCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal).ToList();

        Assert.Equal(
            [
                "alert_cooldown_hours",
                "collection_behavior_days",
                "dscr_critical_threshold",
                "dscr_warning_threshold",
                "ebitda_override",
                "jurisdiction",
                "legal_minimum_capital",
                "max_pfn_ebitda",
                "minimum_liquidity",
                "net_equity_override",
                "payroll_monthly_override",
                "payroll_pay_day",
                "share_capital",
                "tax_monthly_estimate",
            ],
            failures);
    }

    [Fact]
    public void SettingsValidator_RequiresTheMandatoryFields()
    {
        var failures = new UpdateSettingsCommandValidator().Validate(new UpdateSettingsCommand()).Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal).ToList();

        Assert.Equal(
            [
                "alert_cooldown_hours",
                "collection_behavior_days",
                "dscr_critical_threshold",
                "dscr_warning_threshold",
                "email_alerts_enabled",
                "jurisdiction",
                "max_pfn_ebitda",
                "minimum_liquidity",
                "payroll_pay_day",
            ],
            failures);
    }

    [Fact]
    public void SettingsValidator_ChecksTheWarningThresholdAndTheEmails()
    {
        var emails = Enumerable.Range(0, 21).Select(i => "user" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "@x.test").ToList();
        var thresholds = new UpdateSettingsCommandValidator().Validate(ValidSettings() with { DscrWarningThreshold = new Optional<decimal?>(0.5m) });
        var tooMany = new UpdateSettingsCommandValidator().Validate(ValidSettings() with { NotifyEmails = new Optional<IReadOnlyList<string>?>(emails) });
        var wrong = new UpdateSettingsCommandValidator().Validate(ValidSettings() with { NotifyEmails = new Optional<IReadOnlyList<string>?>(["not-an-email", new string('a', 190) + "@x.test"]) });

        Assert.Equal("dscr_warning_threshold", Assert.Single(thresholds.Errors).PropertyName);
        Assert.Equal("notify_emails", Assert.Single(tooMany.Errors).PropertyName);
        Assert.Equal(["notify_emails.0", "notify_emails.1"], wrong.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void AlertsValidator_AcceptsTheStatuses_AndRefusesOthers()
    {
        var validator = new ListAlertsQueryValidator();

        Assert.True(validator.Validate(new ListAlertsQuery()).IsValid);
        Assert.True(validator.Validate(new ListAlertsQuery { Status = new Optional<string?>("open") }).IsValid);
        Assert.Equal("status", Assert.Single(validator.Validate(new ListAlertsQuery { Status = new Optional<string?>("closed") }).Errors).PropertyName);
    }

    [Fact]
    public async Task SettingsReader_DefaultsToTheCountryOfTheCompany_WhenNothingIsSaved()
    {
        var tenantId = Guid.NewGuid();
        var settings = new Mock<IRepository<LiquiditySettings>>();
        _ = settings.Setup(r => r.ListAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var tenants = new Mock<IRepository<Tenant>>();
        _ = tenants.Setup(r => r.GetByIdAsync(tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(new Tenant("Acme", "Acme AG", "ch"));
        var provider = new Mock<ITenantProvider>();
        _ = provider.SetupGet(p => p.TenantId).Returns(tenantId);

        var swiss = await new LiquiditySettingsReader(settings.Object, tenants.Object, provider.Object).CurrentAsync(CancellationToken.None);
        var noTenant = await new LiquiditySettingsReader(settings.Object, tenants.Object, Mock.Of<ITenantProvider>()).CurrentAsync(CancellationToken.None);

        Assert.Equal("CH", swiss.Jurisdiction);
        Assert.Equal("IT", noTenant.Jurisdiction);
        Assert.Equal((24, 27, true), (swiss.AlertCooldownHours, swiss.PayrollPayDay, swiss.EmailAlertsEnabled));
    }

    [Fact]
    public async Task SettingsReader_ReturnsTheOldestStoredRow()
    {
        var older = new LiquiditySettings { Jurisdiction = "CH" };
        var settings = new Mock<IRepository<LiquiditySettings>>();
        _ = settings.Setup(r => r.ListAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync([older]);
        var reader = new LiquiditySettingsReader(settings.Object, Mock.Of<IRepository<Tenant>>(), Mock.Of<ITenantProvider>());

        Assert.Same(older, await reader.CurrentAsync(CancellationToken.None));
        Assert.Same(older, await reader.StoredAsync(CancellationToken.None));
    }

    [Fact]
    public void Registration_AddsTheSettingsReader()
    {
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();

        _ = FatturaFacile.Application.LiquidityPlanning.LiquidityPlanningRegistration.AddLiquidityPlanning(services);

        Assert.Contains(services, d => d.ServiceType == typeof(LiquiditySettingsReader));
        Assert.Contains("FatturaFacile.Application.LiquidityPlanning", FatturaFacile.Application.ApplicationLayerRegistration.RegisteredNamespaces);
    }

    private static CreateManualItemCommand ValidItem() => new()
    {
        Label = new Optional<string?>("Rent"),
        Tier = new Optional<string?>("certain"),
        Category = new Optional<string?>("lease"),
        Direction = new Optional<string?>("outflow"),
        Amount = new Optional<decimal?>(1200.554m),
        Currency = new Optional<string?>("chf"),
        FirstDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
        Frequency = new Optional<string?>("monthly"),
    };

    private static UpdateSettingsCommand ValidSettings() => new()
    {
        Jurisdiction = new Optional<string?>("CH"),
        MinimumLiquidity = new Optional<decimal?>(1000m),
        DscrCriticalThreshold = new Optional<decimal?>(1m),
        DscrWarningThreshold = new Optional<decimal?>(1.2m),
        MaxPfnEbitda = new Optional<decimal?>(3.5m),
        AlertCooldownHours = new Optional<int?>(24),
        EmailAlertsEnabled = new Optional<bool?>(value: true),
        CollectionBehaviorDays = new Optional<int?>(0),
        PayrollPayDay = new Optional<int?>(27),
    };
}
