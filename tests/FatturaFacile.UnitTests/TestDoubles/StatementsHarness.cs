// <copyright file="StatementsHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The commission statements over in-memory stores, on Monday 15 June 2026 at 09:00 UTC, with the statutory fiscal parameters of the
/// seeder (the translator knows no key, so the labels fall back to English).
/// </summary>
public sealed class StatementsHarness
{
    public StatementsHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc));
        CurrentUser.SetupGet(u => u.UserId).Returns(ActorId);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Callback(() => Saves++).ReturnsAsync(1);
        Translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        Resolver = new FiscalParameterResolver(Parameters);
        Engine = new AgentFiscalEngine(Resolver);
        Computer = new StatementComputer(Statements, Entries, Movements, Invoices, Contacts, Engine);
        Reader = new StatementReader(Statements, Lines, Profiles, Representatives);
        Numbering = new StatementNumbering(Statements);
        Lifecycle = new StatementLifecycle(Lines, Entries);
        Renderer = new StatementPdfRenderer(Translator.Object);
    }

    public static DateOnly Today { get; } = new(2026, 6, 15);

    public Guid TenantId { get; } = Guid.CreateVersion7();

    public Guid ActorId { get; } = Guid.CreateVersion7();

    public int Saves { get; private set; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<ITranslator> Translator { get; } = new();

    public RecordingStatementMailer Mailer { get; } = new();

    public InMemoryRepository<Statement> Statements { get; } = new();

    public InMemoryRepository<StatementLine> Lines { get; } = new();

    public InMemoryRepository<CommissionEntry> Entries { get; } = new();

    public InMemoryRepository<EntryMovement> Movements { get; } = new();

    public InMemoryRepository<AgentYearBalance> Balances { get; } = new();

    public InMemoryRepository<FiscalParameter> Parameters { get; } = new();

    public InMemoryRepository<AgentProfile> Profiles { get; } = new();

    public InMemoryRepository<SalesRepresentative> Representatives { get; } = new();

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public FiscalParameterResolver Resolver { get; }

    public AgentFiscalEngine Engine { get; }

    public StatementComputer Computer { get; }

    public StatementReader Reader { get; }

    public StatementNumbering Numbering { get; }

    public StatementLifecycle Lifecycle { get; }

    public StatementPdfRenderer Renderer { get; }

    public GenerateStatementCommandHandler Generator => new(Reader, Computer, Numbering, Statements, Lines, Entries, Balances, CurrentUser.Object, UnitOfWork.Object);

    public ApproveStatementCommandHandler Approver => new(Reader, Lifecycle, Statements, CurrentUser.Object, Clock.Object, UnitOfWork.Object);

    public VoidStatementCommandHandler Voider => new(Reader, Statements, Entries, Balances, UnitOfWork.Object);

    public PrepareSelfBillingCommandHandler SelfBiller => new(Reader, Numbering, Statements, Clock.Object, UnitOfWork.Object);

    public PayStatementCommandHandler Payer => new(Reader, Lifecycle, Statements, Clock.Object, UnitOfWork.Object);

    public SendStatementCommandHandler Sender => new(Reader, Renderer, Mailer, Statements, Clock.Object, UnitOfWork.Object);

    public SalesRepresentative AddRepresentative(string name, string? email = null)
    {
        var representative = new SalesRepresentative("R-" + name, name, 7.5m);
        representative.AssignTenant(TenantId);
        representative.EnsureIdentity();
        representative.SetContact(email ?? (name.ToLowerInvariant() + "@agents.test"), null, null);
        Representatives.Items.Add(representative);
        return representative;
    }

    public AgentProfile AddAgent(string name, Action<AgentProfile>? configure = null, string? email = null)
    {
        var representative = AddRepresentative(name, email);
        var profile = new AgentProfile(representative.Id, AgentTypes.MultiMandate, FiscalRegimes.Enasarco);
        profile.AssignTenant(TenantId);
        profile.EnsureIdentity();
        configure?.Invoke(profile);
        Profiles.Items.Add(profile);
        return profile;
    }

    public void AddStatutoryParameters()
    {
        AddParameter(FiscalParameterCodes.EnasarcoAgentRate, 8.5m);
        AddParameter(FiscalParameterCodes.EnasarcoCompanyRate, 8.5m);
        AddParameter(FiscalParameterCodes.EnasarcoMassimale, 40000m);
        AddParameter(FiscalParameterCodes.EnasarcoMinimale, 500m);
        AddParameter(FiscalParameterCodes.WithholdingRate, 23m);
        AddParameter(FiscalParameterCodes.WithholdingBaseWithOrganization, 50m);
        AddParameter(FiscalParameterCodes.WithholdingBaseWithoutOrganization, 20m);
        AddParameter(FiscalParameterCodes.VatRate, 22m);
        var firr = new FiscalParameter(FiscalParameterCodes.FirrBrackets, null, null);
        firr.SetValues(null, JsonSerializer.SerializeToElement(new object[]
        {
            new { up_to = "12500", rate = "4" },
            new { up_to = 20000, rate = 2 },
            new { up_to = (string?)null, rate = "1" },
        }));
        Parameters.Items.Add(firr);
    }

    public FiscalParameter AddParameter(string code, decimal value, string? mandate = null, int? year = null)
    {
        var parameter = new FiscalParameter(code, mandate, year);
        parameter.SetValues(value, null);
        Parameters.Items.Add(parameter);
        return parameter;
    }

    public CommissionEntry AddEntry(
        AgentProfile agent,
        string invoiceNumber,
        decimal baseAmount,
        decimal commission,
        DateOnly day,
        string role = EntryRoles.Primary,
        string basis = AccrualBases.Invoiced)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(null, "Cantina Rossi", null, null);
        contact.AssignTenant(TenantId);
        contact.EnsureIdentity();
        Contacts.Items.Add(contact);
        var invoice = new Invoice(contact.Id, invoiceNumber, InvoiceTypes.Standard, day, "CHF");
        invoice.AssignTenant(TenantId);
        invoice.EnsureIdentity();
        Invoices.Items.Add(invoice);
        var entry = new CommissionEntry(agent.Id, role, invoice.Id, Guid.CreateVersion7(), basis, "CHF", day) { Rate = 10m };
        entry.AssignTenant(TenantId);
        entry.EnsureIdentity();
        entry.SetAmounts(baseAmount, commission);
        entry.ApplyEligibility(0m, commission, 1m, 1m, EntryStatuses.Eligible);
        Entries.Items.Add(entry);
        var movement = new EntryMovement(entry.Id, MovementKinds.Accrual, commission, day, note: null);
        movement.AssignTenant(TenantId);
        Movements.Items.Add(movement);
        return entry;
    }

    public async Task<Statement> GenerateAsync(AgentProfile agent, DateOnly start, DateOnly end)
    {
        _ = await Generator.Handle(
            new GenerateStatementCommand
            {
                AgentProfileId = new(agent.Id),
                PeriodStart = new(start),
                PeriodEnd = new(end),
            },
            CancellationToken.None);
        return Statements.Items[^1];
    }
}
