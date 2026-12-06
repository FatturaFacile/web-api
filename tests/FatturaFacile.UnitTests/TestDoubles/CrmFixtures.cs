// <copyright file="CrmFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.TestDoubles;

public static class CrmFixtures
{
    public static DateTime Now { get; } = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    public static Optional<T> Set<T>(T value) => new(value);

    public static Contact Contact(string company, string type = ContactTypes.Customer, string country = "CH", Guid? parent = null, int ageDays = 0)
    {
        var contact = new Contact(type, country);
        contact.SetLegalProfile(LegalTypes.Company, company, null, null);
        contact.SetParent(parent, parent is null ? null : "group");
        contact.StampCreated(Now.AddDays(-ageDays), by: null);
        return contact;
    }

    public static ContactAddress Address(Guid contact, string type = ContactAddressTypes.Billing, bool isDefault = false, int ageDays = 0)
    {
        var address = new ContactAddress(contact, "Main St", "8000", "Zurich", "CH");
        address.SetType(type);
        address.SetDefault(isDefault);
        address.StampCreated(Now.AddDays(-ageDays), by: null);
        return address;
    }

    public static ContactPerson Person(Guid contact, string lastName, bool isPrimary = false, int ageDays = 0)
    {
        var person = new ContactPerson(contact, lastName);
        person.SetPrimary(isPrimary);
        person.StampCreated(Now.AddDays(-ageDays), by: null);
        return person;
    }
}
