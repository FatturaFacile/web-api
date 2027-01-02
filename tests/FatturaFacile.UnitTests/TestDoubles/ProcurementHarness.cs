// <copyright file="ProcurementHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Buying;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Posting;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds the procurement services over in-memory repositories: the handlers and the validators of the procurement
/// namespaces and of the requisitions (AddBuying, a product lookup that knows every product, the mapper and a budget
/// gateway that defaults to "no budget configured"), the shared services, and fakes for the tenant, the user, the calendar and the unit of work. Reusable by the
/// tests of every procurement slice.
/// </summary>
public sealed class ProcurementHarness : IDisposable
{
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;
    private int _numbers;

    public ProcurementHarness()
    {
        Products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Budget.Setup(b => b.CheckAsync(It.IsAny<IReadOnlyDictionary<string, decimal>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyDictionary<string, decimal> amounts, string currency, int year, Guid? _, CancellationToken _) =>
                new RequisitionBudgetCheck(currency, year, RequisitionBudgetCheck.Warning, 0m, 0m, 0m, 0m, amounts.Values.Sum(), -amounts.Values.Sum(), IsOverBudget: false, 0m, HasConfiguredBudget: false, Now));
        ActingScope.Setup(a => a.ActAs(It.IsAny<Guid>())).Returns((Guid user) =>
        {
            ActedAs.Add(user);
            return Mock.Of<IDisposable>();
        });
        TenantProvider.SetupGet(t => t.TenantId).Returns(Tenant);
        CurrentUser.SetupGet(u => u.UserId).Returns(() => ActingUser);
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(() => Today);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        People.Setup(p => p.MembersWithRoleAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        UnitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Transaction.Object);
        Clock.SetupGet(c => c.UtcNow).Returns(() => Now);
        Sequence.Setup(s => s.NextAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string type, int year, CancellationToken _) =>
            {
                _numbers++;
                var prefix = type switch
                {
                    DocumentTypes.PurchaseRequisition => "PR-",
                    DocumentTypes.Rfq => "RFQ-",
                    _ => "PO-",
                };
                return new DocumentNumber(prefix + year.ToString(System.Globalization.CultureInfo.InvariantCulture) + "-" + _numbers.ToString("0000", System.Globalization.CultureInfo.InvariantCulture), _numbers, year);
            });
        EventLog.Setup(e => e.RecordAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .Callback((string type, Guid id, string name, IReadOnlyDictionary<string, object?>? payload, CancellationToken _) => Events.Add((type, id, name, payload)))
            .Returns(Task.CompletedTask);

        var services = new ServiceCollection();
        _ = services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));
        _ = services.AddSingleton(typeof(ICrossTenantReader<>), typeof(InMemoryCrossTenantReader<>));
        _ = services.AddSingleton(TenantProvider.Object);
        _ = services.AddSingleton(CurrentUser.Object);
        _ = services.AddSingleton(Calendar.Object);
        _ = services.AddSingleton(UnitOfWork.Object);
        _ = services.AddSingleton(CallOffWriter.Object);
        _ = services.AddSingleton(Clock.Object);
        _ = services.AddSingleton(Sequence.Object);
        _ = services.AddSingleton(EventLog.Object);
        _ = services.AddSingleton<IQueryExecutor, FakeQueryExecutor>();
        _ = services.AddSingleton<IGridQuery, GridQuery>();
        _ = services.AddScoped<ISupplierDirectory, InMemorySupplierDirectory>();
        _ = services.AddSingleton(Products.Object);
        _ = services.AddSingleton<IProjectLookup>(Projects);
        _ = services.AddSingleton(Budget.Object);
        _ = services.AddSingleton(Mock.Of<FatturaFacile.Application.Budgeting.SpendControl.IPurchaseBudgetControl>());
        _ = services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        _ = services.AddSingleton<IRfqNotifier>(Notifier);
        _ = services.AddSingleton<IRfqFileStore>(Files);
        _ = services.AddSingleton(Users.Object);
        _ = services.AddSingleton(TestMapper.Create());
        _ = services.AddSingleton(ApprovalMailer.Object);
        _ = services.AddSingleton(PushGateway.Object);
        _ = services.AddSingleton(Translator.Object);
        _ = services.AddSingleton(ActingScope.Object);
        _ = services.AddSingleton(People.Object);
        _ = services.AddSingleton(Sender.Object);
        _ = services.AddSingleton(Microsoft.Extensions.Options.Options.Create(new ReportLinkOptions { SigningKey = "harness-signing-key", FrontendUrl = "https://app.test/" }));
        _ = services.AddSingleton<ReportLinkSigner>();
        _ = services.AddSingleton<MobilePushService>();
        _ = services.AddProcurement();
        _ = services.AddBuying();

        // Approving, cancelling and submitting vote on, close or start the approval workflow of the document.
        _ = services.AddWorkflows();
        _ = services.AddSingleton(Mock.Of<IWorkflowSubjectDirectory>());
        _ = services.AddSingleton(Mock.Of<IModuleAccessGate>());
        _ = services.AddSingleton<IAuditKeyring>(new AuditKeyring(Microsoft.Extensions.Options.Options.Create(new AuditLedgerOptions { AllowDevelopmentFallbackKey = true })));
        _ = services.AddSupplierMaster();

        // The purchase and payment gates also read the compliance dossier of the supplier portal.
        _ = services.AddSingleton(TimeProvider.System);
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.SupplierOnboardingReader>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.SupplierDossierBuilder>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.SupplierDossierGate>();

        // A goods receipt also follows the shipping notices that announced the delivery.
        _ = services.AddScoped<FatturaFacile.Application.SupplierCatalogs.CatalogPaging>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.SupplierPortalContext>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.OrderCollaborationStore>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.AsnStore>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.AsnReader>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.AsnReceivingDesk>();
        _ = services.AddScoped<FatturaFacile.Application.SupplierPortals.AsnReceiptFollower>();
        _ = services.AddSingleton(Mock.Of<IAuditLedger>());
        _ = services.AddScoped<WarehouseLocations>();
        _ = services.AddSingleton(AcademyEvents.Object);
        _ = services.AddSingleton(Mock.Of<FatturaFacile.Application.AuditLedger.Common.IAuditLedger>());
        _ = services.AddScoped<FatturaFacile.Application.Procurement.InvoiceMatching.InvoiceMatchSupplierSummarySource>();
        _ = services.AddScoped<BinLocator>();
        _ = services.AddScoped<InventoryCostLayerKeeper>();
        _ = services.AddScoped<StockLedgerPoster>();
        _ = FatturaFacile.Application.Quality.QualityRegistration.AddQuality(services);
        _ = services.AddScoped<InboundInspections>();
        _ = services.AddScoped<FatturaFacile.Application.Inventory.Lots.StockLotRestrictions>();
        _ = services.AddScoped<FatturaFacile.Application.Inventory.Shared.InventoryManagerAccess>();
        _ = services.AddScoped<OrderLineItemIndex>();
        _ = services.AddScoped<ReceiptLotBook>();
        _ = services.AddScoped<InvoiceExchangeRateFreezer>();
        _ = services.AddScoped<AccountingCurrency>();
        _ = services.AddScoped<PostingAccountResolver>();
        _ = services.AddScoped<LedgerPostingAccounts>();
        _ = services.AddScoped<PeriodLockChecker>();
        _ = services.AddScoped<FatturaFacile.Application.Ledger.Periods.IPeriodPermissions, FatturaFacile.Application.Ledger.Periods.DeniedPeriodPermissions>();
        _ = services.AddScoped<FatturaFacile.Application.Ledger.Periods.IPostingDateGuard, FatturaFacile.Application.Ledger.Periods.PostingDateGuard>();
        _ = services.AddScoped<FiscalPeriodResolver>();
        _ = services.AddScoped<JournalNumberAssigner>();
        _ = services.AddScoped<SubledgerOpenItems>();
        _ = services.AddScoped<JournalSubledgerWriter>();
        _ = services.AddScoped<ClosingActor>();
        _ = services.AddScoped<JournalPostingService>();
        _ = services.AddScoped<LedgerSourcePoster>();
        _ = services.AddScoped<LedgerDefaultAccounts>();
        _ = services.AddSingleton(GrIrJournal.Object);
        _ = services.AddSingleton(LandedCostJournal.Object);
        _ = services.AddSingleton(PurchaseReturnJournal.Object);
        _ = services.AddSingleton(GoodsReceiptJournal.Object);
        var assembly = typeof(ProcurementRegistration).Assembly;
        foreach (var type in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && ((t.Namespace ?? string.Empty).StartsWith("FatturaFacile.Application.Procurement.", StringComparison.Ordinal) || (t.Namespace ?? string.Empty).StartsWith("FatturaFacile.Application.Buying.Requisitions", StringComparison.Ordinal) || string.Equals(t.Namespace, "FatturaFacile.Application.SupplierMaster", StringComparison.Ordinal))))
        {
            foreach (var contract in type.GetInterfaces().Where(i => i.IsGenericType && (i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) || i.GetGenericTypeDefinition() == typeof(IRequestHandler<>) || i.GetGenericTypeDefinition() == typeof(IValidator<>))))
            {
                _ = services.AddScoped(contract, type);
            }
        }

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateScope();
    }

    public static DateOnly DefaultToday { get; } = new(2026, 12, 1);

    public Guid Tenant { get; } = Guid.NewGuid();

    public Guid ActingUser { get; set; } = Guid.NewGuid();

    public DateOnly Today { get; set; } = DefaultToday;

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<ITenantCalendar> Calendar { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    /// <summary>Gets the transaction double of the handlers that open their own.</summary>
    public Mock<IUnitOfWorkTransaction> Transaction { get; } = new();

    public Mock<ICallOffOrderWriter> CallOffWriter { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IDocumentSequence> Sequence { get; } = new();

    public Mock<IProductLookup> Products { get; } = new();

    /// <summary>Gets the projects of the company; every project exists until <see cref="StubProjectLookup.AcceptAll"/> is turned off.</summary>
    public StubProjectLookup Projects { get; } = new();

    public Mock<IRequisitionBudgetGateway> Budget { get; } = new();

    public Mock<IDocumentEventRecorder> EventLog { get; } = new();

    /// <summary>Gets the mail transport double of the requisition approval requests.</summary>
    public Mock<IRequisitionApprovalMailer> ApprovalMailer { get; } = new();

    /// <summary>Gets the push gateway double.</summary>
    public Mock<IMobilePushGateway> PushGateway { get; } = new();

    /// <summary>Gets the translator double; it has no translation.</summary>
    public Mock<ITranslator> Translator { get; } = new();

    /// <summary>Gets the double that switches the caller; it records the users in <see cref="ActedAs"/>.</summary>
    public Mock<IActingUser> ActingScope { get; } = new();

    public IList<Guid> ActedAs { get; } = [];

    public Mock<IWorkflowPeopleDirectory> People { get; } = new();

    public Mock<ISender> Sender { get; } = new();

    /// <summary>
    /// Gets the double of the publisher that feeds the Academy missions: it accepts every event.
    /// </summary>
    public Mock<FatturaFacile.Application.Academy.Missions.IAcademyErpEventPublisher> AcademyEvents { get; } = new();

    /// <summary>
    /// Gets the ledger poster double of the GR/IR closings: it books nothing and answers no entry.
    /// </summary>
    public Mock<IGrIrJournalPoster> GrIrJournal { get; } = new();

    /// <summary>
    /// Gets the ledger poster double of the landed costs: it books nothing and answers no entry.
    /// </summary>
    public Mock<ILandedCostJournalPoster> LandedCostJournal { get; } = new();

    /// <summary>
    /// Gets the ledger poster double of the returns to suppliers: it books nothing and answers no entry.
    /// </summary>
    public Mock<IPurchaseReturnJournalPoster> PurchaseReturnJournal { get; } = new();

    /// <summary>
    /// Gets the ledger poster double of the goods receipts: it books nothing and answers no entry.
    /// </summary>
    public Mock<IGoodsReceiptJournalPoster> GoodsReceiptJournal { get; } = new();

    public RecordingRfqNotifier Notifier { get; } = new();

    public InMemoryRfqFileStore Files { get; } = new();

    public Mock<IUserDirectory> Users { get; } = new();

    public DateTime Now { get; set; } = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    public IList<(string DocumentType, Guid DocumentId, string Name, IReadOnlyDictionary<string, object?>? Payload)> Events { get; } = [];

    public static void ForceStatus(PurchaseOrder order, string status)
    {
        ArgumentNullException.ThrowIfNull(order);
        typeof(PurchaseOrder).GetProperty(nameof(PurchaseOrder.Status))!.SetValue(order, status);
    }

    public static void SetProperty(object target, string property, object? value)
    {
        ArgumentNullException.ThrowIfNull(target);
        var info = target.GetType().GetProperty(property)!;
        if (info.SetMethod is not null)
        {
            info.SetValue(target, value);
            return;
        }

        (info.DeclaringType ?? target.GetType()).GetField("<" + property + ">k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(target, value);
    }

    public InMemoryRepository<T> Repository<T>()
        where T : class, FatturaFacile.Domain.Primitives.IEntity =>
        (InMemoryRepository<T>)_scope.ServiceProvider.GetRequiredService<IRepository<T>>();

    public T Service<T>()
        where T : notnull =>
        _scope.ServiceProvider.GetRequiredService<T>();

    public IRequestHandler<TRequest, TResponse> Handler<TRequest, TResponse>()
        where TRequest : IRequest<TResponse> =>
        _scope.ServiceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendCoreAsync(request);
    }

    public async Task<IReadOnlyDictionary<string, string[]>> ValidateAsync<T>(T request)
    {
        var result = await Service<IValidator<T>>().ValidateAsync(request);
        return result.Errors.GroupBy(e => e.PropertyName, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray(), StringComparer.Ordinal);
    }

    public Contact AddContact(string name, string type = ContactTypes.Supplier)
    {
        var contact = new Contact(type, "CH");
        contact.SetLegalProfile(LegalTypes.Company, name, null, null);
        contact.AssignTenant(Tenant);
        Repository<Contact>().Items.Add(contact);
        return contact;
    }

    public Supplier AddSupplier(string code = "SUP-1", string name = "Acme", Action<Supplier>? configure = null)
    {
        var contact = AddContact(name);
        var supplier = new Supplier(contact.Id, code, name);
        supplier.AssignTenant(Tenant);
        configure?.Invoke(supplier);
        Repository<Supplier>().Items.Add(supplier);
        return supplier;
    }

    public SupplierCategory AddCategory(string code = "RAW", string name = "Raw materials")
    {
        var category = new SupplierCategory(code, name);
        category.AssignTenant(Tenant);
        Repository<SupplierCategory>().Items.Add(category);
        return category;
    }

    public SupplierDocument AddDocument(Guid supplierId, string type = "DURC", string? expires = null, bool mandatory = false)
    {
        var document = new SupplierDocument(supplierId, type);
        document.AssignTenant(Tenant);
        document.Describe(null, null, expires is null ? null : DateOnly.ParseExact(expires, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), mandatory, null, null);
        Repository<SupplierDocument>().Items.Add(document);
        return document;
    }

    public PurchaseOrder AddOrder(Guid supplierId, string number, string date, string? due = null, string status = PurchaseOrderStatus.Draft)
    {
        var order = new PurchaseOrder(supplierId, number, Day(date), "EUR");
        order.AssignTenant(Tenant);
        order.SetDeliveryDueDate(due is null ? null : Day(due));
        if (!string.Equals(status, PurchaseOrderStatus.Draft, StringComparison.Ordinal))
        {
            ForceStatus(order, status);
        }

        Repository<PurchaseOrder>().Items.Add(order);
        return order;
    }

    public GoodsReceipt AddReceipt(Guid supplierId, Guid? orderId, string date, params decimal[] lineQuantities)
    {
        var receipt = new GoodsReceipt(supplierId, "GR-" + Repository<GoodsReceipt>().Items.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), Day(date));
        receipt.AssignTenant(Tenant);
        receipt.SetPurchaseOrder(orderId);
        Repository<GoodsReceipt>().Items.Add(receipt);
        foreach (var quantity in lineQuantities)
        {
            var line = new GoodsReceiptItem(receipt.Id, "Line", quantity, 1m);
            line.AssignTenant(Tenant);
            Repository<GoodsReceiptItem>().Items.Add(line);
        }

        return receipt;
    }

    public SupplierCatalog AddCatalog(Guid supplierId, string partNumber = "PN-1", string name = "Item", Action<SupplierCatalog>? configure = null)
    {
        var catalog = new SupplierCatalog(supplierId, partNumber, name);
        catalog.AssignTenant(Tenant);
        configure?.Invoke(catalog);
        Repository<SupplierCatalog>().Items.Add(catalog);
        return catalog;
    }

    public SupplierPriceList AddPrice(Guid catalogId, decimal unitPrice, string validFrom = "2026-01-01", string? validTo = null, decimal minQuantity = 1m, string currency = "EUR")
    {
        var price = new SupplierPriceList(catalogId, currency, minQuantity, unitPrice, Day(validFrom), validTo is null ? null : Day(validTo));
        price.AssignTenant(Tenant);
        Repository<SupplierPriceList>().Items.Add(price);
        return price;
    }

    public SupplierContract AddContract(Guid supplierId, string number = "C-1", string start = "2026-01-01", string end = "2026-12-31", Action<SupplierContract>? configure = null)
    {
        var contract = new SupplierContract(supplierId, number, "Framework " + number, SupplierContractTypes.Framework, Day(start), Day(end));
        contract.AssignTenant(Tenant);
        configure?.Invoke(contract);
        Repository<SupplierContract>().Items.Add(contract);
        return contract;
    }

    public SupplierContractLine AddContractLine(Guid contractId, string description = "Bolts", decimal unitPrice = 10m, string validFrom = "2026-01-01", Action<SupplierContractLine>? configure = null)
    {
        var line = new SupplierContractLine(contractId, description, unitPrice, Day(validFrom));
        line.AssignTenant(Tenant);
        configure?.Invoke(line);
        Repository<SupplierContractLine>().Items.Add(line);
        return line;
    }

    public PurchaseOrderLine AddOrderLine(PurchaseOrder order, decimal quantity = 10m, decimal unitPrice = 5m, Action<PurchaseOrderLine>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(order);
        var number = Repository<PurchaseOrderLine>().Items.Count(l => l.PurchaseOrderId == order.Id) + 1;
        var line = new PurchaseOrderLine(order.Id, number, "Line " + number.ToString(System.Globalization.CultureInfo.InvariantCulture), quantity);
        line.AssignTenant(Tenant);
        var net = decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
        line.ApplyTerms(new PurchaseOrderLineTerms
        {
            Uom = "PCE",
            BaseUom = "PCE",
            UomConversionFactor = 1m,
            QuantityBaseOrdered = quantity,
            UnitPrice = unitPrice,
            TaxRate = 22m,
            LineNetAmount = net,
            LineTaxAmount = decimal.Round(net * 0.22m, 2, MidpointRounding.AwayFromZero),
            LineTotalAmount = net + decimal.Round(net * 0.22m, 2, MidpointRounding.AwayFromZero),
        });
        configure?.Invoke(line);
        Repository<PurchaseOrderLine>().Items.Add(line);
        return line;
    }

    public TenantMembership AddMember(Guid userId)
    {
        var membership = new TenantMembership(Tenant, userId, TenantRoles.Member);
        Repository<TenantMembership>().Items.Add(membership);
        return membership;
    }

    public ApprovalMatrix AddMatrix(string name, string alias = ApprovalMatrixTargets.PurchaseOrder, Guid? costCenter = null, bool active = true, params int[] levels)
    {
        var matrix = new ApprovalMatrix("M-" + name, name, ApprovalMatrixTargets.StoredType(alias));
        matrix.AssignTenant(Tenant);
        if (!active)
        {
            matrix.Deactivate();
        }

        Repository<ApprovalMatrix>().Items.Add(matrix);
        if (costCenter is { } center)
        {
            var rule = ApprovalMatrixRule.ForCostCenter(matrix.Id, center);
            rule.AssignTenant(Tenant);
            Repository<ApprovalMatrixRule>().Items.Add(rule);
        }

        foreach (var level in levels)
        {
            var tier = new ApprovalMatrixTier(matrix.Id, level, ApproverTypes.Role, "admin");
            tier.AssignTenant(Tenant);
            tier.SetThresholds(level * 100m, null, "EUR");
            Repository<ApprovalMatrixTier>().Items.Add(tier);
        }

        return matrix;
    }

    public Tenant UseTenantRecord(string currency)
    {
        var record = new Tenant("Acme", "Acme SA", "CH", currency);
        Repository<Tenant>().Items.Add(record);
        TenantProvider.SetupGet(t => t.TenantId).Returns(record.Id);
        return record;
    }

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
    }

    private static DateOnly Day(string text) => DateOnly.ParseExact(text, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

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
