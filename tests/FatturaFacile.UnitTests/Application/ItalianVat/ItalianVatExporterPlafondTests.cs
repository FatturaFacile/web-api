// <copyright file="ItalianVatExporterPlafondTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ItalianVat.Plafond;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Operations;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatExporterPlafondTests
{
    private static readonly DateOnly AsOf = new(2026, 3, 31);

    private readonly ItalianVatHarness _harness = new();

    private ItalianVatExporterPlafondService Service => new(_harness.Entries, _harness.Clock.Object);

    [Fact]
    public async Task Assess_CalendarYear_Exceeded()
    {
        Add(ItalianVatVocabulary.Sales, new DateOnly(2025, 5, 1), 600m, "N3.1");
        Add(ItalianVatVocabulary.Sales, new DateOnly(2025, 6, 1), -100m, "N3.2");
        Add(ItalianVatVocabulary.Sales, new DateOnly(2025, 6, 1), 900m, "N4");
        Add(ItalianVatVocabulary.Purchases, new DateOnly(2026, 2, 1), 800m, "N3.5");
        Add(ItalianVatVocabulary.Purchases, new DateOnly(2026, 4, 1), 50m, "N3.5");

        var result = await Service.AssessAsync(null, AsOf, CancellationToken.None);

        Assert.Equal((ItalianVatPlafondModes.CalendarYear, "Y2026", "exceeded", true), (result.Mode, result.PeriodKey, result.Status, result.Exceeded));
        Assert.Equal((500m, 500m, 800m, 0m, 160m, 300m), (result.ExportTurnover, result.Plafond, result.Used, result.Residual, result.UsagePercentage, result.Excess));
        Assert.Equal(new ItalianVatDateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31)), result.ReferencePeriod);
        Assert.Equal(new ItalianVatDateRange(new DateOnly(2026, 1, 1), AsOf), result.UsagePeriod);
        Assert.Equal(new DateOnly(2026, 4, 15), result.RegularizationDeadline);
    }

    [Fact]
    public async Task Assess_MobileTwelveMonths_UsesMovingWindows()
    {
        var result = await Service.AssessAsync(ItalianVatPlafondModes.MobileTwelveMonths, new DateOnly(2026, 3, 10), CancellationToken.None);

        Assert.Equal(new ItalianVatDateRange(new DateOnly(2025, 3, 1), new DateOnly(2026, 2, 28)), result.ReferencePeriod);
        Assert.Equal(new ItalianVatDateRange(new DateOnly(2025, 4, 1), new DateOnly(2026, 3, 31)), result.UsagePeriod);
        Assert.Equal(("M2026-03", "ok", null, 0m), (result.PeriodKey, result.Status, result.RegularizationDeadline, result.UsagePercentage));
    }

    [Theory]
    [InlineData(100, 79, "ok", 79)]
    [InlineData(100, 80, "warning", 80)]
    [InlineData(100, 100, "exhausted", 100)]
    [InlineData(-50, 0, "ok", 0)]
    [InlineData(0, 10, "exceeded", 100)]
    public async Task Assess_Statuses(int turnover, int used, string status, int percentage)
    {
        Add(ItalianVatVocabulary.Sales, new DateOnly(2025, 5, 1), turnover, "N3.4");
        Add(ItalianVatVocabulary.Purchases, new DateOnly(2026, 2, 1), used, "N3.5");

        var result = await new GetItalianVatExporterPlafondQueryHandler(Service).Handle(new(null, AsOf), CancellationToken.None);

        Assert.Equal((status, percentage, Math.Max(0m, turnover)), (result.Status, result.UsagePercentage, result.Plafond));
    }

    [Fact]
    public async Task Assess_DefaultsToToday()
    {
        var result = await Service.AssessAsync(null, null, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 4, 10), result.AsOf);
    }

    [Fact]
    public async Task Evaluate_PublishesOnlyWhenExceeded()
    {
        var publisher = new Mock<IPublisher>();
        var handler = new EvaluateItalianVatExporterPlafondCommandHandler(Service, _harness.TenantProvider.Object, publisher.Object);

        _ = await handler.Handle(new(null, AsOf), CancellationToken.None);
        publisher.Verify(p => p.Publish(It.IsAny<ItalianVatPlafondExceededNotification>(), It.IsAny<CancellationToken>()), Times.Never);
        Add(ItalianVatVocabulary.Purchases, new DateOnly(2026, 2, 1), 10m, "N3.5");
        var result = await handler.Handle(new(null, AsOf), CancellationToken.None);

        publisher.Verify(p => p.Publish(new ItalianVatPlafondExceededNotification(_harness.Tenant.Id, result), It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetItalianVatExporterPlafondQueryHandler(Service).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Alert_IsRaisedOncePerPeriod()
    {
        Add(ItalianVatVocabulary.Purchases, new DateOnly(2026, 2, 1), 10m, "N3.5");
        var assessment = await Service.AssessAsync(null, AsOf, CancellationToken.None);
        var alerts = new InMemoryRepository<Alert>();
        var handler = new ItalianVatPlafondExceededAlertHandler(alerts, new Mock<ITranslator>().Object, _harness.UnitOfWork.Object);
        var notification = new ItalianVatPlafondExceededNotification(_harness.Tenant.Id, assessment);

        await handler.Handle(notification, CancellationToken.None);
        await handler.Handle(notification, CancellationToken.None);

        var alert = Assert.Single(alerts.Items);
        Assert.Equal(("Plafond exceeded: excess of 10.00", AlertSeverity.Critical), (alert.Title, alert.Severity));
        Assert.EndsWith("Regularize by 2026-04-15. [plafond:calendar_year:Y2026]", alert.Message, StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validators_RefuseUnknownModesAndExtremeDates()
    {
        var read = new GetItalianVatExporterPlafondQueryValidator();
        var evaluate = new EvaluateItalianVatExporterPlafondCommandValidator();

        Assert.True(read.Validate(new GetItalianVatExporterPlafondQuery(null, null)).IsValid);
        Assert.True(evaluate.Validate(new EvaluateItalianVatExporterPlafondCommand(ItalianVatPlafondModes.MobileTwelveMonths, AsOf)).IsValid);
        Assert.Equal(["mode", "as_of"], read.Validate(new GetItalianVatExporterPlafondQuery("x", DateOnly.MinValue)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["as_of"], evaluate.Validate(new EvaluateItalianVatExporterPlafondCommand(null, DateOnly.MaxValue)).Errors.Select(e => e.PropertyName));
    }

    private void Add(string registerType, DateOnly day, decimal taxable, string nature)
    {
        var section = new ItalianVatSection(registerType, "S", documentKind: null);
        _harness.Entries.Items.Add(new ItalianVatRegisterEntry(
            section,
            new ItalianVatProtocol(section.Id, 1, day),
            new ItalianVatDocumentDetails("ordinary"),
            new ItalianVatAmounts(taxable, 0m, 0m, nature, taxable, 100m, 0m, 0m, null)));
    }
}
