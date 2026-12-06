// <copyright file="AlertHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Operations.Alerts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Operations;

public sealed class AlertHandlerTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);
    private readonly InMemoryRepository<Alert> _alerts = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IAlertTargetLookup> _targets = new();

    public AlertHandlerTests()
    {
        _targets.Setup(t => t.ExistsAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task Create_AppliesEveryFieldAndSaves()
    {
        var target = Guid.CreateVersion7();
        var command = new CreateAlertCommand
        {
            Title = Set<string?>("VAT due"),
            Message = Set<string?>("Pay Q3"),
            Severity = Set<string?>(AlertSeverity.Warning),
            AlertableType = Set<string?>(AlertTargetTypes.Contact),
            AlertableId = Set<Guid?>(target),
            StartsAt = Set<DateTime?>(Now),
            EndsAt = Set<DateTime?>(Now.AddDays(1)),
            IsActive = Set<bool?>(false),
        };

        var dto = await new CreateAlertCommandHandler(_alerts, Writer(), _unitOfWork.Object, TestMapper.Create()).Handle(command, CancellationToken.None);

        var stored = Assert.Single(_alerts.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("Pay Q3", dto.Message);
        Assert.Equal(AlertSeverity.Warning, dto.Severity);
        Assert.Equal(@"App\Models\Contact", dto.AlertableType);
        Assert.Equal(target, dto.AlertableId);
        Assert.Equal(Now.AddDays(1), dto.EndsAt);
        Assert.False(dto.IsActive);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_UnknownTarget_IsNotFound()
    {
        _targets.Setup(t => t.ExistsAsync(AlertTargetTypes.Invoice, It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var command = new CreateAlertCommand
        {
            Title = Set<string?>("ok"),
            AlertableType = Set<string?>(AlertTargetTypes.Invoice),
            AlertableId = Set<Guid?>(Guid.CreateVersion7()),
        };

        await Assert.ThrowsAsync<EntityNotFoundException>(() => new CreateAlertCommandHandler(_alerts, Writer(), _unitOfWork.Object, TestMapper.Create()).Handle(command, CancellationToken.None));
        Assert.Empty(_alerts.Added);
    }

    [Fact]
    public async Task Update_ChangesOnlySuppliedFields()
    {
        var alert = new Alert("Original");
        alert.ChangeMessage("Keep me");
        alert.AttachTo(AlertTargetTypes.Quote, Guid.CreateVersion7());
        alert.Schedule(Now, Now.AddDays(2));
        _alerts.Items.Add(alert);
        var newTarget = Guid.CreateVersion7();
        var handler = new UpdateAlertCommandHandler(_alerts, Writer(), _unitOfWork.Object, TestMapper.Create());

        var dto = await handler.Handle(
            new UpdateAlertCommand(alert.Id) { Severity = Set<string?>(AlertSeverity.Critical), AlertableId = Set<Guid?>(newTarget), EndsAt = Set<DateTime?>(Now.AddDays(5)) },
            CancellationToken.None);

        Assert.Equal("Original", dto.Title);
        Assert.Equal("Keep me", dto.Message);
        Assert.Equal(AlertSeverity.Critical, dto.Severity);
        Assert.Equal(@"App\Models\Quote", dto.AlertableType);
        Assert.Equal(newTarget, dto.AlertableId);
        Assert.Equal(Now, dto.StartsAt);
        Assert.Equal(Now.AddDays(5), dto.EndsAt);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public async Task Update_ClearsNullableFieldsAndDetaches()
    {
        var alert = new Alert("Original");
        alert.ChangeMessage("Drop me");
        alert.AttachTo(AlertTargetTypes.Contact, Guid.CreateVersion7());
        _alerts.Items.Add(alert);
        var handler = new UpdateAlertCommandHandler(_alerts, Writer(), _unitOfWork.Object, TestMapper.Create());

        var dto = await handler.Handle(
            new UpdateAlertCommand(alert.Id)
            {
                Title = Set<string?>("Renamed"),
                Message = Set<string?>(null),
                AlertableType = Set<string?>(" "),
                AlertableId = Set<Guid?>(null),
                StartsAt = Set<DateTime?>(null),
                IsActive = Set<bool?>(null),
            },
            CancellationToken.None);

        Assert.Equal("Renamed", dto.Title);
        Assert.Null(dto.Message);
        Assert.Null(dto.AlertableType);
        Assert.Null(dto.AlertableId);
        Assert.True(dto.IsActive);
        _targets.Verify(t => t.ExistsAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_Get_Delete_UnknownAlert_AreNotFound()
    {
        var id = Guid.CreateVersion7();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => new UpdateAlertCommandHandler(_alerts, Writer(), _unitOfWork.Object, TestMapper.Create()).Handle(new UpdateAlertCommand(id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetAlertQueryHandler(_alerts, TestMapper.Create()).Handle(new GetAlertQuery(id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new DeleteAlertCommandHandler(_alerts, _unitOfWork.Object).Handle(new DeleteAlertCommand(id), CancellationToken.None));
    }

    [Fact]
    public async Task Get_And_Delete_ExistingAlert()
    {
        var alert = new Alert("Existing");
        _alerts.Items.Add(alert);

        var dto = await new GetAlertQueryHandler(_alerts, TestMapper.Create()).Handle(new GetAlertQuery(alert.Id), CancellationToken.None);
        var deleted = await new DeleteAlertCommandHandler(_alerts, _unitOfWork.Object).Handle(new DeleteAlertCommand(alert.Id), CancellationToken.None);

        Assert.Equal("Existing", dto.Title);
        Assert.True(deleted);
        Assert.Empty(_alerts.Items);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handlers_RejectNullRequests()
    {
        var mapper = TestMapper.Create();

        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreateAlertCommandHandler(_alerts, Writer(), _unitOfWork.Object, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateAlertCommandHandler(_alerts, Writer(), _unitOfWork.Object, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteAlertCommandHandler(_alerts, _unitOfWork.Object).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetAlertQueryHandler(_alerts, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListAlertsQueryHandler(_alerts, Mock.Of<IGridQuery>(), mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListActiveAlertsQueryHandler(_alerts, new FakeQueryExecutor(), Clock(), mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().ApplyAsync(null!, new CreateAlertCommand(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().ApplyAsync(new Alert("x"), null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_SearchesFiltersSortsNewestFirstAndClampsThePageSize()
    {
        var old = Stamped(new Alert("Quarterly VAT"), Now.AddDays(-2));
        var recent = Stamped(new Alert("Inventory"), Now);
        recent.ChangeMessage("Count the VAT stock");
        recent.ChangeSeverity(AlertSeverity.Critical);
        var other = Stamped(new Alert("Payroll"), Now.AddDays(-1));
        _alerts.Items.Add(old);
        _alerts.Items.Add(recent);
        _alerts.Items.Add(other);
        var handler = new ListAlertsQueryHandler(_alerts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var searched = await handler.Handle(new ListAlertsQuery(GridRequest.Default, Search: " vat "), CancellationToken.None);
        var critical = await handler.Handle(new ListAlertsQuery(GridRequest.Default, Severity: AlertSeverity.Critical, PerPage: "500"), CancellationToken.None);
        var all = await handler.Handle(new ListAlertsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["Inventory", "Quarterly VAT"], searched.Page!.Items.Select(a => a.Title));
        Assert.Equal(["Inventory"], critical.Page!.Items.Select(a => a.Title));
        Assert.Equal(AlertListing.MaxPerPage, critical.Page.PerPage);
        Assert.Equal(["Inventory", "Payroll", "Quarterly VAT"], all.Page!.Items.Select(a => a.Title));
        Assert.Equal(AlertListing.DefaultPerPage, all.Page.PerPage);
    }

    [Fact]
    public async Task Active_ReturnsAlertsInForceForTheTargetMostSevereFirst()
    {
        var contact = Guid.CreateVersion7();
        var global = new Alert("Global info");
        var critical = new Alert("Global critical");
        critical.ChangeSeverity(AlertSeverity.Critical);
        var attached = new Alert("Contact warning");
        attached.ChangeSeverity(AlertSeverity.Warning);
        attached.AttachTo(AlertTargetTypes.Contact, contact);
        var otherTarget = new Alert("Other contact");
        otherTarget.AttachTo(AlertTargetTypes.Contact, Guid.CreateVersion7());
        var inactive = new Alert("Disabled");
        inactive.SetActive(isActive: false);
        var future = new Alert("Future");
        future.Schedule(Now.AddDays(1), endsAt: null);
        var expired = new Alert("Expired");
        expired.Schedule(Now.AddDays(-3), Now.AddDays(-1));
        foreach (var alert in new[] { global, critical, attached, otherTarget, inactive, future, expired })
        {
            _alerts.Items.Add(alert);
        }

        var handler = new ListActiveAlertsQueryHandler(_alerts, new FakeQueryExecutor(), Clock(), TestMapper.Create());

        var forContact = await handler.Handle(new ListActiveAlertsQuery(AlertTargetTypes.Contact, contact.ToString()), CancellationToken.None);
        var globalOnly = await handler.Handle(new ListActiveAlertsQuery(), CancellationToken.None);
        var unknownType = await handler.Handle(new ListActiveAlertsQuery("customer", contact.ToString()), CancellationToken.None);
        var badId = await handler.Handle(new ListActiveAlertsQuery(AlertTargetTypes.Contact, "not-a-guid"), CancellationToken.None);

        Assert.Equal(["Global critical", "Contact warning", "Global info"], forContact.Select(a => a.Title));
        Assert.Equal(["Global critical", "Global info"], globalOnly.Select(a => a.Title));
        Assert.Equal(2, unknownType.Count);
        Assert.Equal(2, badId.Count);
    }

    [Theory]
    [InlineData(null, 15)]
    [InlineData("", 5)]
    [InlineData("abc", 5)]
    [InlineData("2", 5)]
    [InlineData("25", 25)]
    [InlineData(" 30items", 30)]
    [InlineData("+40", 40)]
    [InlineData("-10", 5)]
    [InlineData("1000", 100)]
    [InlineData("99999999999", 100)]
    public void ResolvePerPage_MirrorsThePhpCastAndClamp(string? raw, int expected) =>
        Assert.Equal(expected, AlertListing.ResolvePerPage(raw));

    [Theory]
    [InlineData("critical", 0)]
    [InlineData("warning", 1)]
    [InlineData("info", 2)]
    [InlineData(null, 2)]
    public void Rank_OrdersBySeverity(string? severity, int expected) => Assert.Equal(expected, AlertListing.Rank(severity));

    [Fact]
    public void Columns_ExposeTheStoredAttributes()
    {
        Assert.Equal(13, AlertListing.Columns.Columns.Count);
        Assert.True(AlertListing.Columns.TryGet("severity", out _));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static IDateTimeProvider Clock() => Mock.Of<IDateTimeProvider>(c => c.UtcNow == Now);

    private static Alert Stamped(Alert alert, DateTime createdAt)
    {
        alert.StampCreated(createdAt, by: null);
        return alert;
    }

    private AlertWriter Writer() => new(_targets.Object);
}
