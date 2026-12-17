// <copyright file="PayablesHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real payables services and handlers over in-memory repositories, with doubles for the clock, the calendar, the current
/// user, the unit of work, the user directory, the compliance gate and the aging exporter.
/// </summary>
public sealed class PayablesHarness : IDisposable
{
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;
    private int _tick;

    public PayablesHarness()
    {
        Tenant = new Tenant("Acme", "Acme SA", "CH", "EUR");
        TenantProvider.SetupGet(t => t.TenantId).Returns(Tenant.Id);
        CurrentUser.SetupGet(u => u.UserId).Returns(() => ActingUser);
        CurrentUser.SetupGet(u => u.Locale).Returns(() => UserLocale);
        Clock.SetupGet(c => c.UtcNow).Returns(() => Now.AddSeconds(_tick++));
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        Users.Setup(u => u.FindAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new UserInfo { Id = id, Name = "User " + id.ToString("N")[..4], Email = "u@test", Locale = "en" });
        Gate.Setup(g => g.AssertCanBePaidAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        Exporter.Setup(e => e.PdfAsync(It.IsAny<PayablesAgingReport>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PayablesFile([1], "application/pdf", "aging.pdf"));
        Exporter.Setup(e => e.XlsxAsync(It.IsAny<PayablesAgingReport>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PayablesFile([2], "application/vnd.ms-excel", "aging.xlsx"));

        var services = new ServiceCollection();
        _ = services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));
        _ = services.AddSingleton(TenantProvider.Object);
        _ = services.AddSingleton(CurrentUser.Object);
        _ = services.AddSingleton(Clock.Object);
        _ = services.AddSingleton(Calendar.Object);
        _ = services.AddSingleton(UnitOfWork.Object);
        _ = services.AddSingleton(Users.Object);
        _ = services.AddSingleton(Gate.Object);
        _ = services.AddSingleton(Exporter.Object);
        _ = services.AddSingleton<IQueryExecutor, FakeQueryExecutor>();
        _ = services.AddSingleton<IGridQuery, GridQuery>();
        _ = services.AddScoped<ReceivablesSettings>();
        _ = services.AddPayables();
        _ = services.AddSingleton(Journal.Object);
        foreach (var type in typeof(PayablesRegistration).Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && string.Equals(t.Namespace, typeof(PayablesRegistration).Namespace, StringComparison.Ordinal)))
        {
            var contracts = type.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)).ToList();
            if (contracts.Count == 0)
            {
                continue;
            }

