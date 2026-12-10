// <copyright file="DailySummaryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Application.Reports.DailySummary;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Application.Reports;

/// <summary>
/// The daily summary: its sections, its time zone and its rendering.
/// </summary>
public sealed class DailySummaryTests
{
    private static readonly Guid User = Guid.NewGuid();

    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Tenant _tenant = new("Acme", "Acme SA", "CH", "CHF");

    public DailySummaryTests()
    {
        _ = _clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 7, 1, 22, 30, 0, DateTimeKind.Utc));
    }

    [Fact]
    public async Task Aggregate_UsesTheTimeZoneOfTheCompany_AndTheSectionsOfBothSides()
    {
        var aggregator = new DailySummaryAggregator([new FixedSection(ReportModules.Billing, new { open_invoices = 3 })], _clock.Object);
        var settings = Settings(ReportModules.Billing, ReportModules.Crm, ReportModules.News);

        var summary = await aggregator.AggregateAsync(Request(settings, [ReportModules.News, ReportModules.Billing, ReportModules.Insights]), CancellationToken.None);

        Assert.Equal("2026-07-02", summary.ReportDate);
        Assert.Equal(TimeSpan.FromHours(2), summary.GeneratedAt.Offset);
        Assert.Equal("Europe/Zurich", summary.Timezone);
        Assert.Equal("CHF", summary.Currency);
        Assert.Equal([ReportModules.Billing, ReportModules.News], summary.EnabledModules);
        Assert.Equal("Acme", summary.Tenant.Name);
        Assert.Equal("Rita", summary.User.Name);
        Assert.NotNull(summary.Sections[ReportModules.Billing]);
        var missing = Assert.IsType<Dictionary<string, object?>>(summary.Sections[ReportModules.News]);
        Assert.False((bool)missing["available"]!);
        Assert.False(summary.Sections.ContainsKey(ReportModules.Insights));
    }

    [Fact]
    public async Task Aggregate_FallsBackToUtcForAnUnknownTimeZone()
    {
        var aggregator = new DailySummaryAggregator([], _clock.Object);
        var settings = new TenantReportSetting();
        settings.Apply(new TenantReportSettingValues { Timezone = "Mars/Olympus" });

        var summary = await aggregator.AggregateAsync(Request(settings, ReportModules.All), CancellationToken.None);

        Assert.Equal(TimeSpan.Zero, summary.GeneratedAt.Offset);
        Assert.Equal("2026-07-01", summary.ReportDate);
        Assert.Equal(ReportModules.All.Count, summary.EnabledModules.Count);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => aggregator.AggregateAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Render_BuildsTheHtmlAndTheTextWithTheBrandingAndEncodedValues()
    {
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.TranslateAsync("reports.email.title", It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Riepilogo");
        _ = translator.Setup(t => t.TranslateAsync("reports.modules.billing", It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Fatturazione");
        var aggregator = new DailySummaryAggregator(
            [new FixedSection(ReportModules.Billing, new { open_invoices = 3, label = "<b>x</b>" })],
            _clock.Object);
        var settings = Settings(ReportModules.Billing, ReportModules.Crm);
        settings.Apply(new TenantReportSettingValues
        {
            Timezone = "Europe/Zurich",
            PrimaryColor = "#112233",
            CustomHeaderHtml = "<p>HEADER</p>",
            CustomFooterHtml = "<p>FOOTER</p>",
            EnabledModules = [ReportModules.Billing, ReportModules.Crm],
        });
        var summary = await aggregator.AggregateAsync(Request(settings, [ReportModules.Billing, ReportModules.Crm]), CancellationToken.None);

        var rendering = await new DailySummaryRenderer(translator.Object).RenderAsync(summary, settings, CancellationToken.None);

        Assert.Contains("Riepilogo - Acme", rendering.Html, StringComparison.Ordinal);
        Assert.Contains("background:#112233", rendering.Html, StringComparison.Ordinal);
        Assert.Contains("<p>HEADER</p>", rendering.Html, StringComparison.Ordinal);
        Assert.Contains("<p>FOOTER</p>", rendering.Html, StringComparison.Ordinal);
        Assert.Contains("Fatturazione", rendering.Html, StringComparison.Ordinal);
        Assert.Contains("&lt;b&gt;x&lt;/b&gt;", rendering.Html, StringComparison.Ordinal);
        Assert.DoesNotContain("<b>x</b>", rendering.Html, StringComparison.Ordinal);
        Assert.Contains("Open Invoices: 3", rendering.Text, StringComparison.Ordinal);
        Assert.Contains("Crm", rendering.Text, StringComparison.Ordinal);
        Assert.Contains("No data available for this section.", rendering.Text, StringComparison.Ordinal);
        Assert.Contains("Hello Rita,", rendering.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Render_RejectsNulls()
    {
        var renderer = new DailySummaryRenderer(new Mock<ITranslator>().Object);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => renderer.RenderAsync(null!, new TenantReportSetting(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => renderer.RenderAsync(
            new DailySummaryDto(DateTimeOffset.UtcNow, "2026-01-01", "UTC", "CHF", "en", new DailySummaryTenantDto(Guid.NewGuid(), "A", "A", "CH"), new DailySummaryUserDto(User, "R", "r@x.test"), [], new Dictionary<string, object?>()),
            null!,
            CancellationToken.None));
    }

    [Fact]
    public void AuditMetadata_ConvertsPlainValuesToJson()
    {
        var map = AuditMetadata.From(new Dictionary<string, object?> { ["a"] = 1, ["b"] = "x", ["c"] = null });

        Assert.Equal(1, map["a"].GetInt32());
        Assert.Equal("x", map["b"].GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, map["c"].ValueKind);
        _ = Assert.Throws<ArgumentNullException>(() => AuditMetadata.From(null!));
    }

    [Fact]
    public void Presenter_HidesTheIdentifierOfUnsavedDefaults()
    {
        var preference = new NotificationPreference(User);
        var settings = new TenantReportSetting();

        var unsavedPreference = ReportPresenter.Present(preference, saved: false);
        var savedPreference = ReportPresenter.Present(preference, saved: true);
        var unsavedSettings = ReportPresenter.Present(settings, saved: false);
        var savedSettings = ReportPresenter.Present(settings, saved: true);

        Assert.Null(unsavedPreference.Id);
        Assert.Equal(preference.Id, savedPreference.Id);
        Assert.Null(unsavedSettings.Id);
        Assert.Equal(settings.Id, savedSettings.Id);
        Assert.Equal(ReportModules.All, savedSettings.EnabledModules);
        _ = Assert.Throws<ArgumentNullException>(() => ReportPresenter.Present((NotificationPreference)null!, saved: true));
        _ = Assert.Throws<ArgumentNullException>(() => ReportPresenter.Present((TenantReportSetting)null!, saved: true));
    }

    private static TenantReportSetting Settings(params string[] modules)
    {
        var settings = new TenantReportSetting();
        settings.Apply(new TenantReportSettingValues { Timezone = "Europe/Zurich", EnabledModules = modules });
        return settings;
    }

    private DailySummaryRequest Request(TenantReportSetting settings, IReadOnlyCollection<string> requested) =>
        new(_tenant, settings, User, "Rita", "rita@acme.test", "en", requested);

    private sealed class FixedSection(string module, object value) : IDailySummarySection
    {
        public string Module { get; } = module;

        public Task<object?> BuildAsync(DailySummaryContext context, CancellationToken cancellationToken) => Task.FromResult<object?>(value);
    }
}
