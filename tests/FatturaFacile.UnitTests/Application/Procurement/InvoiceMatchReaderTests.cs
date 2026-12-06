// <copyright file="InvoiceMatchReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchReaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;
    private readonly Guid _contact;
    private readonly PurchaseOrder _order;
    private readonly PurchaseOrderLine _orderLine;
    private readonly PassiveInvoice _invoice;

    public InvoiceMatchReaderTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
        _contact = _harness.AddContact("Alpha Spa").Id;
        (_, _order, _orderLine) = _data.AddOrder();
        _order.MirrorPoNumber();
        (_invoice, _) = _data.AddInvoice(_contact);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Require_ReturnsTheRun()
    {
        var run = _harness.AddMatchRun(_invoice, _order);

        Assert.Same(run, await Reader().RequireAsync(run.Id, CancellationToken.None));
    }

    [Fact]
    public async Task Require_AnUnknownRunIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Reader().RequireAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task Present_AddsTheInvoiceTheSupplierNameAndTheOrderNumberWithoutDetail()
    {
        var run = _harness.AddMatchRun(_invoice, _order);
        _ = _harness.AddMatchLine(run, _orderLine, 3m);

        var dto = Assert.Single(await Reader().PresentAsync([run], CancellationToken.None));

        Assert.Equal((run.Id, _invoice.InvoiceNumber, "Alpha Spa", _order.PoNumber), (dto.Id, dto.InvoiceNumber, dto.SupplierName, dto.PoNumber));
        Assert.Null(dto.Lines);
        Assert.Null(dto.Resolutions);
    }

    [Fact]
    public async Task Present_ARunWithoutOrderOrKnownSupplierHasNoNames()
    {
        var (orphan, _) = _data.AddInvoice(Guid.NewGuid());
        var run = _harness.AddMatchRun(orphan, null);

        var dto = Assert.Single(await Reader().PresentAsync([run], CancellationToken.None));

        Assert.Null(dto.SupplierName);
        Assert.Null(dto.PoNumber);
    }

    [Fact]
    public async Task Present_ARunWhoseInvoiceIsGoneHasNoInvoiceFields()
    {
        var gone = new InvoiceMatchingRun(Guid.NewGuid(), InvoiceMatchTypes.ThreeWay, InvoiceMatchStatuses.Matched, _harness.Now);
        _harness.Repository<InvoiceMatchingRun>().Items.Add(gone);

        var dto = Assert.Single(await Reader().PresentAsync([gone], CancellationToken.None));

        Assert.Null(dto.InvoiceNumber);
        Assert.Null(dto.SupplierName);
    }

    [Fact]
    public async Task PresentDetail_IncludesTheLinesInOrderAndTheResolutionsWithTheActorName()
    {
        var run = _harness.AddMatchRun(_invoice, _order);
        var second = AddLine(run, 2);
        var first = AddLine(run, 1);
        var actor = Guid.NewGuid();
        _ = _harness.Users.Setup(u => u.FindAsync(actor, It.IsAny<CancellationToken>())).ReturnsAsync(new UserInfo { Id = actor, Name = "Anna Rossi", Email = "anna@test", Locale = "en" });
        var late = AddResolution(run, _harness.Now.AddHours(2), actor, "override");
        var early = AddResolution(run, _harness.Now.AddHours(1), null, "rematch");

        var dto = await Reader().PresentDetailAsync(run, CancellationToken.None);

        Assert.Equal([first.Id, second.Id], dto.Lines!.Select(l => l.Id));
        Assert.Equal([early.Id, late.Id], dto.Resolutions!.Select(r => r.Id));
        Assert.Null(dto.Resolutions![0].ActorName);
        Assert.Equal("Anna Rossi", dto.Resolutions[1].ActorName);
    }

    [Fact]
    public async Task PresentDetail_AnActorThatCannotBeFoundHasNoName()
    {
        var run = _harness.AddMatchRun(_invoice, _order);
        _ = AddResolution(run, _harness.Now, Guid.NewGuid(), "override");

        var dto = await Reader().PresentDetailAsync(run, CancellationToken.None);

        _ = Assert.Single(dto.Resolutions!);
    }

    [Fact]
    public async Task Present_RejectsMissingArguments()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reader().PresentAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reader().PresentDetailAsync(null!, CancellationToken.None));
    }

    private InvoiceMatchLine AddLine(InvoiceMatchingRun run, int number)
    {
        var line = new InvoiceMatchLine(run.Id, number, InvoiceMatchLineStatuses.Matched);
        line.AssignTenant(_harness.Tenant);
        _harness.Repository<InvoiceMatchLine>().Items.Add(line);
        return line;
    }

    private InvoiceMatchResolution AddResolution(InvoiceMatchingRun run, DateTime at, Guid? actor, string action)
    {
        var resolution = new InvoiceMatchResolution(run.Id, run.PassiveInvoiceId, action, at);
        resolution.AssignTenant(_harness.Tenant);
        resolution.Describe(InvoiceMatchStatuses.BlockedDiscrepancy, InvoiceMatchStatuses.OverrideApproved, "Reason", actor, null);
        _harness.Repository<InvoiceMatchResolution>().Items.Add(resolution);
        return resolution;
    }

    private InvoiceMatchReader Reader() => _harness.Service<InvoiceMatchReader>();
}
