// <copyright file="ContactQueryHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.CustomFields;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Contacts;

public sealed class ContactQueryHandlersTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly InMemoryRepository<ContactAddress> _addresses = new();
    private readonly InMemoryRepository<ContactPerson> _persons = new();

    [Fact]
    public async Task Get_ReturnsTheContactWithOrderedChildren()
    {
        var contact = Contact("Acme");
        _contacts.Items.Add(contact);
        _addresses.Items.Add(Address(contact.Id, ContactAddressTypes.Shipping, ageDays: 3));
        _addresses.Items.Add(Address(contact.Id, isDefault: true, ageDays: 1));
        _persons.Items.Add(Person(contact.Id, "Zed"));
        _persons.Items.Add(Person(contact.Id, "Abe"));
        _persons.Items.Add(Person(contact.Id, "Mid", isPrimary: true));
        _addresses.Items.Add(Address(Guid.NewGuid()));
        var handler = new GetContactQueryHandler(_contacts, _addresses, _persons, TestMapper.Create());

        var dto = await handler.Handle(new GetContactQuery(contact.Id), CancellationToken.None);

        Assert.Equal("Acme", dto.CompanyName);
        Assert.Equal(2, dto.Addresses!.Count);
        Assert.True(dto.Addresses[0].IsDefault);
        Assert.Equal(["Mid", "Abe", "Zed"], dto.Persons!.Select(p => p.LastName));
    }

    [Fact]
    public async Task Get_UnknownOrNull_Fails()
    {
        var handler = new GetContactQueryHandler(_contacts, _addresses, _persons, TestMapper.Create());

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetContactQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesTheContactItsChildrenAndDetachesSubsidiaries()
    {
        var contact = Contact("Acme");
        var child = Contact("Child", parent: contact.Id);
        var unrelated = Contact("Other");
        _contacts.Items.Add(contact);
        _contacts.Items.Add(child);
        _contacts.Items.Add(unrelated);
        _addresses.Items.Add(Address(contact.Id));
        _addresses.Items.Add(Address(unrelated.Id));
        _persons.Items.Add(Person(contact.Id, "Doe"));
        var unitOfWork = new Mock<FatturaFacile.Domain.Repositories.IUnitOfWork>();
        var handler = new DeleteContactCommandHandler(_contacts, _addresses, _persons, unitOfWork.Object);

        var result = await handler.Handle(new DeleteContactCommand(contact.Id), CancellationToken.None);

        Assert.True(result);
        Assert.DoesNotContain(contact, _contacts.Items);
        Assert.Single(_addresses.Items);
        Assert.Empty(_persons.Items);
        Assert.Null(child.ParentId);
        Assert.Null(child.HierarchyType);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_UnknownOrNull_Fails()
    {
        var handler = new DeleteContactCommandHandler(_contacts, _addresses, _persons, Mock.Of<FatturaFacile.Domain.Repositories.IUnitOfWork>());

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContactCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersByScopeTypeCountryAndSearch()
    {
        var customer = Contact("Alpha Customer", ContactTypes.Customer, "CH", ageDays: 1);
        customer.SetChannels("alpha@x.ch", null);
        var client = Contact("Beta Client", ContactTypes.Client, "IT", ageDays: 2);
        var both = Contact("Gamma Both", ContactTypes.Both, "CH", ageDays: 3);
        var supplier = Contact("Delta Supplier", ContactTypes.Supplier, "DE", ageDays: 4);
        var lead = Contact("Epsilon Lead", ContactTypes.Lead, "CH", ageDays: 5);
        lead.SetFiscalIdentifiers("IT99", "fcode1", "che77", null);
        var person = new Contact(ContactTypes.Customer, "CH");
        person.SetLegalProfile(LegalTypes.Person, null, "Zoe", "Zeta");
        person.StampCreated(Now.AddDays(-6), by: null);
        foreach (var c in new[] { customer, client, both, supplier, lead, person })
        {
            _contacts.Items.Add(c);
        }

        var handler = CreateListHandler();

        Assert.Equal(6, (await handler.Handle(new ListContactsQuery(GridRequest.Default), CancellationToken.None)).Page!.Total);
        Assert.Equal(
            ["Alpha Customer", "Beta Client", "Gamma Both", "Zoe Zeta"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, ContactListScope.Clients), CancellationToken.None)));
        Assert.Equal(
            ["Gamma Both", "Delta Supplier"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, ContactListScope.Suppliers), CancellationToken.None)));
        Assert.Equal(
            ["Alpha Customer", "Beta Client", "Gamma Both", "Zoe Zeta"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Type: " customer "), CancellationToken.None)));
        Assert.Equal(
            ["Alpha Customer", "Beta Client", "Gamma Both", "Zoe Zeta"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Type: ContactTypes.Client), CancellationToken.None)));
        Assert.Equal(
            ["Epsilon Lead"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Type: ContactTypes.Lead), CancellationToken.None)));
        Assert.Equal(
            ["Beta Client"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Country: " it "), CancellationToken.None)));
        Assert.Equal(
            ["Alpha Customer"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Search: " ALPHA "), CancellationToken.None)));
        Assert.Equal(
            ["Epsilon Lead"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Search: "FCODE"), CancellationToken.None)));
        Assert.Equal(
            ["Epsilon Lead"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Search: "che77"), CancellationToken.None)));
        Assert.Equal(
            ["Zoe Zeta"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Search: "zeta"), CancellationToken.None)));
        Assert.Equal(
            ["Epsilon Lead"],
            Names(await handler.Handle(new ListContactsQuery(GridRequest.Default, Search: "it99"), CancellationToken.None)));
        Assert.Equal(6, (await handler.Handle(new ListContactsQuery(GridRequest.Default, Type: " ", Country: " ", Search: " "), CancellationToken.None)).Page!.Total);
    }

    [Fact]
    public async Task List_AppliesTheGridPaginationSortAndColumnValues()
    {
        for (var index = 0; index < 5; index++)
        {
            _contacts.Items.Add(Contact("C" + index.ToString(System.Globalization.CultureInfo.InvariantCulture), country: index % 2 == 0 ? "CH" : "IT", ageDays: index));
        }

        var handler = CreateListHandler();

        var page = await handler.Handle(new ListContactsQuery(new GridRequest(page: 2, perPage: 2) { SortBy = "company_name", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await handler.Handle(new ListContactsQuery(GridRequest.Parse([new("grid_values", ["country"])])), CancellationToken.None);

        Assert.Equal(["C2", "C1"], page.Page!.Items.Select(c => c.CompanyName));
        Assert.Equal(5, page.Page.Total);
        Assert.True(values.IsValues);
        Assert.Equal(2, values.Values!.Values.Count);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Columns_ExposeTheStoredAttributes() =>
        Assert.True(ContactListing.Columns.TryGet("vat_number", out _));

    private static string[] Names(GridResult<ContactDto> result) =>
        [.. result.Page!.Items.Select(c => c.CompanyName ?? $"{c.FirstName} {c.LastName}")];

    private ListContactsQueryHandler CreateListHandler() =>
        new(_contacts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create(), CustomFieldSearchStub.Create());
}
