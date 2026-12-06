// <copyright file="ContactPersonHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Persons;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Persons;

public sealed class ContactPersonHandlersTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly InMemoryRepository<ContactPerson> _persons = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Contact _contact = Contact("Acme");

    public ContactPersonHandlersTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
        _contacts.Items.Add(_contact);
    }

    [Fact]
    public async Task List_ReturnsPrimaryFirstWithTheRoleFilter()
    {
        var sales = Person(_contact.Id, "Zed");
        sales.SetRole(ContactPersonRoles.Sales);
        var primary = Person(_contact.Id, "Mid", isPrimary: true);
        _persons.Items.Add(sales);
        _persons.Items.Add(primary);
        _persons.Items.Add(Person(Guid.NewGuid(), "Foreign"));
        var handler = new ListContactPersonsQueryHandler(_contacts, _persons, TestMapper.Create());

        var all = await handler.Handle(new ListContactPersonsQuery(_contact.Id), CancellationToken.None);
        var filtered = await handler.Handle(new ListContactPersonsQuery(_contact.Id, " sales "), CancellationToken.None);
        var blank = await handler.Handle(new ListContactPersonsQuery(_contact.Id, " "), CancellationToken.None);

        Assert.Equal(["Mid", "Zed"], all.Select(p => p.LastName));
        Assert.Equal(["Zed"], filtered.Select(p => p.LastName));
        Assert.Equal(2, blank.Count);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListContactPersonsQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Save_CreateAsPrimary_DemotesTheCurrentPrimary()
    {
        var current = Person(_contact.Id, "Old", isPrimary: true);
        _persons.Items.Add(current);
        var command = new SaveContactPersonCommand(_contact.Id)
        {
            FirstName = Set<string?>("Ann"),
            LastName = Set<string?>("Doe"),
            JobTitle = Set<string?>("CFO"),
            Role = Set<string?>(ContactPersonRoles.Accounting),
            Email = Set<string?>("a@b.ch"),
            Phone = Set<string?>("1"),
            Mobile = Set<string?>("2"),
            Language = Set<string?>("it"),
            Notes = Set<string?>("n"),
            IsPrimary = Set<bool?>(true),
        };

        var dto = await CreateSaveHandler().Handle(command, CancellationToken.None);

        Assert.True(dto.IsPrimary);
        Assert.False(current.IsPrimary);
        Assert.Equal("Doe", dto.LastName);
        Assert.Equal(ContactPersonRoles.Accounting, dto.Role);
        Assert.Equal(Tenant, Assert.Single(_persons.Added).TenantId);
        Assert.Equal("n", dto.Notes);
    }

    [Fact]
    public async Task Save_CreateWithoutPrimary_KeepsTheCurrentPrimary()
    {
        var current = Person(_contact.Id, "Old", isPrimary: true);
        _persons.Items.Add(current);

        var dto = await CreateSaveHandler().Handle(new SaveContactPersonCommand(_contact.Id) { LastName = Set<string?>("Doe") }, CancellationToken.None);

        Assert.False(dto.IsPrimary);
        Assert.True(current.IsPrimary);
        Assert.Equal(ContactPersonRoles.Other, dto.Role);
    }

    [Fact]
    public async Task Save_Update_ChangesOnlyTheSuppliedGroups()
    {
        var person = Person(_contact.Id, "Doe", isPrimary: true);
        person.SetChannels("a@b.ch", "1", "2", "it");
        _persons.Items.Add(person);
        var handler = CreateSaveHandler();

        _ = await handler.Handle(new SaveContactPersonCommand(_contact.Id, person.Id), CancellationToken.None);
        Assert.Equal("Doe", person.LastName);
        Assert.Equal("a@b.ch", person.Email);
        Assert.True(person.IsPrimary);

        _ = await handler.Handle(new SaveContactPersonCommand(_contact.Id, person.Id) { LastName = Set<string?>("Roe"), Role = Set<string?>(null) }, CancellationToken.None);
        Assert.Equal("Roe", person.LastName);
        Assert.Equal(ContactPersonRoles.Other, person.Role);

        _ = await handler.Handle(new SaveContactPersonCommand(_contact.Id, person.Id) { Phone = Set<string?>("9"), IsPrimary = Set<bool?>(null) }, CancellationToken.None);
        Assert.Equal("9", person.Phone);
        Assert.Equal("a@b.ch", person.Email);
        Assert.False(person.IsPrimary);
    }

    [Fact]
    public async Task Save_UnknownContactOrForeignPerson_IsNotFound()
    {
        var foreign = Person(Guid.NewGuid(), "Foreign");
        _persons.Items.Add(foreign);
        var handler = CreateSaveHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SaveContactPersonCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SaveContactPersonCommand(_contact.Id, foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SaveContactPersonCommand(_contact.Id, Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_PromotesTheOldestRemainingPersonWhenThePrimaryGoes()
    {
        var primary = Person(_contact.Id, "Primary", isPrimary: true, ageDays: 1);
        var oldest = Person(_contact.Id, "Oldest", ageDays: 9);
        var newer = Person(_contact.Id, "Newer", ageDays: 2);
        _persons.Items.Add(primary);
        _persons.Items.Add(oldest);
        _persons.Items.Add(newer);
        var handler = new DeleteContactPersonCommandHandler(_contacts, _persons, _unitOfWork.Object);

        var result = await handler.Handle(new DeleteContactPersonCommand(_contact.Id, primary.Id), CancellationToken.None);
        _ = await handler.Handle(new DeleteContactPersonCommand(_contact.Id, newer.Id), CancellationToken.None);

        Assert.True(result);
        Assert.True(oldest.IsPrimary);
        _ = await handler.Handle(new DeleteContactPersonCommand(_contact.Id, oldest.Id), CancellationToken.None);
        Assert.Empty(_persons.Items);
    }

    [Fact]
    public async Task Delete_UnknownContactOrPerson_IsNotFound()
    {
        var foreign = Person(Guid.NewGuid(), "Foreign");
        _persons.Items.Add(foreign);
        var handler = new DeleteContactPersonCommandHandler(_contacts, _persons, _unitOfWork.Object);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContactPersonCommand(Guid.NewGuid(), foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContactPersonCommand(_contact.Id, foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private SaveContactPersonCommandHandler CreateSaveHandler() =>
        new(_contacts, _persons, _tenants.Object, _unitOfWork.Object, TestMapper.Create());
}
