// <copyright file="LiquidityAlertTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.LiquidityPlanning;

/// <summary>The early-warning conditions and the notifications of the liquidity alerts.</summary>
public sealed class LiquidityAlertTests
{
    private static readonly DateOnly Start = new(2027, 1, 1);

    [Fact]
    public void NegativeBalance_RaisesACriticalAlert_WithTheDatesAndTheAmount()
    {
        List<ForecastFlow> flows = [new(Start.AddDays(4), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "A", 150m)];

        var condition = Assert.Single(AlertConditions.Of(Core(flows, new LiquiditySettings(), opening: 100m)));

        Assert.Equal(("negative_balance", "critical", "lpApi.alert.negative_balance.title", "lpApi.alert.negative_balance.message"), (condition.Type, condition.Severity, condition.TitleKey, condition.MessageKey));
        Assert.Equal(("2027-01-05", "-50.00", "2027-01-05", "CHF"), (condition.Params["date"], condition.Params["amount"], condition.Params["min_date"], condition.Params["currency"]));
    }

    [Fact]
    public void LowLiquidity_RaisesAWarning_AndOnlyOneAlertPerTypeAndKey()
    {
        var below = Assert.Single(AlertConditions.Of(Core([], new LiquiditySettings { MinimumLiquidity = 500m }, opening: 100m)));
        var negative = Assert.Single(AlertConditions.Of(Core([new(Start.AddDays(4), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "A", 150m)], new LiquiditySettings { MinimumLiquidity = 500m }, opening: 100m)));

        Assert.Equal(("warning", "lpApi.alert.minimum_liquidity.message", "500.00", "100.00"), (below.Severity, below.MessageKey, below.Params["minimum"], below.Params["amount"]));
        Assert.Equal(below.Fingerprint, negative.Fingerprint);
        Assert.Equal(64, below.Fingerprint.Length);
        Assert.NotEqual(below.Fingerprint, new AlertCondition("other", "negative_balance", "info", "t", "m", new Dictionary<string, string>()).Fingerprint);
    }

    [Theory]
    [InlineData(380, "critical", "critical")]
    [InlineData(440, "warning", "warning")]
    public void WeakDscr_RaisesAnAlert_OfTheMatchingSeverity(int inflow, string status, string severity)
    {
        List<ForecastFlow> flows =
        [
            new(Start.AddDays(2), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "A", inflow),
            new(Start.AddDays(3), ForecastFlow.Outflow, ForecastFlow.Certain, "debt_principal", "LOAN", 400m),
        ];

        var core = Core(flows, new LiquiditySettings(), opening: 10000m);
        var condition = Assert.Single(AlertConditions.Of(core));

        Assert.Equal(status, core.BaselineIndicators.Dscr.Status);
        Assert.Equal(("dscr_below_threshold", severity, "lpApi.alert.dscr.message"), (condition.Type, condition.Severity, condition.MessageKey));
        Assert.Equal(string.Equals(status, "critical", StringComparison.Ordinal) ? "1.00" : "1.20", condition.Params["threshold"]);
        Assert.Equal("400.00", condition.Params["debt_service"]);
    }

    [Theory]
    [InlineData("CH", 40_000, "critical", "half_capital_lost")]
    [InlineData("CH", 80_000, "warning", "watch")]
    [InlineData("IT", 5000, "critical", "below_legal_minimum")]
    public void CapitalLoss_RaisesAnAlert_WhenTheCapitalIsConfigured(string jurisdiction, int equity, string severity, string status)
    {
        var settings = new LiquiditySettings { Jurisdiction = jurisdiction, ShareCapital = 100_000m, LegalMinimumCapital = 10000m, NetEquityOverride = equity };

        var condition = Assert.Single(AlertConditions.Of(Core([], settings)));

        Assert.Equal(("capital_loss", severity, "lpApi.alert.capital." + status), (condition.Type, condition.Severity, condition.MessageKey));
        Assert.Equal(("50000.00", "100000.00"), (condition.Params["half_capital"], condition.Params["share_capital"]));
    }

    [Fact]
    public void CapitalInOrder_OrNotConfigured_RaisesNothing()
    {
        Assert.Empty(AlertConditions.Of(Core([], new LiquiditySettings { ShareCapital = 100_000m, NetEquityOverride = 100_000m })));
        Assert.Empty(AlertConditions.Of(Core([], new LiquiditySettings { NetEquityOverride = -5m })));
    }

    [Theory]
    [InlineData(100, "critical", "4.00")]
    [InlineData(130, "warning", "3.08")]
    public void Leverage_RaisesAnAlert_WhenItBreachesOrApproachesTheMaximum(int ebitda, string severity, string ratio)
    {
        var core = Core([], new LiquiditySettings(), new LedgerPosition(0m, 500m, ebitda), opening: 100m);

        var condition = Assert.Single(AlertConditions.Of(core));

        Assert.Equal(("pfn_leverage", severity, ratio, "400.00"), (condition.Type, condition.Severity, condition.Params["ratio"], condition.Params["pfn"]));
    }

    [Fact]
    public void Leverage_WithoutARatio_IsWrittenWithADash()
    {
        var core = Core([], new LiquiditySettings(), new LedgerPosition(0m, 500m, 0m), opening: 100m);

        Assert.Equal("-", Assert.Single(AlertConditions.Of(core)).Params["ratio"]);
    }

