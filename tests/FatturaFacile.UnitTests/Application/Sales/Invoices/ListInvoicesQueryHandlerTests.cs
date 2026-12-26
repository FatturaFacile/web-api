// <copyright file="ListInvoicesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.CustomFields;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class ListInvoicesQueryHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task List_ReturnsNewestFirstWithContactAndOrderedLines()
    {
        var acme = _invoices.Sales.AddContact("Acme");
        var old = _invoices.AddInvoice("INV-1", contact: acme.Id, date: new DateOnly(2026, 1, 1));
        var recent = _invoices.AddInvoice("INV-2", contact: acme.Id, date: new DateOnly(2026, 2, 1));
        _ = _invoices.AddInvoiceItem(recent, "B", 1);
        _ = _invoices.AddInvoiceItem(recent, "A", 0);
        _ = _invoices.AddInvoiceItem(old, "C", 0);

        var result = await Handler().Handle(new ListInvoicesQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal(["INV-2", "INV-1"], rows.Select(i => i.InvoiceNumber));
        Assert.Equal(["A", "B"], rows[0].Items!.Select(i => i.Description));
        Assert.All(rows, i => Assert.Equal("Acme", i.Contact!.Name));
    }

    [Fact]
    public async Task List_WithoutContactOrLinesLeavesThemEmpty()
    {
        _ = _invoices.AddInvoice("INV-1");

        var result = await Handler().Handle(new ListInvoicesQuery(GridRequest.Default), CancellationToken.None);

        var row = Assert.Single(result.Page!.Items);
        Assert.Null(row.Contact);
        Assert.Empty(row.Items!);
    }

    [Fact]
    public async Task List_FiltersByPaymentStatusAndJurisdictionIgnoringBlankFilters()
    {
        var paid = _invoices.AddInvoice("INV-1");
        paid.ApplyCollected(paid.AmountDue);
        paid.SetFiscalFlags("CH", false, false);
        _ = _invoices.AddInvoice("INV-2");
        var handler = Handler();

        var byStatus = await handler.Handle(new ListInvoicesQuery(GridRequest.Default, " paid "), CancellationToken.None);
        var byJurisdiction = await handler.Handle(new ListInvoicesQuery(GridRequest.Default, null, " ch "), CancellationToken.None);
        var blank = await handler.Handle(new ListInvoicesQuery(GridRequest.Default, " ", " ", " "), CancellationToken.None);

        Assert.Equal(["INV-1"], byStatus.Page!.Items.Select(i => i.InvoiceNumber));
        Assert.Equal(["INV-1"], byJurisdiction.Page!.Items.Select(i => i.InvoiceNumber));
        Assert.Equal(2, blank.Page!.Total);
    }

    [Fact]
    public async Task List_SearchesTheNumberAndTheNamesOfTheContact()
    {
        var company = _invoices.Sales.AddContact("Globex");
        var person = new Contact(ContactTypes.Customer, "CH");
        person.SetLegalProfile(LegalTypes.Person, null, "Mario", "Rossi");
        _invoices.Sales.Contacts.Items.Add(person);
        _ = _invoices.AddInvoice("INV-100", contact: company.Id);
        _ = _invoices.AddInvoice("INV-200", contact: person.Id);
        _ = _invoices.AddInvoice("INV-300");
        var handler = Handler();

        var byNumber = await handler.Handle(new ListInvoicesQuery(GridRequest.Default, Search: " INV-300 "), CancellationToken.None);
        var byCompany = await handler.Handle(new ListInvoicesQuery(GridRequest.Default, Search: "Globex"), CancellationToken.None);
        var byFirst = await handler.Handle(new ListInvoicesQuery(GridRequest.Default, Search: "Mario"), CancellationToken.None);
        var byLast = await handler.Handle(new ListInvoicesQuery(GridRequest.Default, Search: "Rossi"), CancellationToken.None);

        Assert.Equal(["INV-300"], byNumber.Page!.Items.Select(i => i.InvoiceNumber));
        Assert.Equal(["INV-100"], byCompany.Page!.Items.Select(i => i.InvoiceNumber));
        Assert.Equal(["INV-200"], byFirst.Page!.Items.Select(i => i.InvoiceNumber));
        Assert.Equal(["INV-200"], byLast.Page!.Items.Select(i => i.InvoiceNumber));
    }

    [Fact]
    public async Task List_AppliesThePaginationSortAndColumnValues()
    {
        for (var index = 0; index < 5; index++)
        {
            _ = _invoices.AddInvoice("INV-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        var handler = Handler();

        var page = await handler.Handle(new ListInvoicesQuery(new GridRequest(page: 2, perPage: 2) { SortBy = "invoice_number", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await handler.Handle(new ListInvoicesQuery(GridRequest.Parse([new("grid_values", ["payment_status"])])), CancellationToken.None);

        Assert.Equal(["INV-2", "INV-1"], page.Page!.Items.Select(i => i.InvoiceNumber));
        Assert.Equal(5, page.Page.Total);
        Assert.True(values.IsValues);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListInvoicesQueryHandler Handler() =>
        new(_invoices.Invoices, _invoices.InvoiceItems, _invoices.Sales.Contacts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create(), CustomFieldSearchStub.Create());
}
