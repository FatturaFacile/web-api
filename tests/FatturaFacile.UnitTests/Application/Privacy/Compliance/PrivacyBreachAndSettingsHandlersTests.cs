// <copyright file="PrivacyBreachAndSettingsHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Privacy.Compliance.Breaches;
using FatturaFacile.Application.Privacy.Compliance.Deadlines;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

public sealed class PrivacyBreachAndSettingsHandlersTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);
    private static readonly string[] Categories = ["email"];

    private readonly Mock<IDateTimeProvider> clock = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<ICurrentUserService> currentUser = new();
    private readonly Mock<ITenantProvider> tenantProvider = new();
    private readonly InMemoryRepository<PrivacyDataBreach> breaches = new();
    private readonly PrivacyBreachAssembler assembler;
    private readonly PrivacyBreachOperator breachOperator;

    public PrivacyBreachAndSettingsHandlersTests()
    {
        clock.SetupGet(c => c.UtcNow).Returns(Now);
        currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<PrivacyComplianceMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        assembler = new PrivacyBreachAssembler(mapper, clock.Object);
        breachOperator = new PrivacyBreachOperator(breaches, unitOfWork.Object, assembler, clock.Object);
    }

    [Fact]
    public async Task Report_PersistsTheBreachWithA72HourClock()
    {
        var handler = new ReportPrivacyBreachCommandHandler(breaches, unitOfWork.Object, assembler, clock.Object, currentUser.Object);

        var dto = await handler.Handle(new ReportPrivacyBreachCommand("Leak", "high", null, null, null, null, null, null, null), CancellationToken.None);
        var explicitDate = await handler.Handle(new ReportPrivacyBreachCommand("Leak 2", "low", Now.AddDays(-1), 4, 2, "d", Categories, "c", "m"), CancellationToken.None);

        Assert.Equal(Now.AddHours(72), dto.NotificationDeadlineAt);
        Assert.Equal(Now.AddDays(-1), explicitDate.DiscoveredAt);
        Assert.Equal(2, breaches.Added.Count);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task WorkflowHandlers_AdvanceTheBreach()
    {
        var breach = new PrivacyDataBreach("Leak", PrivacyBreachSeverities.High, Now.AddHours(-1));
        breaches.Items.Add(breach);

        var contained = await new ContainPrivacyBreachCommandHandler(breachOperator).Handle(new ContainPrivacyBreachCommand(breach.Id, "wiped"), CancellationToken.None);
        var notified = await new NotifyPrivacyBreachAuthorityCommandHandler(breachOperator).Handle(new NotifyPrivacyBreachAuthorityCommand(breach.Id, "GDPR", null, null), CancellationToken.None);
        var subjects = await new NotifyPrivacyBreachSubjectsCommandHandler(breachOperator).Handle(new NotifyPrivacyBreachSubjectsCommand(breach.Id, Now), CancellationToken.None);
        var closed = await new ClosePrivacyBreachCommandHandler(breachOperator).Handle(new ClosePrivacyBreachCommand(breach.Id), CancellationToken.None);

        Assert.Equal(PrivacyBreachStatuses.Contained, contained.Status);
        Assert.Equal(PrivacyBreachStatuses.Notified, notified.Status);
        Assert.NotNull(subjects.SubjectsNotifiedAt);
        Assert.Equal(PrivacyBreachStatuses.Closed, closed.Status);
    }

    [Fact]
    public async Task NotificationNotRequired_RecordsTheDecision()
    {
        var breach = new PrivacyDataBreach("Leak", PrivacyBreachSeverities.High, Now.AddHours(-1));
        breaches.Items.Add(breach);

        var dto = await new MarkPrivacyBreachNotificationNotRequiredCommandHandler(breachOperator).Handle(new MarkPrivacyBreachNotificationNotRequiredCommand(breach.Id, "encrypted"), CancellationToken.None);

        Assert.False(dto.RequiresAuthorityNotification);
    }

    [Fact]
    public async Task Operator_MapsMissingAndInvalidTransitions()
    {
        var breach = new PrivacyDataBreach("Leak", PrivacyBreachSeverities.High, Now);
        breaches.Items.Add(breach);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => breachOperator.ApplyAsync(Guid.NewGuid(), (_, _) => { }, CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => new ClosePrivacyBreachCommandHandler(breachOperator).Handle(new ClosePrivacyBreachCommand(breach.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => breachOperator.ApplyAsync(breach.Id, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Queries_ListAndGetBreaches()
    {
        var breach = new PrivacyDataBreach("Leak", PrivacyBreachSeverities.High, Now.AddHours(-10));
        breaches.Items.Add(breach);

        var list = await new ListPrivacyBreachesQueryHandler(breaches, assembler).Handle(new ListPrivacyBreachesQuery(), CancellationToken.None);
        var single = await new GetPrivacyBreachQueryHandler(breaches, assembler).Handle(new GetPrivacyBreachQuery(breach.Id), CancellationToken.None);

        Assert.Single(list);
        Assert.Equal(62d, single.HoursRemaining);
        Assert.False(single.IsNotificationOverdue);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetPrivacyBreachQueryHandler(breaches, assembler).Handle(new GetPrivacyBreachQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Settings_ReadAndWriteTheTenantDeadline()
    {
        var tenant = new Tenant("Acme", "Acme SA", "CH");
        var tenants = new InMemoryRepository<Tenant>(tenant);
        tenantProvider.SetupGet(t => t.TenantId).Returns(tenant.Id);

        var initial = await new GetPrivacySettingsQueryHandler(tenants, tenantProvider.Object).Handle(new GetPrivacySettingsQuery(), CancellationToken.None);
        var updated = await new UpdatePrivacySettingsCommandHandler(tenants, tenantProvider.Object, unitOfWork.Object).Handle(new UpdatePrivacySettingsCommand(45), CancellationToken.None);
        var reread = await new GetPrivacySettingsQueryHandler(tenants, tenantProvider.Object).Handle(new GetPrivacySettingsQuery(), CancellationToken.None);

        Assert.Equal(PrivacyDeadlines.DefaultDeadlineDays, initial.DsrDeadlineDays);
        Assert.Equal(45, updated.DsrDeadlineDays);
        Assert.Equal(45, reread.DsrDeadlineDays);
    }

    [Fact]
    public async Task Settings_FailWhenTheTenantIsMissing()
    {
        var tenants = new InMemoryRepository<Tenant>();
        tenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetPrivacySettingsQueryHandler(tenants, tenantProvider.Object).Handle(new GetPrivacySettingsQuery(), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new UpdatePrivacySettingsCommandHandler(tenants, tenantProvider.Object, unitOfWork.Object).Handle(new UpdatePrivacySettingsCommand(30), CancellationToken.None));
    }
}
