// <copyright file="PrivacyErasureServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using Moq;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

/// <summary>Unit tests for the erasure service and the linked record counter.</summary>
public sealed class PrivacyErasureServiceTests
{
    private static readonly DateTime Now = CrmFixtures.Now;
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now);

    private readonly InMemoryRepository<Contact> contacts = new();
    private readonly InMemoryRepository<ContactAddress> addresses = new();
    private readonly InMemoryRepository<ContactPerson> persons = new();
    private readonly InMemoryRepository<Invoice> invoices = new();
    private readonly InMemoryRepository<Quote> quotes = new();
    private readonly InMemoryRepository<SalesOrder> orders = new();
    private readonly InMemoryRepository<DeliveryNote> notes = new();
    private readonly InMemoryRepository<SalesReturn> returns = new();
    private readonly PrivacyErasureService service;
    private readonly ContactLinkedRecordCounter counter;

    /// <summary>Initializes a new instance of the <see cref="PrivacyErasureServiceTests"/> class.</summary>
    public PrivacyErasureServiceTests()
    {
        counter = new ContactLinkedRecordCounter(quotes, orders, notes, invoices, returns);
        service = new PrivacyErasureService(contacts, addresses, persons, invoices, counter, new SurveyPrivacyEraser(new InMemoryRepository<SurveyResponse>(), Mock.Of<ISurveyVoiceStore>()));
    }

    [Fact]
    public Task Execute_FailsForAnUnknownContact() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => service.ExecuteAsync(Guid.NewGuid(), Now, CancellationToken.None));

    [Fact]
    public async Task Execute_OnHoldRetainsAddressesAndLinkedRecordsButStillAnonymisesPersons()
    {
        var contact = CrmFixtures.Contact("Acme");
        contacts.Items.Add(contact);
        addresses.Items.Add(CrmFixtures.Address(contact.Id));
        var person = CrmFixtures.Person(contact.Id, "Doe");
        persons.Items.Add(person);
        invoices.Items.Add(new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, Today, "CHF"));
        quotes.Items.Add(new Quote(contact.Id, "QT-1", Today, "CHF"));
        orders.Items.Add(new SalesOrder(contact.Id, "SO-1", Today, "CHF"));
        notes.Items.Add(new DeliveryNote(contact.Id, "DDT-1", Today));
        returns.Items.Add(new SalesReturn(contact.Id, "RET-1", Today, "damaged"));

        var outcome = await service.ExecuteAsync(contact.Id, Now, CancellationToken.None);

        Assert.Equal("Acme", contact.CompanyName);
        Assert.Equal(PersonalDataAnonymizer.Redacted, person.LastName);
        Assert.Equal(1, outcome.LegalHolds.GetArrayLength());
        Assert.Equal(6, outcome.Summary.GetProperty("retained_records").GetArrayLength());
    }

    [Fact]
    public async Task Execute_SkipsAddressesAndPersonsThatAreAlreadyAnonymised()
    {
        var contact = CrmFixtures.Contact("Acme");
        contacts.Items.Add(contact);
        var address = CrmFixtures.Address(contact.Id);
        PersonalDataAnonymizer.Anonymise(address);
        addresses.Items.Add(address);
        var person = CrmFixtures.Person(contact.Id, "Gone");
        PersonalDataAnonymizer.Anonymise(person);
        persons.Items.Add(person);

        var outcome = await service.ExecuteAsync(contact.Id, Now, CancellationToken.None);

        Assert.Equal(0, outcome.LegalHolds.GetArrayLength());
        Assert.Equal(0, outcome.Summary.GetProperty("anonymised_records").GetArrayLength());
        Assert.Equal(0, outcome.Summary.GetProperty("retained_records").GetArrayLength());
    }

    [Fact]
    public async Task Counter_ReturnsZeroForUnknownTables() =>
        Assert.Equal(0, await counter.CountAsync("unknown", Guid.NewGuid(), CancellationToken.None));
}
