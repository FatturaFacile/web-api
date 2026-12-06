// <copyright file="ContactProjectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Contacts;

public sealed class ContactProjectionTests
{
    [Fact]
    public void Assemble_OrdersTheChildren_AndRejectsNulls()
    {
        var mapper = TestMapper.Create();
        var contact = Contact("Acme");

        var dto = ContactProjection.Assemble(
            mapper,
            contact,
            [Address(contact.Id, ageDays: 2), Address(contact.Id, isDefault: true, ageDays: 1)],
            [Person(contact.Id, "B"), Person(contact.Id, "A")]);

        Assert.True(dto.Addresses![0].IsDefault);
        Assert.Equal(["A", "B"], dto.Persons!.Select(p => p.LastName));
        Assert.Throws<ArgumentNullException>(() => ContactProjection.Assemble(null!, contact, [], []));
        Assert.Throws<ArgumentNullException>(() => ContactProjection.Assemble(mapper, null!, [], []));
        Assert.Throws<ArgumentNullException>(() => ContactProjection.Assemble(mapper, contact, null!, []));
        Assert.Throws<ArgumentNullException>(() => ContactProjection.Assemble(mapper, contact, [], null!));
    }

    [Fact]
    public void AddressInput_IsEmpty_OnlyWithoutAnyField()
    {
        Assert.True(new ContactAddressInput(null, null, null, null, null, null).IsEmpty);
        Assert.False(new ContactAddressInput(null, null, null, null, null, "CH").IsEmpty);
    }
}
