// <copyright file="ItalianVatHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ItalianVat.Deduction;
using FatturaFacile.Application.ItalianVat.Prints;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The in-memory world of the Italian VAT handlers; today is 2026-04-10.
/// </summary>
public sealed class ItalianVatHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatHarness"/> class.
    /// </summary>
    public ItalianVatHarness()
    {
        Store = new FakeItalianVatStore(Sections, Entries, Goods);
        Tenant = new Tenant("Rossi", "Rossi Srl", "IT", "EUR");
        Tenants = new InMemoryRepository<Tenant>(Tenant);
        TenantProvider.SetupGet(p => p.TenantId).Returns(Tenant.Id);
        Clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 4, 10, 8, 0, 0, DateTimeKind.Utc));
        User.SetupGet(u => u.UserId).Returns(UserId);
        UnitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Transaction.Object);
    }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; } = Guid.CreateVersion7();

    /// <summary>Gets the tenant.</summary>
    public Tenant Tenant { get; }

    /// <summary>Gets the tenants.</summary>
    public InMemoryRepository<Tenant> Tenants { get; }

    /// <summary>Gets the sectionals.</summary>
    public InMemoryRepository<ItalianVatSection> Sections { get; } = new();

    /// <summary>Gets the register lines.</summary>
    public InMemoryRepository<ItalianVatRegisterEntry> Entries { get; } = new();

    /// <summary>Gets the prints.</summary>
    public InMemoryRepository<ItalianVatRegisterPrint> Prints { get; } = new();

    /// <summary>Gets the goods movements.</summary>
    public InMemoryRepository<ItalianVatGoodsMovement> Goods { get; } = new();

    /// <summary>Gets the pro-rata rates.</summary>
    public InMemoryRepository<ItalianVatProRataRate> Rates { get; } = new();

    /// <summary>Gets the contacts.</summary>
    public InMemoryRepository<Contact> Contacts { get; } = new();

    /// <summary>Gets the corrispettivi.</summary>
    public InMemoryRepository<DailyCorrispettivo> Days { get; } = new();

    /// <summary>Gets the store.</summary>
    public FakeItalianVatStore Store { get; }

    /// <summary>Gets the unit of work.</summary>
    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>Gets the transaction.</summary>
    public Mock<IUnitOfWorkTransaction> Transaction { get; } = new();

    /// <summary>Gets the clock.</summary>
    public Mock<IDateTimeProvider> Clock { get; } = new();

    /// <summary>Gets the current user.</summary>
    public Mock<ICurrentUserService> User { get; } = new();

    /// <summary>Gets the tenant provider.</summary>
    public Mock<ITenantProvider> TenantProvider { get; } = new();

    /// <summary>Gets the mapper.</summary>
    public IMapper Mapper { get; } = TestMapper.Create();

    /// <summary>Gets the sectional provider.</summary>
    public ItalianVatSectionProvider Provider => new(Sections, Store, UnitOfWork.Object);

    /// <summary>Gets the numbering.</summary>
    public ItalianVatNumbering Numbering => new(Prints, Store);

    /// <summary>Gets the pro-rata provider.</summary>
    public ItalianVatProRataProvider ProRata => new(Rates);

    /// <summary>Gets the recorder.</summary>
    public ItalianVatRegisterRecorder Recorder => new(Entries, Numbering, ProRata, UnitOfWork.Object);

    /// <summary>Gets the print reader.</summary>
    public ItalianVatPrintReader Reader => new(Prints, Store);

    /// <summary>Adds a sectional.</summary>
    /// <param name="type">The register.</param>
    /// <param name="code">The code.</param>
    /// <param name="kind">The document kind.</param>
    /// <param name="active">Whether it is active.</param>
    /// <returns>The sectional.</returns>
    public ItalianVatSection AddSection(string type = ItalianVatVocabulary.Sales, string code = "VEN", string? kind = "ordinary", bool active = true)
    {
        var section = new ItalianVatSection(type, code, kind);
        section.Revise("Section " + code, active);
        Sections.Items.Add(section);
        return section;
    }

    /// <summary>Adds a register line of 100 at 22%.</summary>
    /// <param name="section">The sectional.</param>
    /// <param name="protocol">The protocol.</param>
    /// <param name="date">The date; 2026-02-10 when not given.</param>
    /// <returns>The line.</returns>
    public ItalianVatRegisterEntry AddEntry(ItalianVatSection section, int protocol, DateOnly? date = null)
    {
        var entry = new ItalianVatRegisterEntry(
            section,
            new ItalianVatProtocol(section.Id, protocol, date ?? new DateOnly(2026, 2, 10)),
            new ItalianVatDocumentDetails("ordinary", DocumentNumber: string.Create(System.Globalization.CultureInfo.InvariantCulture, $"INV-{protocol}"), CounterpartyName: "Cliente"),
            new ItalianVatAmounts(100m, 22m, 22m, null, 122m, 100m, 0m, 0m, null));
        Entries.Items.Add(entry);
        return entry;
    }

    /// <summary>Adds a goods movement.</summary>
    /// <param name="section">The sectional.</param>
    /// <param name="protocol">The protocol.</param>
    /// <returns>The movement.</returns>
    public ItalianVatGoodsMovement AddMovement(ItalianVatSection section, int protocol)
    {
        var movement = new ItalianVatGoodsMovement(
            new ItalianVatProtocol(section.Id, protocol, new DateOnly(2026, 2, 11)),
            new ItalianVatGoodsDetails("received", Guid.CreateVersion7(), "Bolts", 2.5m, 10m));
        Goods.Items.Add(movement);
        return movement;
    }
}
