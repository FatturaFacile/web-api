// <copyright file="ContactAddressHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Addresses;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Addresses;

public sealed class ContactAddressHandlersTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly InMemoryRepository<ContactAddress> _addresses = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Contact _contact = Contact("Acme");

    public ContactAddressHandlersTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
        _contacts.Items.Add(_contact);
    }

    [Fact]
    public async Task List_ReturnsTheAddressesOfTheContactDefaultFirstWithTheTypeFilter()
    {
        var old = Address(_contact.Id, ContactAddressTypes.Shipping, ageDays: 5);
        var preferred = Address(_contact.Id, isDefault: true, ageDays: 1);
        _addresses.Items.Add(old);
        _addresses.Items.Add(preferred);
        _addresses.Items.Add(Address(Guid.NewGuid()));
        var handler = new ListContactAddressesQueryHandler(_contacts, _addresses, TestMapper.Create());

        var all = await handler.Handle(new ListContactAddressesQuery(_contact.Id), CancellationToken.None);
        var shipping = await handler.Handle(new ListContactAddressesQuery(_contact.Id, " shipping "), CancellationToken.None);
        var blank = await handler.Handle(new ListContactAddressesQuery(_contact.Id, " "), CancellationToken.None);

        Assert.Equal([preferred.Id, old.Id], all.Select(a => a.Id));
        Assert.Equal([old.Id], shipping.Select(a => a.Id));
        Assert.Equal(2, blank.Count);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListContactAddressesQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Save_Create_MakesTheFirstAddressOfATypeTheDefault()
    {
        var dto = await CreateSaveHandler().Handle(NewCommand(), CancellationToken.None);

        var stored = Assert.Single(_addresses.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.True(dto.IsDefault);
        Assert.Equal("CH", dto.Country);
        Assert.Equal(ContactAddressTypes.Shipping, dto.Type);
        Assert.Equal("Home", dto.Label);
        Assert.Equal(Tenant, stored.TenantId);
    }

    [Fact]
    public async Task Save_Create_LeavesTheExistingDefaultWhenOneExists()
    {
        var existing = Address(_contact.Id, ContactAddressTypes.Shipping, isDefault: true);
        _addresses.Items.Add(existing);

        var dto = await CreateSaveHandler().Handle(NewCommand(), CancellationToken.None);

        Assert.False(dto.IsDefault);
        Assert.True(existing.IsDefault);
    }

    [Fact]
    public async Task Save_CreateAsDefault_DemotesTheOthersOfTheSameTypeOnly()
    {
        var sameType = Address(_contact.Id, ContactAddressTypes.Shipping, isDefault: true);
        var otherType = Address(_contact.Id, ContactAddressTypes.Billing, isDefault: true);
        var notDefault = Address(_contact.Id, ContactAddressTypes.Shipping);
        _addresses.Items.Add(sameType);
        _addresses.Items.Add(otherType);
        _addresses.Items.Add(notDefault);
        var command = NewCommand() with { IsDefault = Set<bool?>(true) };

        var dto = await CreateSaveHandler().Handle(command, CancellationToken.None);

        Assert.True(dto.IsDefault);
        Assert.False(sameType.IsDefault);
        Assert.True(otherType.IsDefault);
        Assert.False(notDefault.IsDefault);
    }

    [Fact]
    public async Task Save_CreateWithExplicitFalseOrNull_IsNotDefault()
    {
        var explicitFalse = await CreateSaveHandler().Handle(NewCommand() with { IsDefault = Set<bool?>(false) }, CancellationToken.None);
        var explicitNull = await CreateSaveHandler().Handle(NewCommand() with { IsDefault = Set<bool?>(null) }, CancellationToken.None);

        Assert.False(explicitFalse.IsDefault);
        Assert.False(explicitNull.IsDefault);
    }

    [Fact]
    public async Task Save_Update_ChangesOnlyTheSuppliedGroups()
    {
        var address = Address(_contact.Id, isDefault: true);
        _addresses.Items.Add(address);
        var handler = CreateSaveHandler();

        _ = await handler.Handle(new SaveContactAddressCommand(_contact.Id, address.Id), CancellationToken.None);
        Assert.Equal("Main St", address.Street);
        Assert.True(address.IsDefault);

        _ = await handler.Handle(
            new SaveContactAddressCommand(_contact.Id, address.Id)
            {
                Type = Set<string?>(ContactAddressTypes.Other),
                Label = Set<string?>("L"),
                Street = Set<string?>("New Rd"),
                Country = Set<string?>("it"),
            },
            CancellationToken.None);

        Assert.Equal(ContactAddressTypes.Other, address.Type);
        Assert.Equal("L", address.Label);
        Assert.Equal("New Rd", address.Street);
        Assert.Equal("8000", address.PostalCode);
        Assert.Equal("IT", address.Country);
        Assert.True(address.IsDefault);

        _ = await handler.Handle(new SaveContactAddressCommand(_contact.Id, address.Id) { City = Set<string?>("Bern") }, CancellationToken.None);
        Assert.Equal("Bern", address.City);
        Assert.Equal("IT", address.Country);

        _ = await handler.Handle(new SaveContactAddressCommand(_contact.Id, address.Id) { IsDefault = Set<bool?>(false) }, CancellationToken.None);
        Assert.False(address.IsDefault);
    }

    [Fact]
    public async Task Save_UnknownContactOrForeignAddress_IsNotFound()
    {
        var foreign = Address(Guid.NewGuid());
        _addresses.Items.Add(foreign);
        var handler = CreateSaveHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SaveContactAddressCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SaveContactAddressCommand(_contact.Id, foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SaveContactAddressCommand(_contact.Id, Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_PromotesTheOldestRemainingAddressOfTheTypeWhenTheDefaultGoes()
    {
        var deleted = Address(_contact.Id, isDefault: true, ageDays: 1);
        var oldest = Address(_contact.Id, ageDays: 9);
        var newer = Address(_contact.Id, ageDays: 2);
        var otherType = Address(_contact.Id, ContactAddressTypes.Shipping, ageDays: 20);
        foreach (var a in new[] { deleted, oldest, newer, otherType })
        {
            _addresses.Items.Add(a);
        }

        var result = await CreateDeleteHandler().Handle(new DeleteContactAddressCommand(_contact.Id, deleted.Id), CancellationToken.None);

        Assert.True(result);
        Assert.DoesNotContain(deleted, _addresses.Items);
        Assert.True(oldest.IsDefault);
        Assert.False(newer.IsDefault);
        Assert.False(otherType.IsDefault);
    }

    [Fact]
    public async Task Delete_NonDefaultOrLastAddress_PromotesNobody()
    {
        var only = Address(_contact.Id, isDefault: true);
        var plain = Address(_contact.Id);
        _addresses.Items.Add(only);
        _addresses.Items.Add(plain);
        var handler = CreateDeleteHandler();

        _ = await handler.Handle(new DeleteContactAddressCommand(_contact.Id, plain.Id), CancellationToken.None);
        Assert.True(only.IsDefault);
        _ = await handler.Handle(new DeleteContactAddressCommand(_contact.Id, only.Id), CancellationToken.None);
        Assert.Empty(_addresses.Items);
    }

    [Fact]
    public async Task Delete_UnknownContactOrAddress_IsNotFound()
    {
        var foreign = Address(Guid.NewGuid());
        _addresses.Items.Add(foreign);
        var handler = CreateDeleteHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContactAddressCommand(Guid.NewGuid(), foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContactAddressCommand(_contact.Id, foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task SetDefault_DemotesTheOtherDefaultsOfTheType()
    {
        var current = Address(_contact.Id, isDefault: true);
        var target = Address(_contact.Id);
        var shipping = Address(_contact.Id, ContactAddressTypes.Shipping, isDefault: true);
        _addresses.Items.Add(current);
        _addresses.Items.Add(target);
        _addresses.Items.Add(shipping);

        var dto = await CreateSetDefaultHandler().Handle(new SetDefaultContactAddressCommand(_contact.Id, target.Id), CancellationToken.None);

        Assert.True(dto.IsDefault);
        Assert.False(current.IsDefault);
        Assert.True(shipping.IsDefault);
    }

    [Fact]
    public async Task SetDefault_UnknownContactOrAddress_IsNotFound()
    {
        var foreign = Address(Guid.NewGuid());
        _addresses.Items.Add(foreign);
        var handler = CreateSetDefaultHandler();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SetDefaultContactAddressCommand(Guid.NewGuid(), foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SetDefaultContactAddressCommand(_contact.Id, foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private SaveContactAddressCommand NewCommand() => new(_contact.Id)
    {
        Type = Set<string?>(ContactAddressTypes.Shipping),
        Label = Set<string?>("Home"),
        RecipientName = Set<string?>("Ann"),
        Street = Set<string?>("Main St"),
        HouseNumber = Set<string?>("5"),
        PostalCode = Set<string?>("8000"),
        City = Set<string?>("Zurich"),
        StateCanton = Set<string?>("ZH"),
        Country = Set<string?>(" ch "),
        Notes = Set<string?>("n"),
    };

    private SaveContactAddressCommandHandler CreateSaveHandler() =>
        new(_contacts, _addresses, _tenants.Object, _unitOfWork.Object, TestMapper.Create());

    private DeleteContactAddressCommandHandler CreateDeleteHandler() => new(_contacts, _addresses, _unitOfWork.Object);

    private SetDefaultContactAddressCommandHandler CreateSetDefaultHandler() =>
        new(_contacts, _addresses, _unitOfWork.Object, TestMapper.Create());
}
