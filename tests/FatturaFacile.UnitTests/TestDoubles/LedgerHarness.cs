// <copyright file="LedgerHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services every general ledger test needs: in-memory repositories, a posting checker and a reference
/// lookup that report nothing by default, and the presenter, the UI copy and the default mapping writer built on them.
/// </summary>
public sealed class LedgerHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LedgerHarness"/> class.
    /// </summary>
    public LedgerHarness()
    {
        References
            .Setup(r => r.CodesAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(LedgerReferenceCodes.Empty);
        Companies.SetupGet(c => c.ActiveCompanyId).Returns(CompanyId);
        Translator
            .Setup(t => t.GetBundleAsync(It.IsAny<LocaleCode>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["general_ledger_ui.title"] = "Chart of accounts",
                ["general_ledger.messages.other"] = "ignored",
            });
        Postings
            .Setup(p => p.AccountsWithPostingsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HashSet<Guid>());
        Presenter = new LedgerAccountPresenter(References.Object);
        UiCopy = new LedgerUiCopy(Translator.Object);
        MappingWriter = new DefaultMappingWriter(Mappings, Companies.Object);
        Tenants.Items.Add(Tenant);
        TenantProvider.SetupGet(t => t.TenantId).Returns(Tenant.Id);
        CurrentUser.SetupGet(u => u.UserId).Returns(UserId);
        References
            .Setup(r => r.CostCenterExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        References
            .Setup(r => r.FiscalPeriodExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        Engine = new AccountingTemplateEngine(Accounts);
        Resolver = new PostingAccountResolver(DefaultPostings, Accounts, LedgerSettings);
        Composer = new LedgerSettingsComposer(LedgerSettings, Tenants, TenantProvider.Object, Resolver);
        Access = new LedgerAccountingAccess(Memberships, CurrentUser.Object, TenantProvider.Object);
        Clock.SetupGet(c => c.UtcNow).Returns(() => Now);
        PeriodReader
            .Setup(r => r.ReadAsync(It.IsAny<FiscalPeriod>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(PeriodCloseFindings.None);
        YearEnd
            .Setup(g => g.CloseAsync(It.IsAny<YearEndClosingRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new YearEndClosingResult(Journal: null, NetIncome: 0m));
        ActorService = new ClosingActor(CurrentUser.Object, Clock.Object);
        CalendarRepositories = new FiscalCalendarRepositories(FiscalYears, FiscalPeriods, PeriodLocks, ClosingRuns, YearStages);
        Opener = new FiscalYearOpener(FiscalYears, FiscalPeriods, FiscalCalendars, UnitOfWork.Object);
        Checklist = new PeriodCloseChecklistService(PeriodReader.Object, CloseTasks);
        YearEndPreconditions
            .Setup(p => p.OpenSubledgersAsync(It.IsAny<IReadOnlyList<FiscalPeriod>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        Guard = new PostingDateGuard(FiscalPeriods, new PeriodLockChecker(PeriodLocks), Permissions);
        NextYearActivity = new NextYearActivityReader(FiscalYears, FiscalPeriods, JournalEntries);
        Closing = new PeriodClosingService(CalendarRepositories, Checklist, YearEnd.Object, Opener, ActorService, UnitOfWork.Object, Permissions, new PeriodAuditTrail(AuditLedger.Object), YearEndPreconditions.Object, NextYearActivity);
        Workflow = new YearEndClosingWorkflow(CalendarRepositories, Closing, YearEnd.Object, Opener, ActorService, UnitOfWork.Object);
    }

    /// <summary>
    /// Gets the period permissions; all granted until a test revokes one.
    /// </summary>
    public FakePeriodPermissions Permissions { get; } = new();

    /// <summary>
    /// Gets the audit ledger.
    /// </summary>
    public Mock<IAuditLedger> AuditLedger { get; } = new();

    /// <summary>
    /// Gets the year-end preconditions; nothing is open until a test says so.
    /// </summary>
    public Mock<IYearEndPreconditions> YearEndPreconditions { get; } = new();

    /// <summary>
    /// Gets the fiscal calendar repository.
    /// </summary>
    public InMemoryRepository<FiscalCalendar> FiscalCalendars { get; } = new();

    /// <summary>
    /// Gets the journals the next-year check reads.
    /// </summary>
    public InMemoryRepository<JournalEntry> JournalEntries { get; } = new();

    /// <summary>
    /// Gets the posting date guard.
    /// </summary>
    public PostingDateGuard Guard { get; }

    /// <summary>
    /// Gets the reader of the postings of a following year.
    /// </summary>
    public NextYearActivityReader NextYearActivity { get; }

    /// <summary>
    /// Gets the company the harness is scoped to.
    /// </summary>
    public Guid CompanyId { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the account repository.
    /// </summary>
    public InMemoryRepository<LedgerAccount> Accounts { get; } = new();

    /// <summary>
    /// Gets the mapping repository.
    /// </summary>
    public InMemoryRepository<LedgerAccountMapping> Mappings { get; } = new();

    /// <summary>
    /// Gets the template repository.
    /// </summary>
    public InMemoryRepository<ChartAccountTemplate> Templates { get; } = new();

    /// <summary>
    /// Gets the accounting template repository.
    /// </summary>
    public InMemoryRepository<AccountingTemplate> AccountingTemplates { get; } = new();

    /// <summary>
    /// Gets the default posting account repository.
    /// </summary>
    public InMemoryRepository<DefaultPostingAccount> DefaultPostings { get; } = new();

    /// <summary>
    /// Gets the ledger settings repository.
    /// </summary>
    public InMemoryRepository<LedgerSetting> LedgerSettings { get; } = new();

    /// <summary>
    /// Gets the VAT settings repository.
    /// </summary>
    public InMemoryRepository<VatTaxSetting> VatSettings { get; } = new();

    /// <summary>
    /// Gets the tenant repository; it holds <see cref="Tenant"/>.
    /// </summary>
    public InMemoryRepository<Tenant> Tenants { get; } = new();

    /// <summary>
    /// Gets the membership repository.
    /// </summary>
    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    /// <summary>
    /// Gets the customer subledger repository.
    /// </summary>
    public InMemoryRepository<CustomerSubledgerItem> CustomerItems { get; } = new();

    /// <summary>
    /// Gets the supplier subledger repository.
    /// </summary>
    public InMemoryRepository<SupplierSubledgerItem> SupplierItems { get; } = new();

    /// <summary>
    /// Gets the cost center repository.
    /// </summary>
    public InMemoryRepository<CostCenter> CostCenters { get; } = new();

    /// <summary>
    /// Gets the profit center repository.
    /// </summary>
    public InMemoryRepository<ProfitCenter> ProfitCenters { get; } = new();

    /// <summary>
    /// Gets the statement scheme repository.
    /// </summary>
    public InMemoryRepository<StatementScheme> StatementSchemes { get; } = new();

    /// <summary>
    /// Gets the statement scheme row repository.
    /// </summary>
    public InMemoryRepository<StatementSchemeRow> StatementRows { get; } = new();

    /// <summary>
    /// Gets the payroll settings repository.
    /// </summary>
    public InMemoryRepository<PayrollLedgerSetting> PayrollSettings { get; } = new();

    /// <summary>
    /// Gets the fiscal year repository.
    /// </summary>
    public InMemoryRepository<FiscalYear> FiscalYears { get; } = new();

    /// <summary>
    /// Gets the fiscal period repository.
    /// </summary>
    public InMemoryRepository<FiscalPeriod> FiscalPeriods { get; } = new();

    /// <summary>
    /// Gets the period lock repository.
    /// </summary>
    public InMemoryRepository<PeriodLock> PeriodLocks { get; } = new();

    /// <summary>
    /// Gets the closing run repository.
    /// </summary>
    public InMemoryRepository<FinancialClosingRun> ClosingRuns { get; } = new();

    /// <summary>
    /// Gets the recorded year-end stage repository.
    /// </summary>
    public InMemoryRepository<YearEndClosingStage> YearStages { get; } = new();

    /// <summary>
    /// Gets the close task repository.
    /// </summary>
    public InMemoryRepository<PeriodCloseTask> CloseTasks { get; } = new();

    /// <summary>
    /// Gets the journal reader double of the close checklist; it finds nothing until set up.
    /// </summary>
    public Mock<IPeriodCloseLedgerReader> PeriodReader { get; } = new();

    /// <summary>
    /// Gets the year-end journal gateway double; it finds, posts and reverses nothing until set up.
    /// </summary>
    public Mock<IYearEndJournalGateway> YearEnd { get; } = new();

    /// <summary>
    /// Gets the clock double; it returns <see cref="Now"/>.
    /// </summary>
    public Mock<IDateTimeProvider> Clock { get; } = new();

    /// <summary>
    /// Gets or sets the current instant the clock returns.
    /// </summary>
    public DateTime Now { get; set; } = new(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Gets the closing actor (the signed-in user and the clock).
    /// </summary>
    public ClosingActor ActorService { get; }

    /// <summary>
    /// Gets the fiscal calendar repositories.
    /// </summary>
    public FiscalCalendarRepositories CalendarRepositories { get; }

    /// <summary>
    /// Gets the fiscal year opener.
    /// </summary>
    public FiscalYearOpener Opener { get; }

    /// <summary>
    /// Gets the close checklist service.
    /// </summary>
    public PeriodCloseChecklistService Checklist { get; }

    /// <summary>
    /// Gets the period closing service.
    /// </summary>
    public PeriodClosingService Closing { get; }

    /// <summary>
    /// Gets the year-end closing workflow.
    /// </summary>
    public YearEndClosingWorkflow Workflow { get; }

    /// <summary>
    /// Gets the tenant the harness is scoped to (an Italian tenant).
    /// </summary>
    public Tenant Tenant { get; } = new("Acme", "Acme S.r.l.");

    /// <summary>
    /// Gets the signed-in user.
    /// </summary>
    public Guid UserId { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the tenant provider double.
    /// </summary>
    public Mock<ITenantProvider> TenantProvider { get; } = new();

    /// <summary>
    /// Gets the current user double.
    /// </summary>
    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    /// <summary>
    /// Gets the journal poster double.
    /// </summary>
    public Mock<IAccountingTemplateJournalPoster> Poster { get; } = new();

    /// <summary>
    /// Gets the accounting template engine.
    /// </summary>
    public AccountingTemplateEngine Engine { get; }

    /// <summary>
    /// Gets the posting account resolver.
    /// </summary>
    public PostingAccountResolver Resolver { get; }

    /// <summary>
    /// Gets the ledger settings composer.
    /// </summary>
    public LedgerSettingsComposer Composer { get; }

    /// <summary>
    /// Gets the accounting access check.
    /// </summary>
    public LedgerAccountingAccess Access { get; }

    /// <summary>
    /// Gets the unit of work double.
    /// </summary>
    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>
    /// Gets the posting checker double; it reports no postings and no default posting accounts until set up.
    /// </summary>
    public Mock<IAccountPostingChecker> Postings { get; } = new();

    /// <summary>
    /// Gets the reference lookup double.
    /// </summary>
    public Mock<ILedgerReferenceLookup> References { get; } = new();

    /// <summary>
    /// Gets the company provider double.
    /// </summary>
    public Mock<ICompanyBranchProvider> Companies { get; } = new();

    /// <summary>
    /// Gets the translator double.
    /// </summary>
    public Mock<ITranslator> Translator { get; } = new();

    /// <summary>
    /// Gets the query executor.
    /// </summary>
    public FakeQueryExecutor Executor { get; } = new();

    /// <summary>
    /// Gets the presenter.
    /// </summary>
    public LedgerAccountPresenter Presenter { get; }

    /// <summary>
    /// Gets the UI copy.
    /// </summary>
    public LedgerUiCopy UiCopy { get; }

    /// <summary>
    /// Gets the default mapping writer.
    /// </summary>
    public DefaultMappingWriter MappingWriter { get; }

    /// <summary>
    /// Builds the attributes of a template: expense and input VAT debited, payable credited with the gross amount.
    /// </summary>
    /// <param name="code">The template code.</param>
    /// <param name="withRate">Whether the template taxes the amount.</param>
    /// <returns>The attributes.</returns>
    public static AccountingTemplateValues TemplateValues(string code, bool withRate = true)
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal) { ["it"] = "Nome " + code, ["de"] = "Name " + code, ["fr"] = "Nom " + code, ["en"] = "Name " + code };
        var descriptions = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Description " + code, ["it"] = "Descrizione " + code };
        List<AccountingTemplateParameter> parameters = [new("amount", "amount")];
        if (withRate)
        {
            parameters.Add(new AccountingTemplateParameter("tax_rate", "rate"));
        }

        parameters.Add(new AccountingTemplateParameter("expense", "account"));
        parameters.Add(new AccountingTemplateParameter("payable", "account"));
        List<AccountingTemplateLine> lines = withRate
            ? [new("$expense", "debit", "amount", "Net"), new("$payable", "credit", "gross"), new("2200", "debit", "tax")]
            : [new("$expense", "debit", "amount"), new("$payable", "credit", "amount")];
        return new AccountingTemplateValues(code, "expense", "standard", "statutory", names, descriptions, parameters, lines, IsActive: true);
    }

    /// <summary>
    /// Adds an account to the repository.
    /// </summary>
    /// <param name="code">The account code.</param>
    /// <param name="parent">The parent account, if any.</param>
    /// <param name="type">The account type.</param>
    /// <param name="normalBalance">The normal balance side.</param>
    /// <returns>The account.</returns>
    public LedgerAccount AddAccount(string code, LedgerAccount? parent = null, string type = LedgerAccountTypes.Asset, string normalBalance = NormalBalances.Debit)
    {
        var account = new LedgerAccount(code, "Account " + code, type, normalBalance);
        account.AssignCompany(CompanyId);
        account.PlaceUnder(parent);
        Accounts.Items.Add(account);
        return account;
    }

    /// <summary>
    /// Adds a direct mapping to the repository.
    /// </summary>
    /// <param name="source">The source account.</param>
    /// <param name="targetCode">The target account code.</param>
    /// <param name="sourceStandard">The source standard.</param>
    /// <param name="targetStandard">The target standard.</param>
    /// <returns>The mapping.</returns>
    public LedgerAccountMapping AddMapping(LedgerAccount source, string targetCode = "2000", string sourceStandard = "ch_kmu_pme", string targetStandard = "it_general_ledger")
    {
        ArgumentNullException.ThrowIfNull(source);
        var mapping = new LedgerAccountMapping(new LedgerAccountMappingValues(
            source.Id, null, sourceStandard, targetStandard, targetCode, "Target " + targetCode, MappingTypes.Direct, IsBidirectional: false, 100m, null, IsActive: true));
        mapping.AssignCompany(CompanyId);
        Mappings.Items.Add(mapping);
        return mapping;
    }

    /// <summary>
    /// Adds a membership of the signed-in user in the tenant.
    /// </summary>
    /// <param name="role">The role.</param>
    /// <param name="permissions">The permission grants.</param>
    /// <returns>The membership.</returns>
    public TenantMembership AddMembership(string role, params string[] permissions)
    {
        var membership = new TenantMembership(Tenant.Id, UserId, role);
        membership.ReplacePermissions(permissions);
        Memberships.Items.Add(membership);
        return membership;
    }

    /// <summary>
    /// Adds a template to the repository.
    /// </summary>
    /// <param name="code">The template code.</param>
    /// <param name="tenantId">The tenant, or <see langword="null"/> for a global template.</param>
    /// <param name="system">Whether the template is a system template.</param>
    /// <param name="withRate">Whether the template taxes the amount (net, tax and gross lines).</param>
    /// <returns>The template.</returns>
    public AccountingTemplate AddTemplate(string code, Guid? tenantId, bool system = false, bool withRate = true)
    {
        var template = new AccountingTemplate(code);
        template.Apply(TemplateValues(code, withRate));
        template.AssignTenant(tenantId);
        if (system)
        {
            template.MarkSystem();
        }

        AccountingTemplates.Items.Add(template);
        return template;
    }

    /// <summary>
    /// Adds a calendar fiscal year with its twelve monthly periods to the repositories.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="closed">Whether the periods start closed.</param>
    /// <returns>The fiscal year.</returns>
    public FiscalYear AddCalendarYear(int year = 2026, bool closed = false)
    {
        var fiscalYear = AddYearWithoutPeriods(year);
        for (var month = 1; month <= 12; month++)
        {
            _ = AddPeriod(fiscalYear, month, closed);
        }

        return fiscalYear;
    }

    /// <summary>
    /// Adds a calendar fiscal year to the repository, for a test that adds the periods it needs itself.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <returns>The fiscal year.</returns>
    public FiscalYear AddYearWithoutPeriods(int year = 2026)
    {
        var fiscalYear = new FiscalYear(string.Create(CultureInfo.InvariantCulture, $"FY{year}"), new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));
        FiscalYears.Items.Add(fiscalYear);
        return fiscalYear;
    }

    /// <summary>
    /// Adds a fiscal period to the repository: the month of the number of the year, or the last two days of the year for the
    /// adjustment period 13.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="number">The period number.</param>
    /// <param name="closed">Whether the period is closed.</param>
    /// <returns>The period.</returns>
    public FiscalPeriod AddPeriod(FiscalYear year, int number, bool closed = false)
    {
        ArgumentNullException.ThrowIfNull(year);
        var start = number == 13 ? new DateOnly(year.StartDate.Year, 12, 30) : new DateOnly(year.StartDate.Year, number, 1);
        var end = number == 13 ? new DateOnly(year.StartDate.Year, 12, 31) : new DateOnly(year.StartDate.Year, number, DateTime.DaysInMonth(year.StartDate.Year, number));
        var period = new FiscalPeriod(year.Id, number, string.Create(CultureInfo.InvariantCulture, $"Period {number}"), start, end);
        if (closed)
        {
            period.Close();
        }

        FiscalPeriods.Items.Add(period);
        return period;
    }

    /// <summary>
    /// Stores accounting preferences on the tenant: the account codes by preference key.
    /// </summary>
    /// <param name="accountCodes">The account code of each preference key under "accounts".</param>
    public void SetAccountPreferences(IReadOnlyDictionary<string, string> accountCodes)
    {
        var accounts = JsonSerializer.SerializeToElement(accountCodes);
        _ = Tenant.UpdatePreferences(TenantPreferenceGroups.Accounting, new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["accounts"] = accounts });
    }
}
