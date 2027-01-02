// <copyright file="ScreenRouteHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Dashboard;
using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Settings.DocumentQuota;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using Moq;

namespace FatturaFacile.UnitTests.Application.ScreenRoutes;

public sealed class ScreenRouteHandlerTests
{
    private static readonly DateTime s_now = new(2031, 5, 10, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task KpiSummary_AddsCollectedAmountsToRevenueAndResidualsToReceivables()
    {
        var tenant = new Tenant("Company", "Company SA", "CH", "CHF");
        var contact = Guid.NewGuid();
        var paid = BuildInvoice(contact, "1", 100m, null);
        var partial = BuildInvoice(contact, "2", 200m, 50m);
        var unpaid = BuildInvoice(contact, "3", 40m, 0m);
        paid.ApplyCollected(paid.AmountDue);

        var handler = new GetKpiSummaryQueryHandler(
            new InMemoryRepository<Tenant>(tenant),
            TenantContext(tenant.Id).Object,
            new InMemoryRepository<Invoice>(paid, partial, unpaid),
            new FakeQueryExecutor(),
            Clock().Object);

        var summary = await handler.Handle(new GetKpiSummaryQuery(), CancellationToken.None);

        Assert.Equal(150m, summary.Kpis.TotalRevenue);
        Assert.Equal(190m, summary.Kpis.TotalUnpaid);
        Assert.Equal(3, summary.Kpis.InvoicesCount);
        Assert.Equal("CHF", summary.Kpis.ActiveCurrency);
        Assert.Equal("CH", summary.Tenant.Country);
        Assert.Equal(s_now, summary.MetricsTimestamp);
    }

    [Fact]
    public async Task KpiSummary_WithoutACompanyIsNotFound()
    {
        var handler = new GetKpiSummaryQueryHandler(
            new InMemoryRepository<Tenant>(),
            TenantContext(Guid.NewGuid()).Object,
            new InMemoryRepository<Invoice>(),
            new FakeQueryExecutor(),
            Clock().Object);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetKpiSummaryQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task FrontierWorkers_ListsTheFlaggedProfilesWithTheAccountAndTheEmployeeRecord()
    {
        var commuter = Guid.NewGuid();
        var unknown = Guid.NewGuid();
        var department = new Department { Code = "OPS", Name = "Operations" };
        var position = new Position { Code = "TEC", Title = "Technician" };
        var employee = new Employee { UserId = commuter, DepartmentId = department.Id, PositionId = position.Id, HireDate = new DateOnly(2030, 1, 7) };
        var users = new Mock<IUserDirectory>();
        _ = users.Setup(u => u.FindAsync(commuter, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserInfo { Id = commuter, Name = "Anna", Email = "anna@example.test", Locale = "it-CH" });
        var handler = new ListFrontierWorkersQueryHandler(
            new InMemoryRepository<AttEmployeeProfile>(
                new AttEmployeeProfile { UserId = commuter, IsCrossBorderCommuter = true },
                new AttEmployeeProfile { UserId = unknown, IsCrossBorderCommuter = true },
                new AttEmployeeProfile { UserId = Guid.NewGuid() }),
            new InMemoryRepository<Employee>(employee),
            new InMemoryRepository<Position>(position),
            new InMemoryRepository<Department>(department),
            users.Object);

        var worker = Assert.Single(await handler.Handle(new ListFrontierWorkersQuery(), CancellationToken.None));

        Assert.Equal(commuter, worker.UserId);
        Assert.Equal("Technician", worker.JobTitle);
        Assert.Equal("Operations", worker.Department);
        Assert.Equal(new DateOnly(2030, 1, 7), worker.HireDate);
        Assert.Equal("anna@example.test", worker.Email);
    }

    [Fact]
    public async Task FrontierWorkers_WithoutCommutersIsEmpty()
    {
        var handler = new ListFrontierWorkersQueryHandler(
            new InMemoryRepository<AttEmployeeProfile>(),
            new InMemoryRepository<Employee>(),
            new InMemoryRepository<Position>(),
            new InMemoryRepository<Department>(),
            Mock.Of<IUserDirectory>());

        Assert.Empty(await handler.Handle(new ListFrontierWorkersQuery(), CancellationToken.None));
    }

    [Theory]
    [InlineData("CH", "canton", 4)]
    [InlineData("IT", "inps_contributions", 3)]
    [InlineData("FR", "note", 2)]
    public async Task WithholdingParameters_DependOnTheCountry(string country, string key, int count)
    {
        var tenant = new Tenant("Company", "Company SA", country, "EUR");
        var handler = new GetWithholdingParametersQueryHandler(
            new InMemoryRepository<Tenant>(tenant),
            TenantContext(tenant.Id).Object,
            Mock.Of<ITranslator>());

        var values = await handler.Handle(new GetWithholdingParametersQuery(), CancellationToken.None);

        Assert.Equal(count, values.Count);
        Assert.False(string.IsNullOrEmpty(values[key]));
    }

    [Fact]
    public void DocumentQuotaUsage_CountsATenthForACommercialDocument()
    {
        var usage = DocumentQuotaUsage.Describe(10m, 3, 5, 2031);

        Assert.True(usage.Enabled);
        Assert.Equal("10.0", usage.Limit);
        Assert.Equal("3.5", usage.Used);
        Assert.Equal("6.5", usage.Remaining);
        Assert.False(DocumentQuotaUsage.Describe(null, 0, 0, 2031).Enabled);
    }

    [Fact]
    public async Task SetTenantDocumentQuota_SavesTheLimitAndCountsInThatCompany()
    {
        var tenant = new Tenant("Company", "Company SA", "CH", "CHF");
        var context = TenantContext(null);
        var counter = new Mock<IDocumentUsageCounter>();
        _ = counter.Setup(c => c.CountInvoicesAsync(2031, It.IsAny<CancellationToken>())).ReturnsAsync(2);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new SetTenantDocumentQuotaCommandHandler(
            new InMemoryRepository<Tenant>(tenant),
            context.Object,
            counter.Object,
            Clock().Object,
            unitOfWork.Object);

        var usage = await handler.Handle(new SetTenantDocumentQuotaCommand(tenant.Id) { Points = new Optional<decimal?>(5m) }, CancellationToken.None);

        Assert.Equal(5m, tenant.DocumentQuotaPoints);
        Assert.Equal("3.0", usage.Remaining);
        context.Verify(c => c.SetTenant(tenant.Id), Times.Once);
        context.Verify(c => c.SetTenant(null), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    [InlineData(100_000_000, false)]
    public void SetTenantDocumentQuota_ValidatesTheRange(int? points, bool valid)
    {
        var command = new SetTenantDocumentQuotaCommand(Guid.NewGuid()) { Points = new Optional<decimal?>(points) };

        Assert.Equal(valid, new SetTenantDocumentQuotaCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void SetTenantDocumentQuota_RequiresTheField() =>
        Assert.False(new SetTenantDocumentQuotaCommandValidator().Validate(new SetTenantDocumentQuotaCommand(Guid.NewGuid())).IsValid);

    private static Invoice BuildInvoice(Guid contact, string number, decimal gross, decimal? collected)
    {
        var invoice = new Invoice(contact, "INV-" + number, InvoiceTypes.Standard, new DateOnly(2031, 5, 1), "CHF");
        invoice.ApplyFiscalTotals(0m, gross);
        if (collected is { } amount)
        {
            invoice.ApplyCollected(amount);
        }

        return invoice;
    }

    private static Mock<ITenantProvider> TenantContext(Guid? id)
    {
        var context = new Mock<ITenantProvider>();
        _ = context.SetupGet(c => c.TenantId).Returns(id);
        return context;
    }

    private static Mock<IDateTimeProvider> Clock()
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.SetupGet(c => c.UtcNow).Returns(s_now);
        return clock;
    }
}