    [Fact]
    public void Notification_IsDue_UnlessAcknowledgedOrWithinTheCooldown()
    {
        var now = new DateTime(2027, 1, 10, 12, 0, 0, DateTimeKind.Utc);
        var settings = new LiquiditySettings { AlertCooldownHours = 24 };

        Assert.True(AlertNotifications.IsDue(new LiquidityAlert { Status = LiquidityAlertStatuses.Open }, settings, now));
        Assert.True(AlertNotifications.IsDue(new LiquidityAlert { Status = LiquidityAlertStatuses.Open, LastNotifiedAt = now.AddHours(-24) }, settings, now));
        Assert.False(AlertNotifications.IsDue(new LiquidityAlert { Status = LiquidityAlertStatuses.Open, LastNotifiedAt = now.AddHours(-23) }, settings, now));
        Assert.False(AlertNotifications.IsDue(new LiquidityAlert { Status = LiquidityAlertStatuses.Acknowledged }, settings, now));
    }

    [Theory]
    [InlineData("CH", "de-CH")]
    [InlineData("IT", "it-IT")]
    public async Task Notification_IsWrittenInTheLanguageOfTheCompany_AndGoesToTheConfiguredRecipients(string country, string locale)
    {
        var tenantId = Guid.NewGuid();
        var tenants = new Mock<IRepository<Tenant>>();
        _ = tenants.Setup(r => r.GetByIdAsync(tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(new Tenant("Acme", "Acme SA", country, "CHF"));
        var provider = new Mock<ITenantProvider>();
        _ = provider.SetupGet(p => p.TenantId).Returns(tenantId);
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.GetBundleAsync(It.Is<LocaleCode>(l => l.Value == locale), "lpApi", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, string> { ["lpApi.severity.critical"] = "Critical", ["lpApi.alert.x.title"] = "Title", ["lpApi.alert.x.message"] = "Low :amount :currency" });
        LiquidityAlertNotice? sent = null;
        var notifier = new Mock<ILiquidityAlertNotifier>();
        _ = notifier.Setup(n => n.NotifyAsync(It.IsAny<LiquidityAlertNotice>(), It.IsAny<CancellationToken>())).Callback<LiquidityAlertNotice, CancellationToken>((n, _) => sent = n).Returns(Task.CompletedTask);
        var service = new AlertNotifications(tenants.Object, provider.Object, notifier.Object, new LiquidityTextsLoader(translator.Object));
        var alert = new LiquidityAlert();
        var condition = new AlertCondition("t", "k", "critical", "lpApi.alert.x.title", "lpApi.alert.x.message", new Dictionary<string, string> { ["amount"] = "5.00", ["currency"] = "CHF" });
        var settings = new LiquiditySettings { EmailAlertsEnabled = false, NotifyEmailsJson = """["a@x.test","","a@x.test","b@x.test"]""" };

        await service.NotifyAsync(alert, condition, settings, CancellationToken.None);

        Assert.NotNull(sent);
        Assert.Equal((tenantId, alert.Id, "critical", locale, "Title", "Low 5.00 CHF", "[Critical] Title", "/liquidity-planning", false), (sent.TenantId, sent.AlertId, sent.Severity, sent.Locale, sent.Title, sent.Body, sent.Subject, sent.Link, sent.EmailEnabled));
        Assert.Equal(["a@x.test", "b@x.test"], sent.Recipients);
    }

    [Fact]
    public async Task Notification_WithoutATenant_FallsBackToItalian()
    {
        var provider = new Mock<ITenantProvider>();
        _ = provider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.GetBundleAsync(It.IsAny<LocaleCode>(), "lpApi", It.IsAny<CancellationToken>())).ReturnsAsync(new Dictionary<string, string>());
        LiquidityAlertNotice? sent = null;
        var notifier = new Mock<ILiquidityAlertNotifier>();
        _ = notifier.Setup(n => n.NotifyAsync(It.IsAny<LiquidityAlertNotice>(), It.IsAny<CancellationToken>())).Callback<LiquidityAlertNotice, CancellationToken>((n, _) => sent = n).Returns(Task.CompletedTask);
        var service = new AlertNotifications(new Mock<IRepository<Tenant>>().Object, provider.Object, notifier.Object, new LiquidityTextsLoader(translator.Object));

        await service.NotifyAsync(new LiquidityAlert(), new AlertCondition("t", "k", "warning", "title.key", "message.key", new Dictionary<string, string>()), new LiquiditySettings(), CancellationToken.None);

        Assert.NotNull(sent);
        Assert.Equal(("it-IT", "title.key", "message.key", "[lpApi.severity.warning] title.key"), (sent.Locale, sent.Title, sent.Body, sent.Subject));
        Assert.Empty(sent.Recipients);
    }

    private static ForecastCore Core(IReadOnlyList<ForecastFlow> flows, LiquiditySettings settings, LedgerPosition? position = null, decimal opening = 0m)
    {
        var projection = ProjectionBuilder.Build(opening, flows, Start);
        var context = new IndicatorContext(opening, Start, 180, settings, position ?? new LedgerPosition(0m, 0m, 0m));
        return new ForecastCore(Start, "CHF", settings, new OpeningCash(opening, []), projection, IndicatorService.Compute(flows, projection, context), Scenario: null, ScenarioIndicators: null);
    }
}
