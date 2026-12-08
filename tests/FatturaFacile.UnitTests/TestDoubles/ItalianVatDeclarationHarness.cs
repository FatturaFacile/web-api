// <copyright file="ItalianVatDeclarationHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Annual;
using FatturaFacile.Application.ItalianVat.Deduction;
using FatturaFacile.Application.ItalianVat.Lipe;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The collaborators of the LIPE, annual VAT and pro-rata handlers, in memory.
/// </summary>
public sealed class ItalianVatDeclarationHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatDeclarationHarness"/> class.
    /// </summary>
    public ItalianVatDeclarationHarness()
    {
        Tenant = new Tenant("Rossi", "Rossi Srl", "IT", "EUR");
        Tenant.SetFiscalIdentifiers(null, "IT12345678903", null);
        Tenants = new InMemoryRepository<Tenant>(Tenant);
        TenantProvider.SetupGet(p => p.TenantId).Returns(Tenant.Id);
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        User.SetupGet(u => u.UserId).Returns(UserId);
        Erario = new LedgerAccount("2210", "Erario c/IVA", "liability", "credit");
        Accounts.Items.Add(Erario);
    }

    /// <summary>Gets the instant of the clock.</summary>
    public static DateTime Now { get; } = new(2026, 4, 10, 8, 0, 0, DateTimeKind.Utc);

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; } = Guid.CreateVersion7();

    /// <summary>Gets the company.</summary>
    public Tenant Tenant { get; }

    /// <summary>Gets the Erario c/IVA account.</summary>
    public LedgerAccount Erario { get; }

    /// <summary>Gets the companies.</summary>
    public InMemoryRepository<Tenant> Tenants { get; }

    /// <summary>Gets the settlements.</summary>
    public InMemoryRepository<VatSettlement> Settlements { get; } = new();

    /// <summary>Gets the VAT settings.</summary>
    public InMemoryRepository<VatTaxSetting> Settings { get; } = new();

    /// <summary>Gets the accounts.</summary>
    public InMemoryRepository<LedgerAccount> Accounts { get; } = new();

    /// <summary>Gets the journal lines.</summary>
    public InMemoryRepository<JournalLine> Lines { get; } = new();

    /// <summary>Gets the journals.</summary>
    public InMemoryRepository<JournalEntry> Journals { get; } = new();

    /// <summary>Gets the communications.</summary>
    public InMemoryRepository<ItalianVatLipeCommunication> Communications { get; } = new();

    /// <summary>Gets the annual reconciliations.</summary>
    public InMemoryRepository<ItalianVatAnnualReconciliation> Reconciliations { get; } = new();

    /// <summary>Gets the pro-rata rates.</summary>
    public InMemoryRepository<ItalianVatProRataRate> Rates { get; } = new();

    /// <summary>Gets the register lines.</summary>
    public InMemoryRepository<ItalianVatRegisterEntry> Entries { get; } = new();

    /// <summary>Gets the unit of work.</summary>
    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>Gets the clock.</summary>
    public Mock<IDateTimeProvider> Clock { get; } = new();

    /// <summary>Gets the current user.</summary>
    public Mock<ICurrentUserService> User { get; } = new();

    /// <summary>Gets the tenant provider.</summary>
    public Mock<ITenantProvider> TenantProvider { get; } = new();

    /// <summary>Gets the signature verifier.</summary>
    public FakeItalianVatSignatureVerifier Verifier { get; } = new();

    /// <summary>Gets the Erario account service.</summary>
    public ItalianVatErarioAccount ErarioAccount => new(Settings, Accounts, Lines, Journals, new FakeQueryExecutor());

    /// <summary>Gets the reconciler.</summary>
    public ItalianVatLipeReconciler Reconciler => new(ErarioAccount, Lines);

    /// <summary>Gets the LIPE store.</summary>
    public ItalianVatLipeStore Store => new(Communications, Settlements, Reconciler, UnitOfWork.Object);

    /// <summary>Gets the annual service.</summary>
    public ItalianVatAnnualService Annual => new(Reconciliations, Settlements, Rates, Entries, ErarioAccount, UnitOfWork.Object);

    /// <summary>Gets the summary builder.</summary>
    public ItalianVatAnnualSummaryBuilder SummaryBuilder => new(Annual, Entries, Tenants, TenantProvider.Object);

    /// <summary>Gets the pro-rata provider.</summary>
    public ItalianVatProRataProvider ProRata => new(Rates);

    /// <summary>Gets the generation handler.</summary>
    public GenerateItalianVatLipeCommandHandler Generate => new(Communications, Settlements, Settings, Tenants, TenantProvider.Object, Reconciler, UnitOfWork.Object);

    /// <summary>Creates a settlement outside the repositories.</summary>
    /// <param name="period">The month, or the quarter.</param>
    /// <param name="figures">The figures.</param>
    /// <param name="periodType">monthly or quarterly.</param>
    /// <param name="year">The year.</param>
    /// <returns>The calculated settlement.</returns>
    public static VatSettlement Calculated(int period, VatSettlementFigures? figures = null, string periodType = "monthly", int year = 2025)
    {
        var quarterly = string.Equals(periodType, "quarterly", StringComparison.Ordinal);
        var from = new DateOnly(year, quarterly ? ((period - 1) * 3) + 1 : period, 1);
        var settlement = new VatSettlement(periodType, year, period, from, from.AddMonths(quarterly ? 3 : 1).AddDays(-1), "IT", "EUR", null);
        settlement.ApplyCalculation(figures ?? Figures(), null);
        return settlement;
    }

    /// <summary>The standard figures: 220 of VAT due, 110 deducted, 110 to pay.</summary>
    /// <returns>The figures.</returns>
    public static VatSettlementFigures Figures() => new()
    {
        OutputVat = 220m,
        InputVat = 110m,
        PayableAmount = 110m,
        TaxableTurnover = 1000m,
        PassiveOperations = 500m,
    };

    /// <summary>Adds a posted settlement whose journal credits the Erario account.</summary>
    /// <param name="period">The month, or the quarter.</param>
    /// <param name="figures">The figures.</param>
    /// <param name="booked">The amount credited; the amount to pay when missing.</param>
    /// <param name="periodType">monthly or quarterly.</param>
    /// <returns>The settlement.</returns>
    public VatSettlement AddPosted(int period, VatSettlementFigures? figures = null, decimal? booked = null, string periodType = "monthly")
    {
        var settlement = Calculated(period, figures, periodType);
        settlement.MarkPosted(AddJournal(settlement.PeriodTo, credit: booked ?? settlement.PayableAmount), Now, null);
        Settlements.Items.Add(settlement);
        return settlement;
    }

    /// <summary>Adds the three monthly settlements of the first quarter.</summary>
    public void AddFirstQuarter()
    {
        for (var month = 1; month <= 3; month++)
        {
            _ = AddPosted(month);
        }
    }

    /// <summary>Adds a posted journal on the Erario account.</summary>
    /// <param name="date">The posting date.</param>
    /// <param name="credit">The credit.</param>
    /// <param name="debit">The debit.</param>
    /// <param name="posted">Whether the journal is posted.</param>
    /// <returns>The journal identifier.</returns>
    public Guid AddJournal(DateOnly date, decimal credit = 0m, decimal debit = 0m, bool posted = true)
    {
        var journal = new JournalEntry(Guid.CreateVersion7(), Guid.CreateVersion7().ToString("N")[..8], date, date, "VAT", "statutory", "general");
        if (posted)
        {
            journal.Post(Now, null);
        }

        Journals.Items.Add(journal);
        Lines.Items.Add(new JournalLine(journal.Id, date, 1, Erario.Id, "VAT", debit, credit, "EUR", 1m, null, null));
        return journal.Id;
    }

    /// <summary>Adds a purchase line registered with pro-rata.</summary>
    /// <param name="vat">The VAT.</param>
    /// <param name="deductible">The deducted VAT.</param>
    /// <param name="type">The register type.</param>
    /// <param name="reason">The reason of the non-deductible part.</param>
    /// <param name="rate">The VAT rate.</param>
    /// <param name="nature">The nature.</param>
    public void AddEntry(decimal vat, decimal deductible, string type = "purchases", string? reason = "pro_rata", decimal rate = 22m, string? nature = null)
    {
        var section = new ItalianVatSection(type, Guid.CreateVersion7().ToString("N")[^8..], "ordinary");
        Entries.Items.Add(new ItalianVatRegisterEntry(
            section,
            new ItalianVatProtocol(section.Id, 1, new DateOnly(2025, 2, 10)),
            new ItalianVatDocumentDetails("ordinary"),
            new ItalianVatAmounts(vat * 4m, rate, vat, nature, vat * 5m, 50m, deductible, vat - deductible, reason)));
    }
}