            // The handler is registered as itself too, so a test can resolve it without going through MediatR.
            _ = services.AddScoped(type);
            foreach (var contract in contracts)
            {
                _ = services.AddScoped(contract, provider => provider.GetRequiredService(type));
            }
        }

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateScope();
        Repository<Tenant>().Items.Add(Tenant);
    }

    public static DateOnly Today { get; } = new(2026, 12, 1);

    public static DateTime Now { get; } = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

    public Tenant Tenant { get; }

    public Guid ActingUser { get; set; } = Guid.NewGuid();

    public string? UserLocale { get; set; } = "en";

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantCalendar> Calendar { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IUserDirectory> Users { get; } = new();

    public Mock<ISupplierComplianceGate> Gate { get; } = new();

    /// <summary>
    /// Gets the ledger poster double of the payment runs: it books nothing and answers no entry.
    /// </summary>
    public Mock<ISupplierPaymentJournalPoster> Journal { get; } = new();

    public Mock<IPayablesAgingExporter> Exporter { get; } = new();

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder that mirrors the eleven filters of the endpoint.")]
    public static PayableItemsFilter ItemFilter(string? supplierId = null, string? status = null, string? documentType = null, string? currency = null, string? dueFrom = null, string? dueTo = null, string? skontoOnly = null, string? openOnly = null, string? search = null, string? perPage = null, string? page = null) =>
        new(supplierId, status, documentType, currency, dueFrom, dueTo, skontoOnly, openOnly, search, perPage, page);

    public static PayableBatchCriteriaInput Criteria(IEnumerable<Guid>? itemIds = null, IEnumerable<Guid>? setOffIds = null, string cutoff = "2030-01-01", bool skonto = false, string currency = "EUR", Guid? supplier = null) => new()
    {
        CutoffDate = new Optional<string?>(cutoff),
        PrioritizeSkonto = new Optional<bool?>(skonto),
        Currency = new Optional<string?>(currency),
        SupplierId = new Optional<Guid?>(supplier),
        ItemIds = new Optional<IReadOnlyList<string>?>(itemIds is null ? null : [.. itemIds.Select(i => i.ToString("D"))]),
        SetOffIds = new Optional<IReadOnlyList<string>?>(setOffIds is null ? null : [.. setOffIds.Select(i => i.ToString("D"))]),
    };

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder that mirrors the fields of the endpoint.")]
    public static PaymentRunCriteriaInput RunCriteria(
        IEnumerable<Guid>? itemIds = null,
        IEnumerable<Guid>? setOffIds = null,
        string cutoff = "2030-01-01",
        string execution = "2026-12-01",
        bool skonto = false,
        bool netCredits = true,
        string currency = "eur",
        IEnumerable<Guid>? suppliers = null,
        Guid? bankAccount = null,
        string? notes = null) => new()
        {
            Currency = new Optional<string?>(currency),
            CutoffDate = new Optional<string?>(cutoff),
            ExecutionDate = new Optional<string?>(execution),
            BankAccountId = new Optional<Guid?>(bankAccount),
            IncludeSkonto = new Optional<bool?>(skonto),
            NetCreditNotes = new Optional<bool?>(netCredits),
            SupplierIds = new Optional<IReadOnlyList<string>?>(suppliers is null ? null : [.. suppliers.Select(i => i.ToString("D"))]),
            ItemIds = new Optional<IReadOnlyList<string>?>(itemIds is null ? null : [.. itemIds.Select(i => i.ToString("D"))]),
            SetOffIds = new Optional<IReadOnlyList<string>?>(setOffIds is null ? null : [.. setOffIds.Select(i => i.ToString("D"))]),
            Notes = new Optional<string?>(notes),
        };

    public InMemoryRepository<T> Repository<T>()
        where T : class, FatturaFacile.Domain.Primitives.IEntity =>
        (InMemoryRepository<T>)_scope.ServiceProvider.GetRequiredService<IRepository<T>>();

    public T Service<T>()
        where T : notnull =>
        _scope.ServiceProvider.GetRequiredService<T>();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendCoreAsync(request);
    }

    public Contact AddSupplier(string name, string? iban = "CH9300762011623852957")
    {
        var contact = new Contact(ContactTypes.Supplier, "CH");
        contact.SetLegalProfile(LegalTypes.Company, name, null, null);
        contact.SetBanking(iban, null);
        contact.AssignTenant(Tenant.Id);
        Repository<Contact>().Items.Add(contact);
        return contact;
    }

    public PassiveInvoice AddInvoice(Guid supplier, string number, decimal net, string due = "2026-04-05", string documentType = "TD01", decimal paid = 0m, string? qr = null)
    {
        var invoice = new PassiveInvoice(supplier, number, new DateOnly(2026, 3, 5));
        invoice.AssignTenant(Tenant.Id);
        invoice.SetKind(documentType, "EUR");
        invoice.SetTerms(DateOnly.Parse(due, CultureInfo.InvariantCulture), null);
        invoice.SetAmounts(net * 1.22m, net, net * 0.22m, 0m, 0m, 0m);
        invoice.SetSource(null, "seed.xml", null, qr);
        if (paid > 0m)
        {
            invoice.ApplyPaid(paid);
        }

        Repository<PassiveInvoice>().Items.Add(invoice);
        return invoice;
    }

    public PayableSupplierTerm AddAgreement(Guid supplier, decimal percentage = 2m, int days = 36500)
    {
        var term = new PayableSupplierTerm(supplier, percentage, days);
        term.AssignTenant(Tenant.Id);
        Repository<PayableSupplierTerm>().Items.Add(term);
        return term;
    }

    public async Task<IReadOnlyList<PayableItemDto>> ItemsAsync(PayableItemsFilter? filter = null)
    {
        var result = await Send(new ListPayableItemsQuery(GridRequest.Default, filter ?? ItemFilter()));
        return result.Page!.Items;
    }

    public async Task<PayableBatchDto> CreateBatchAsync(IEnumerable<Guid>? itemIds = null, IEnumerable<Guid>? setOffIds = null, bool skonto = false)
    {
        var ids = itemIds ?? (await ItemsAsync(ItemFilter(documentType: "xml_invoice"))).Select(i => i.Id);
        return await Send(new CreatePayableBatchCommand(Criteria(ids, setOffIds ?? [], skonto: skonto)));
    }

    public Task<PaymentRunDto> CreateRunAsync(PaymentRunCriteriaInput? criteria = null) =>
        Send(new CreatePaymentRunCommand(criteria ?? RunCriteria()));

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
    }

    private async Task<TResponse> SendCoreAsync<TResponse>(IRequest<TResponse> request)
    {
        var contract = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = _scope.ServiceProvider.GetRequiredService(contract);
        try
        {
            return await ((Task<TResponse>)contract.GetMethod(nameof(IRequestHandler<,>.Handle))!.Invoke(handler, [request, CancellationToken.None])!).ConfigureAwait(false);
        }
        catch (System.Reflection.TargetInvocationException exception) when (exception.InnerException is not null)
        {
            // A handler that validates its request before awaiting throws synchronously: surface the real error, not the reflection wrapper.
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }
}
