// <copyright file="SalesHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services every quote handler test needs.
/// </summary>
public sealed class SalesHarness
{
    private int _sequenceNumber;

    public SalesHarness()
    {
        Tenants.SetupGet(t => t.TenantId).Returns(TenantId);
        User.SetupGet(u => u.UserId).Returns(UserId);
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(SalesFixtures.Today);
        Clock.SetupGet(c => c.UtcNow).Returns(SalesFixtures.Now);
        Products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Sequence
            .Setup(s => s.NextAsync(DocumentTypes.Quote, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns((string _, int year, CancellationToken _) =>
            {
                _sequenceNumber++;
                var label = $"QT-{year.ToString(CultureInfo.InvariantCulture)}-{_sequenceNumber.ToString("D4", CultureInfo.InvariantCulture)}";
                return Task.FromResult(new DocumentNumber(label, _sequenceNumber, year));
            });
        Lines = new QuoteLineStore(Items, Tenants.Object);
        Rules = new QuoteLifecycleRules(Calendar.Object);
        Visibility = new QuoteCostVisibility(Memberships, User.Object, Tenants.Object);
        Assembler = new QuoteAssembler(Lines, Contacts, Visibility, TestMapper.Create());
    }

    public Guid TenantId { get; } = Guid.NewGuid();

    public Guid UserId { get; } = Guid.NewGuid();

    public InMemoryRepository<Quote> Quotes { get; } = new();

    public InMemoryRepository<QuoteItem> Items { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IDocumentSequence> Sequence { get; } = new();

    public Mock<IDocumentEventRecorder> Events { get; } = new();

    public Mock<ITenantCalendar> Calendar { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IProductLookup> Products { get; } = new();

    public QuoteLineStore Lines { get; }

    public QuoteLifecycleRules Rules { get; }

    public QuoteCostVisibility Visibility { get; }

    public QuoteAssembler Assembler { get; }

    public Contact AddContact(string company)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, company, null, null);
        Contacts.Items.Add(contact);
        return contact;
    }

    public void GrantRole(string role) => Memberships.Items.Add(new TenantMembership(TenantId, UserId, role));

    public Quote AddQuote(string number = "QT-2026-0001", string status = QuoteStatus.Draft, DateOnly? validUntil = null, Guid? contact = null, int ageDays = 0, DateOnly? date = null)
    {
        var quote = SalesFixtures.Quote(number, status, date, validUntil, contact, TenantId, ageDays);
        Quotes.Items.Add(quote);
        return quote;
    }

    public QuoteItem AddItem(Quote quote, string description = "Line", int position = 0, decimal quantity = 1m, decimal unitPrice = 100m, decimal taxRate = 22m)
    {
        var item = SalesFixtures.Item(quote, description, position, quantity, unitPrice, taxRate);
        Items.Items.Add(item);
        return item;
    }

    public SaveQuoteCommandHandler SaveHandler() => new(Quotes, Lines, Sequence.Object, Events.Object, Rules, Assembler, UnitOfWork.Object);

    public QuoteReviser Reviser() => new(Quotes, Lines, Sequence.Object, Events.Object);
}
