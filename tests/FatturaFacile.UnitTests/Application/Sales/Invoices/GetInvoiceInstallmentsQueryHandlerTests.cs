// <copyright file="GetInvoiceInstallmentsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class GetInvoiceInstallmentsQueryHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Get_ListsTheInstallmentsWithWhatIsPaid()
    {
        var invoice = _invoices.AddInvoice(posted: true, gross: 100m, tax: 0m);
        invoice.ApplyCollected(60m);
        _invoices.InvoiceInstallments.Items.Add(new InvoiceInstallment(invoice.Id, 1, SalesFixtures.Today.AddDays(10), 50m));
        _invoices.InvoiceInstallments.Items.Add(new InvoiceInstallment(invoice.Id, 2, SalesFixtures.Today.AddDays(20), 50m));

        var dto = await Handler().Handle(new GetInvoiceInstallmentsQuery(invoice.Id), CancellationToken.None);

        Assert.Equal((invoice.Id, "EUR"), (dto.InvoiceId, dto.Currency));
        Assert.Equal([50m, 10m], dto.Installments.Select(i => i.Paid));
        Assert.Equal([0m, 40m], dto.Installments.Select(i => i.Open));
    }

    [Fact]
    public async Task Get_AnInvoiceWithoutInstallmentsHasASingleOne()
    {
        var invoice = _invoices.AddInvoice(gross: 100m, tax: 0m);

        var dto = await Handler().Handle(new GetInvoiceInstallmentsQuery(invoice.Id), CancellationToken.None);

        Assert.Equal(100m, Assert.Single(dto.Installments).Amount);
    }

    [Fact]
    public async Task Get_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetInvoiceInstallmentsQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Get_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetInvoiceInstallmentsQueryHandler Handler() => new(_invoices.Invoices, _invoices.Installments);
}
