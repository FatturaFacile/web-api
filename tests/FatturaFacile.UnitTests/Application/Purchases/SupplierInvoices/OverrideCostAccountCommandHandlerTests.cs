// <copyright file="OverrideCostAccountCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class OverrideCostAccountCommandHandlerTests
{
    private readonly PassiveInvoicesHarness _harness = new();
    private readonly Guid _account = Guid.NewGuid();

    [Fact]
    public async Task Override_WithoutLinesSetsTheAccountOnTheDocumentAndEveryLine()
    {
        var invoice = _harness.AddInvoice();
        var first = _harness.AddLine(invoice, "A", 1);
        var second = _harness.AddLine(invoice, "B", 2);

        var dto = await Handler().Handle(new OverrideCostAccountCommand(invoice.Id, _account, null), CancellationToken.None);

        Assert.Equal(_account, dto.CostAccountId);
        Assert.Equal(PassiveInvoiceStatuses.CostSourceManual, dto.CostAccountSource);
        Assert.All(new[] { first, second }, line =>
        {
            Assert.Equal(_account, line.CostAccountId);
            Assert.Equal(PassiveInvoiceStatuses.CostSourceManual, line.CostAccountSource);
        });
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Override_WithLinesOnlyChangesThoseLines()
    {
        var invoice = _harness.AddInvoice();
        var chosen = _harness.AddLine(invoice, "A", 1);
        var other = _harness.AddLine(invoice, "B", 2);

        var dto = await Handler().Handle(new OverrideCostAccountCommand(invoice.Id, _account, [chosen.Id.ToString()]), CancellationToken.None);

        Assert.Equal(_account, chosen.CostAccountId);
        Assert.Null(other.CostAccountId);
        Assert.Null(dto.CostAccountId);
    }

    [Fact]
    public async Task Override_WithAnEmptyListBehavesAsWithoutLines()
    {
        var invoice = _harness.AddInvoice();

        var dto = await Handler().Handle(new OverrideCostAccountCommand(invoice.Id, _account, []), CancellationToken.None);

        Assert.Equal(_account, dto.CostAccountId);
    }

    [Fact]
    public async Task Override_UnknownDocument_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new OverrideCostAccountCommand(Guid.NewGuid(), _account, null), CancellationToken.None));

    [Fact]
    public async Task Override_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Override_ReclassifiesTheLinesOfAPostedDocumentFromTheirOldAccount()
    {
        var invoice = _harness.AddInvoice();
        var old = Guid.NewGuid();
        var first = _harness.AddLine(invoice, "A", 1);
        first.SetCostAccount(old, PassiveInvoiceStatuses.CostSourceRule);
        var second = _harness.AddLine(invoice, "B", 2);
        invoice.SetCostAccount(Guid.NewGuid(), PassiveInvoiceStatuses.CostSourceRule);
        var documentAccount = invoice.CostAccountId;
        IReadOnlyList<(PassiveInvoiceLine Line, Guid? OldAccountId)>? changes = null;
        _harness.Journal
            .Setup(j => j.ReclassifyAsync(invoice, It.IsAny<IReadOnlyList<(PassiveInvoiceLine Line, Guid? OldAccountId)>>(), _account, It.IsAny<CancellationToken>()))
            .Callback((PassiveInvoice _, IReadOnlyList<(PassiveInvoiceLine Line, Guid? OldAccountId)> moved, Guid _, CancellationToken _) => changes = moved)
            .ReturnsAsync((Guid?)null);

        _ = await Handler().Handle(new OverrideCostAccountCommand(invoice.Id, _account, null), CancellationToken.None);

        Assert.Equal([(first, (Guid?)old), (second, documentAccount)], changes!);
    }

    private OverrideCostAccountCommandHandler Handler() => new(_harness.Invoices, _harness.Lines, _harness.Journal.Object, _harness.Assembler, _harness.UnitOfWork.Object);
}
