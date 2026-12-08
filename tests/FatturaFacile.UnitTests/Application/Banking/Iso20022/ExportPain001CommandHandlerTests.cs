// <copyright file="ExportPain001CommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class ExportPain001CommandHandlerTests
{
    private static readonly DateTime Now = new(2026, 7, 5, 8, 30, 0, DateTimeKind.Utc);

    private readonly Pain001World _world = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Tenant _tenant = new("Fattura Facile", "Fattura Facile Srl");
    private readonly Mock<ITenantProvider> _tenantProvider = new();

    public ExportPain001CommandHandlerTests()
    {
        _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2026, 7, 5));
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _tenantProvider.SetupGet(t => t.TenantId).Returns(_tenant.Id);
    }

    [Fact]
    public async Task Handle_BuildsTheFileWithTheDefaults()
    {
        var supplier = _world.AddSupplier();
        var invoice = _world.AddInvoice(supplier, "F-1", 122m);
        _ = _world.AddBank(currency: "EUR");

        var file = await Handler().Handle(new ExportPain001Command([invoice.Id.ToString()], null, null, null, null), CancellationToken.None);

        Assert.Equal(("03", "it", "EUR", new DateOnly(2026, 7, 5), Pain001World.DebtorIban, 122m, 1, true), (file.PainVersion, file.Scheme, file.Currency, file.ExecutionDate, file.DebtorIban, file.TotalAmount, file.PaymentsCount, file.SchemaValid));
        Assert.StartsWith("FF20260705083000", file.MessageId, StringComparison.Ordinal);
        Assert.Equal($"pain.001.001.03-{file.MessageId}.xml", file.Filename);
        Assert.Contains("Fattura Facile Srl", file.Xml, StringComparison.Ordinal);
        Assert.Contains("pain.001.001.03", file.Xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_HonoursTheVersionSchemeDateAndAccount()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier(), "F-1", 10m, "CHF");
        var bank = _world.AddBank(currency: "CHF");

        var file = await Handler().Handle(new ExportPain001Command([invoice.Id.ToString()], "09", "ch", new DateOnly(2026, 8, 1), bank.Id), CancellationToken.None);

        Assert.Equal(("09", "ch", "CHF", new DateOnly(2026, 8, 1)), (file.PainVersion, file.Scheme, file.Currency, file.ExecutionDate));
        Assert.Contains("pain.001.001.09", file.Xml, StringComparison.Ordinal);
        Assert.DoesNotContain("SEPA", file.Xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_WithoutAnActiveTenant_LeavesTheDebtorNameEmpty()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier(), "F-1", 10m);
        _ = _world.AddBank(currency: "EUR");
        _tenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        var file = await Handler().Handle(new ExportPain001Command([invoice.Id.ToString()], null, null, null, null), CancellationToken.None);

        Assert.DoesNotContain("Fattura Facile Srl", file.Xml, StringComparison.Ordinal);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportPain001CommandHandler Handler() =>
        new(_world.Planner, _calendar.Object, _clock.Object, new InMemoryRepository<Tenant>(_tenant), _tenantProvider.Object);
}
