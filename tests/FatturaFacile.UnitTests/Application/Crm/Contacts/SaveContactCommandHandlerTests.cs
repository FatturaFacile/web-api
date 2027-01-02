// <copyright file="SaveContactCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Contacts;

public sealed class SaveContactCommandHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly InMemoryRepository<ContactAddress> _addresses = new();
    private readonly InMemoryRepository<ContactPerson> _persons = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public SaveContactCommandHandlerTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheContactWithEveryFieldAndTheBillingAddress()
    {
        var list = Guid.NewGuid();
        var term = Guid.NewGuid();
        var parent = Guid.NewGuid();
        var at = new DateTime(2026, 2, 3, 0, 0, 0, DateTimeKind.Utc);
        var command = new SaveContactCommand
        {
            Type = Set<string?>(ContactTypes.Both),
            Country = Set<string?>(" it "),
            LegalType = Set<string?>(LegalTypes.Company),
            CompanyName = Set<string?>("Acme"),
            FirstName = Set<string?>("Ann"),
            LastName = Set<string?>("Doe"),
            Email = Set<string?>("a@b.ch"),
            Phone = Set<string?>("123"),
            VatNumber = Set<string?>("it 007.431.10157"),
            FiscalCode = Set<string?>("fc"),
            UidNumber = Set<string?>("che1"),
            EoriNumber = Set<string?>("eori"),
            SdiCode = Set<string?>("ABC1234"),
            Pec = Set<string?>("pec@x.it"),
            DefaultIncoterm = Set<string?>("EXW"),
            IsPublicAdministration = Set<bool?>(true),
            IsHealthcareEntity = Set<bool?>(true),
            EbillOptInPreferred = Set<bool?>(false),
            DocumentLanguage = Set<string?>("de"),
            Iban = Set<string?>("CH93"),
            QrIban = Set<string?>("CH94"),
            RegistrySource = Set<string?>("EuViesVat"),
            ReaNumberProvince = Set<string?>("REA"),
            ShareCapital = Set<decimal?>(1000m),
            LegalForm = Set<string?>("SRL"),
            VatActiveStatus = Set<string?>("Active"),
            RegistryLastVerifiedAt = Set<DateTime?>(at),
            PaymentTermsDays = Set<int?>(45),
            PriceListId = Set<Guid?>(list),
            PaymentTermId = Set<Guid?>(term),
            ParentId = Set<Guid?>(parent),
            HierarchyType = Set<string?>("group"),
            Address = Set<ContactAddressInput?>(new ContactAddressInput("Main St", "5", "8000", "Zurich", "ZH", "ch")),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_contacts.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal(ContactTypes.Both, dto.Type);
        Assert.Equal("IT", dto.Country);
        Assert.Equal("Acme", dto.CompanyName);
        Assert.Equal("IT00743110157", dto.VatNumber);
        Assert.Equal("FC", dto.FiscalCode);
        Assert.Equal("CHE1", dto.UidNumber);
        Assert.Equal("EORI", dto.EoriNumber);
        Assert.True(dto.IsPublicAdministration);
        Assert.True(dto.IsHealthcareEntity);
        Assert.False(dto.EbillOptInPreferred);
        Assert.Equal("de", dto.DocumentLanguage);
        Assert.Equal(1000m, dto.ShareCapital);
        Assert.Equal(at, dto.RegistryLastVerifiedAt);
        Assert.Equal(45, dto.PaymentTermsDays);
        Assert.Equal(list, dto.PriceListId);
        Assert.Equal(term, dto.PaymentTermId);
        Assert.Equal(parent, dto.ParentId);
        Assert.Equal("group", dto.HierarchyType);
        var address = Assert.Single(dto.Addresses!);
        Assert.True(address.IsDefault);
        Assert.Equal("CH", address.Country);
        Assert.Equal("5", address.HouseNumber);
        Assert.Equal(Tenant, Assert.Single(_addresses.Added).TenantId);
        Assert.Empty(dto.Persons!);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyAddress_DoesNotCreateOne()
    {
        var command = new SaveContactCommand
        {
            Type = Set<string?>(ContactTypes.Lead),
            Country = Set<string?>("CH"),
            Address = Set<ContactAddressInput?>(new ContactAddressInput(null, null, null, null, null, null)),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Empty(_addresses.Added);
        Assert.Empty(dto.Addresses!);
        Assert.Equal(FatturaFacile.Domain.Crm.Contact.DefaultPaymentTermsDays, dto.PaymentTermsDays);
    }

    [Fact]
    public Task Handle_UnknownContact_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveContactCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_UpdateWithNoFields_ChangesNothing()
    {
        var contact = Contact("Acme");
        contact.SetChannels("a@b.ch", "1");
        contact.SetPublicSector(isPublicAdministration: true, isHealthcareEntity: true);
        _contacts.Items.Add(contact);

        var dto = await CreateHandler().Handle(new SaveContactCommand(contact.Id), CancellationToken.None);

        Assert.Equal("Acme", dto.CompanyName);
        Assert.Equal("a@b.ch", dto.Email);
        Assert.True(dto.IsPublicAdministration);
        Assert.Empty(_contacts.Added);
    }

    [Fact]
    public async Task Handle_UpdateKeepsUnsuppliedFieldsAndClearsPresentNulls()
    {
        var contact = Contact("Acme");
        contact.SetChannels("a@b.ch", "1");
        contact.SetBanking("CH93", "CH94");
        contact.SetInvoicing("ABC1234", "p@x.it", "EXW");
        contact.SetFiscalIdentifiers("IT1", "FC", "CHE1", "EORI");
        contact.SetPublicSector(isPublicAdministration: true, isHealthcareEntity: true);
        contact.SetCommercialTerms(Guid.NewGuid(), Guid.NewGuid());
        contact.SetRegistry("EuViesVat", "REA", 5m, "SRL", "Active", Now);
        contact.SetParent(Guid.NewGuid(), "group");
        _contacts.Items.Add(contact);
        var command = new SaveContactCommand(contact.Id)
        {
            Type = Set<string?>(ContactTypes.Supplier),
            Country = Set<string?>("de"),
            Email = Set<string?>(null),
            Iban = Set<string?>(null),
            Pec = Set<string?>(null),
            VatNumber = Set<string?>(null),
            IsPublicAdministration = Set<bool?>(null),
            PriceListId = Set<Guid?>(null),
            ShareCapital = Set<decimal?>(null),
            PaymentTermsDays = Set<int?>(null),
            EbillOptInPreferred = Set<bool?>(null),
            HierarchyType = Set<string?>(null),
            DocumentLanguage = Set<string?>(null),
            FirstName = Set<string?>("Ann"),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(ContactTypes.Supplier, dto.Type);
        Assert.Equal("DE", dto.Country);
        Assert.Null(dto.Email);
        Assert.Equal("1", dto.Phone);
        Assert.Null(dto.Iban);
        Assert.Equal("CH94", dto.QrIban);
        Assert.Null(dto.Pec);
        Assert.Equal("ABC1234", dto.SdiCode);
        Assert.Null(dto.VatNumber);
        Assert.Equal("FC", dto.FiscalCode);
        Assert.False(dto.IsPublicAdministration);
        Assert.True(dto.IsHealthcareEntity);
        Assert.Null(dto.PriceListId);
        Assert.NotNull(dto.PaymentTermId);
        Assert.Null(dto.ShareCapital);
        Assert.Equal("REA", dto.ReaNumberProvince);
        Assert.Equal(FatturaFacile.Domain.Crm.Contact.DefaultPaymentTermsDays, dto.PaymentTermsDays);
        Assert.True(dto.EbillOptInPreferred);
        Assert.Null(dto.HierarchyType);
        Assert.NotNull(dto.ParentId);
        Assert.Equal("Ann", dto.FirstName);
        Assert.Equal("Acme", dto.CompanyName);
    }

    [Fact]
    public async Task Handle_UpdateWithAddress_UpdatesTheDefaultBillingAddress()
    {
        var contact = Contact("Acme");
        _contacts.Items.Add(contact);
        var other = Address(contact.Id, isDefault: false, ageDays: 5);
        var preferred = Address(contact.Id, isDefault: true, ageDays: 1);
        var shipping = Address(contact.Id, ContactAddressTypes.Shipping, isDefault: true);
        _addresses.Items.Add(other);
        _addresses.Items.Add(preferred);
        _addresses.Items.Add(shipping);

        _ = await CreateHandler().Handle(AddressCommand(contact.Id), CancellationToken.None);

        Assert.Equal("New Rd", preferred.Street);
        Assert.Equal("Main St", other.Street);
        Assert.Equal("Main St", shipping.Street);
        Assert.Empty(_addresses.Added);
    }

    [Fact]
    public async Task Handle_UpdateWithAddress_FallsBackToTheOldestBillingAddress()
    {
        var contact = Contact("Acme");
        _contacts.Items.Add(contact);
        var newer = Address(contact.Id, ageDays: 1);
        var oldest = Address(contact.Id, ageDays: 9);
        _addresses.Items.Add(newer);
        _addresses.Items.Add(oldest);

        _ = await CreateHandler().Handle(AddressCommand(contact.Id), CancellationToken.None);

        Assert.Equal("New Rd", oldest.Street);
        Assert.Equal("Main St", newer.Street);
    }

    [Fact]
    public async Task Handle_UpdateWithAddress_CreatesOneWhenThereIsNoBillingAddress()
    {
        var contact = Contact("Acme");
        _contacts.Items.Add(contact);
        _addresses.Items.Add(Address(contact.Id, ContactAddressTypes.Shipping));

        var dto = await CreateHandler().Handle(AddressCommand(contact.Id), CancellationToken.None);

        var created = Assert.Single(_addresses.Added);
        Assert.True(created.IsDefault);
        Assert.Equal(2, dto.Addresses!.Count);
    }

    private static SaveContactCommand AddressCommand(Guid id) => new(id)
    {
        Address = Set<ContactAddressInput?>(new ContactAddressInput("New Rd", null, "9000", "Bern", null, "CH")),
    };

    private SaveContactCommandHandler CreateHandler() =>
        new(_contacts, _addresses, _persons, _tenants.Object, CreateEnroller(), _unitOfWork.Object, TestMapper.Create());

    /// <summary>No sequence has the trigger, so the enroller stops after reading the sequences.</summary>
    private CrmAutomationEnroller CreateEnroller() => new(
        new InMemoryRepository<CrmAutomationSequence>(),
        new InMemoryRepository<CrmAutomationStep>(),
        new InMemoryRepository<CrmAutomationEnrollment>(),
        new InMemoryRepository<CrmSegment>(),
        null!,
        _contacts,
        new InMemoryRepository<CrmLead>(),
        Mock.Of<IDateTimeProvider>(),
        _unitOfWork.Object);
}
