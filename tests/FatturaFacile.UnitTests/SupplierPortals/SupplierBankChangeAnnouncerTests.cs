// <copyright file="SupplierBankChangeAnnouncerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Who is warned about a bank detail change, and what the warning may show.</summary>
public sealed class SupplierBankChangeAnnouncerTests
{
    private const string Iban = "CH9300762011623852957";

    /// <summary>Every account that is not suspended and the address of the supplier are warned once, with a hidden IBAN.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Announce_WarnsAccountsAndSupplierAddressOnce()
    {
        var contact = new Contact(ContactTypes.Supplier, "CH");
        contact.SetChannels("office@supplier.test", phone: null);
        var supplier = new Supplier(contact.Id, "SUP-1", "Supplier SA");
        var company = new Tenant("Buyer", "Buyer SA");
        supplier.AssignTenant(company.Id);
        var notices = new List<SupplierBankChangeNotice>();
        var notifier = new Mock<ISupplierBankChangeNotifier>();
        _ = notifier
            .Setup(n => n.NotifyAsync(It.IsAny<SupplierBankChangeNotice>(), It.IsAny<CancellationToken>()))
            .Callback<SupplierBankChangeNotice, CancellationToken>((notice, _) => notices.Add(notice))
            .Returns(Task.CompletedTask);
        var announcer = Announcer(
            notifier.Object,
            contact,
            company,
            Account(supplier, "anna@supplier.test", SupplierPortalVocabulary.UserActive),
            Account(supplier, "OFFICE@supplier.test", SupplierPortalVocabulary.UserInvited),
            Account(supplier, "gone@supplier.test", SupplierPortalVocabulary.UserSuspended));

        await announcer.AnnounceAsync(supplier, new SupplierBankChange { Iban = Iban }, SupplierBankChangeNoticeKind.Requested, CancellationToken.None);

        Assert.Equal(["OFFICE@supplier.test", "anna@supplier.test"], notices.Select(n => n.Email));
        Assert.All(notices, n => Assert.Equal("CH93*************2957", n.MaskedIban));
        Assert.All(notices, n => Assert.Equal("Buyer", n.BuyerCompany));
    }

    /// <summary>A transport that fails does not fail the stored change, and the other addresses are still tried.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Announce_SwallowsTransportFailures()
    {
        var contact = new Contact(ContactTypes.Supplier, "CH");
        contact.SetChannels("office@supplier.test", phone: null);
        var supplier = new Supplier(contact.Id, "SUP-1", "Supplier SA");
        var notifier = new Mock<ISupplierBankChangeNotifier>();
        _ = notifier
            .Setup(n => n.NotifyAsync(It.IsAny<SupplierBankChangeNotice>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("down"));
        var announcer = Announcer(notifier.Object, contact, new Tenant("Buyer", "Buyer SA"), Account(supplier, "anna@supplier.test", SupplierPortalVocabulary.UserActive));

        await announcer.AnnounceAsync(supplier, new SupplierBankChange { Iban = Iban }, SupplierBankChangeNoticeKind.Approved, CancellationToken.None);

        notifier.Verify(n => n.NotifyAsync(It.IsAny<SupplierBankChangeNotice>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    private static SupplierBankChangeAnnouncer Announcer(ISupplierBankChangeNotifier notifier, Contact contact, Tenant company, params SupplierPortalUser[] accounts) =>
        new(
            new InMemoryRepository<SupplierPortalUser>(accounts),
            new InMemoryRepository<Contact>(contact),
            new InMemoryRepository<Tenant>(company),
            notifier,
            NullLogger<SupplierBankChangeAnnouncer>.Instance);

    private static SupplierPortalUser Account(Supplier supplier, string email, string status) =>
        new() { SupplierId = supplier.Id, Email = email, Name = email, Status = status };
}
