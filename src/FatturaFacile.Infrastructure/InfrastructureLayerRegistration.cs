// <copyright file="InfrastructureLayerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Copilot;
using FatturaFacile.Application.AiCognitive.Insights;
using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.AiOrchestrator.Connectivity;
using FatturaFacile.Application.AiOrchestrator.Orchestration;
using FatturaFacile.Application.Analytics.Schedules;
using FatturaFacile.Application.Assistant;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BondedWarehouses;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Cmms.Reorders;
using FatturaFacile.Application.Crm.Campaigns;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Application.Crm.Merges;
using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.DebtCollection.Dispatch;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Payslips;
using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Passwords;
using FatturaFacile.Application.Iam.Pii;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.MasterData;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.Operations.Alerts;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.PlatformScalability;
using FatturaFacile.Application.Plm.Documents;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Purchases.PaymentFiles;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Application.RmaEngine.Photos;
using FatturaFacile.Application.Sales.BoundedContext;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Application.Settings.DocumentQuota;
using FatturaFacile.Application.Settings.ExchangeRates;
using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Application.Siem;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Application.Travel;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Application.Wms.PackingStations;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.AdventureParks;
using FatturaFacile.Infrastructure.AgentCommissions;
using FatturaFacile.Infrastructure.AiCognitive;
using FatturaFacile.Infrastructure.AiGovernance;
using FatturaFacile.Infrastructure.AiOrchestrator;
using FatturaFacile.Infrastructure.Analytics;
using FatturaFacile.Infrastructure.Aruba;
using FatturaFacile.Infrastructure.Assistant;
using FatturaFacile.Infrastructure.Associations;
using FatturaFacile.Infrastructure.AuditLedger;
using FatturaFacile.Infrastructure.BillsPortfolio;
using FatturaFacile.Infrastructure.BulkOperations;
using FatturaFacile.Infrastructure.Buying;
using FatturaFacile.Infrastructure.Catalog;
using FatturaFacile.Infrastructure.CertifiedMail;
using FatturaFacile.Infrastructure.Cmms;
using FatturaFacile.Infrastructure.CollaborationWorkspace;
using FatturaFacile.Infrastructure.Communication;
using FatturaFacile.Infrastructure.Crm;
using FatturaFacile.Infrastructure.CustomFields;
using FatturaFacile.Infrastructure.Customs;
using FatturaFacile.Infrastructure.DataExport;
using FatturaFacile.Infrastructure.DebtCollection;
using FatturaFacile.Infrastructure.DigitalPreservation;
using FatturaFacile.Infrastructure.DocumentManagement;
using FatturaFacile.Infrastructure.DocumentTrust;
using FatturaFacile.Infrastructure.Ecommerce;
using FatturaFacile.Infrastructure.ElectronicSignature;
using FatturaFacile.Infrastructure.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalRetail;
using FatturaFacile.Infrastructure.Governance;
using FatturaFacile.Infrastructure.HumanResources;
using FatturaFacile.Infrastructure.Iam;
using FatturaFacile.Infrastructure.Iam.Challenge;
using FatturaFacile.Infrastructure.Iam.Passkeys;
using FatturaFacile.Infrastructure.Iam.Scim;
using FatturaFacile.Infrastructure.Iam.Sso;
using FatturaFacile.Infrastructure.Idempotency;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Integrations;
using FatturaFacile.Infrastructure.Intrastat;
using FatturaFacile.Infrastructure.Inventory;
using FatturaFacile.Infrastructure.ItalianVat;
using FatturaFacile.Infrastructure.Ledger;
using FatturaFacile.Infrastructure.LiquidityPlanning;
using FatturaFacile.Infrastructure.Mail;
using FatturaFacile.Infrastructure.MasterData;
using FatturaFacile.Infrastructure.Mobile;
using FatturaFacile.Infrastructure.Observability;
using FatturaFacile.Infrastructure.OmnichannelMessaging;
using FatturaFacile.Infrastructure.OpenApiInvoice;
using FatturaFacile.Infrastructure.Operations;
using FatturaFacile.Infrastructure.Outbox;
using FatturaFacile.Infrastructure.PagoPa;
using FatturaFacile.Infrastructure.Payables;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Interceptors;
using FatturaFacile.Infrastructure.Persistence.InvariantCase;
using FatturaFacile.Infrastructure.Persistence.Repositories;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.Infrastructure.Plm;
using FatturaFacile.Infrastructure.Portal;
using FatturaFacile.Infrastructure.PrintDesigner;
using FatturaFacile.Infrastructure.Privacy;
using FatturaFacile.Infrastructure.Procurement;
using FatturaFacile.Infrastructure.ProjectManagement;
using FatturaFacile.Infrastructure.Purchases;
using FatturaFacile.Infrastructure.Quality;
using FatturaFacile.Infrastructure.Quoting;
using FatturaFacile.Infrastructure.Receivables;
using FatturaFacile.Infrastructure.ReturnableItems;
using FatturaFacile.Infrastructure.RmaEngine;
using FatturaFacile.Infrastructure.Sales;
using FatturaFacile.Infrastructure.Sdi;
using FatturaFacile.Infrastructure.Settings;
using FatturaFacile.Infrastructure.Siem;
using FatturaFacile.Infrastructure.StatutoryFinancials;
using FatturaFacile.Infrastructure.SupplierCatalogs;
using FatturaFacile.Infrastructure.SupplierMaster;
using FatturaFacile.Infrastructure.SupplierPortals;
using FatturaFacile.Infrastructure.SwissEbill;
using FatturaFacile.Infrastructure.Tenancy;
using FatturaFacile.Infrastructure.TenantBackups;
using FatturaFacile.Infrastructure.TransferPricing;
using FatturaFacile.Infrastructure.Translations;
using FatturaFacile.Infrastructure.Travel;
using FatturaFacile.Infrastructure.Treasury;
using FatturaFacile.Infrastructure.Wms;
using FatturaFacile.Infrastructure.Workflows;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure;

/// <summary>
/// Registration of the Infrastructure layer, usable by the Web API and by the WPF client.
/// </summary>
public static class InfrastructureLayerRegistration
{
    /// <summary>
    /// The assembly of the PostgreSQL migrations. The SQLite migrations have their own: each provider needs its own
    /// set, because the column types are written into the migration.
    /// </summary>
    public const string PostgreSqlMigrationsAssembly = "FatturaFacile.Migrations.PostgreSql";

    /// <summary>The assembly with the SQLite migrations of <see cref="ApplicationDbContext"/>.</summary>
    public const string SqliteMigrationsAssembly = "FatturaFacile.Migrations.Sqlite";

    /// <summary>
    /// Registers the persistence (SQLite or PostgreSQL from the "Persistence" section), the interceptors, the generic
    /// repository and unit of work, the tenancy providers, the identity directory, the idempotency store, the
    /// translator and the seeders. Hosts register their own <see cref="ICurrentUserService"/>, which replaces the
    /// anonymous default.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <param name="configureDbContext">Optional override of the database provider (for example a shared in-memory
    /// SQLite connection in tests); when set, the "Persistence" provider and connection string are ignored.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<DbContextOptionsBuilder>? configureDbContext = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        _ = services.AddMailTransport(configuration);
        _ = services.AddOptions<PersistenceOptions>().Bind(configuration.GetSection(PersistenceOptions.SectionName));
        _ = services.AddOptions<InventoryOptions>().Bind(configuration.GetSection(InventoryOptions.SectionName));
        _ = services.AddOptions<BondedWarehousesOptions>().Bind(configuration.GetSection(BondedWarehousesOptions.SectionName));
        _ = services.AddOptions<CmmsOptions>().Bind(configuration.GetSection(CmmsOptions.SectionName));

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.TryAddScoped<ICurrentUserService, SystemCurrentUserService>();
        _ = services.AddScoped<ITenantProvider, TenantProvider>();
        _ = services.AddSingleton<ISiemLedger, EfSiemLedger>();
        _ = services.AddObservabilityInfrastructure();
        _ = services.AddScoped<ICompanyBranchProvider, CompanyBranchProvider>();

        _ = services.AddSingleton<UuidV7Interceptor>();
        _ = services.AddScoped<TenantStampingInterceptor>();
        _ = services.AddSingleton<PosFiscalImmutabilityInterceptor>();
        _ = services.AddScoped<AuditableEntityInterceptor>();
        _ = services.AddOutbox();
        _ = services.AddScoped<OutboxSaveChangesInterceptor>();
        _ = services.AddScoped<IOutboxStore, EfOutboxStore>();

        _ = services.AddDbContextFactory<ApplicationDbContext>(
            (provider, options) => ConfigureDbContext(provider, options, configureDbContext),
            ServiceLifetime.Scoped);
        _ = services.AddScoped(provider =>
        {
            var context = provider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>().CreateDbContext();
            context.CollectsDomainEvents = true;
            return context;
        });

        _ = services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        _ = services.AddScoped<IPpeSerialRegistry, EfPpeSerialRegistry>();
        _ = services.AddScoped<IProductReferenceChecker, ProductReferenceChecker>();
        _ = services.AddScoped(typeof(ICrossTenantReader<>), typeof(EfCrossTenantReader<>));
        _ = services.AddScoped<IGovSodRuleCodes, EfGovSodRuleCodes>();
        _ = services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        _ = services.AddSingleton<IPackingScaleClient, TcpPackingScaleClient>();
        _ = services.AddOptions<FiscalPrinterOptions>().Bind(configuration.GetSection(FiscalPrinterOptions.SectionName));
        _ = services.AddFiscalPrinterInfrastructure();
        _ = services.AddAssociationsInfrastructure(configuration);
        _ = services.AddCertifiedMailInfrastructure(configuration);
        _ = services.AddOptions<Application.CustomerSatisfaction.CustomerSatisfactionOptions>()
            .Bind(configuration.GetSection(Application.CustomerSatisfaction.CustomerSatisfactionOptions.SectionName));
        services.TryAddScoped<Application.CustomerSatisfaction.ISurveyVoiceStore, CustomerSatisfaction.FileSystemSurveyVoiceStore>();
        _ = services.AddOptions<Application.Childcare.ChildcareOptions>().Bind(configuration.GetSection("Childcare"));
        _ = services.AddOptions<Childcare.ChildcareStorageOptions>().Bind(configuration.GetSection(Childcare.ChildcareStorageOptions.SectionName));
        services.TryAddScoped<Application.Childcare.IChildcareFileStore, Childcare.FileSystemChildcareFileStore>();
        _ = services.AddSingleton<IQueryExecutor, EfQueryExecutor>();
        _ = services.AddScoped<IIdempotencyStore, EfIdempotencyStore>();
        _ = services.AddScoped<ITranslator, EfTranslator>();
        _ = services.AddScoped<IUserDirectory, UserDirectory>();
        services.TryAddScoped<IAlertTargetLookup, EfAlertTargetLookup>();
        services.TryAddScoped<IProductLookup, CatalogProductLookup>();
        _ = services.AddScoped<IPortalAddressDirectory, EfPortalAddressDirectory>();
        services.TryAddScoped<IContactLedger, EfContactLedger>();
        _ = services.AddScoped<IPartnerArchive, EfPartnerArchive>().AddScoped<IPartnerReferenceStore, EfPartnerReferenceStore>();
        services.TryAddMailer<IStatementMailer, SmtpStatementMailer, UnavailableStatementMailer>();
        services.TryAddMailer<ICrmCampaignMailer, SmtpCrmCampaignMailer, UnavailableCrmCampaignMailer>();
        _ = services.AddScoped<ICrmContactReferences, EfCrmContactReferences>();
        services.TryAddScoped<ITravelExpenseSource, UnavailableTravelExpenseSource>();
        services.TryAddMailer<ICommissionStatementMailer, SmtpCommissionStatementMailer, UnavailableCommissionStatementMailer>();
        services.TryAddScoped<IAiProviderGateway, UnavailableAiProviderGateway>();
        services.TryAddScoped<IGovernedQueryExecutor, UnavailableGovernedQueryExecutor>();
        services.TryAddScoped<IPredictiveSignals, NoPredictiveSignals>();
        services.TryAddScoped<IAiProviderProbe, UnavailableAiProviderProbe>();
        services.TryAddScoped<IRoutingProbe, UnavailableRoutingProbe>();
        services.TryAddScoped<IRoutingPolicyHistory, EfRoutingPolicyHistory>();
        services.TryAddScoped<IWorkflowDefinitionHistory, EfWorkflowDefinitionHistory>();
        services.TryAddScoped<IWorkflowPeopleDirectory, EfWorkflowPeopleDirectory>();
        services.TryAddScoped<IWorkflowSubjectDirectory, EfWorkflowSubjectDirectory>();
        _ = services.AddOptions<WorkflowTokenOptions>().Bind(configuration.GetSection(WorkflowTokenOptions.SectionName));
        services.TryAddScoped<IAiProviderDriver, UnavailableAiProviderDriver>();
        _ = services.AddScoped<IAssistantReadOnlyRunner, EfAssistantReadOnlyRunner>();
        _ = services.AddReceivablesInfrastructure();
        _ = services.AddPayablesInfrastructure();
        _ = services.AddProcurementInfrastructure(configuration);
        services.TryAddMailer<ILiquidityAlertNotifier, SmtpLiquidityAlertNotifier, LoggingLiquidityAlertNotifier>();
        services.TryAddScoped<ICmmsReorderNotifier, LoggingCmmsReorderNotifier>();
        _ = services.AddQuotingInfrastructure(configuration);
        _ = services.AddMobileInfrastructure(configuration);
        _ = services.AddTenantBackupsInfrastructure(configuration);
        _ = services.AddScoped<ITaricCodeSearch, EfTaricCodeSearch>();
        _ = services.AddScoped<IDocumentSequence, EfDocumentSequence>();
        services.TryAddScoped<ICorrispettiviGateway>(provider =>
        {
            var driver = provider.GetRequiredService<IConfiguration>()["Corrispettivi:Driver"] ?? "local";
            return string.Equals(driver, "local", StringComparison.Ordinal) ? new LocalCorrispettiviGateway() : new UnavailableCorrispettiviGateway(driver);
        });
        _ = services.AddScoped<ISbcFigures, EfSbcFigures>();
        services.TryAddScoped<IQuoteConversionGateway, DefaultQuoteConversionGateway>();
        services.TryAddScoped<IPostedAccountingChecker, EfPostedAccountingChecker>();
        services.TryAddScoped<IDocumentUsageCounter, EfDocumentUsageCounter>();
        _ = services.AddScoped<IPassiveInvoiceHashLookup, EfPassiveInvoiceHashLookup>();
        services.TryAddScoped<IAccountPostingChecker, EfAccountPostingChecker>();
        services.TryAddScoped<ILedgerReferenceLookup, LedgerReferenceLookup>();
        services.TryAddScoped<ISupplierPaymentFileExporter, UnavailableSupplierPaymentFileExporter>();
        _ = services.AddScoped<IMemberDirectory, MemberDirectory>();
        _ = services.AddScoped<ICustomFieldDefinitionStore, EfCustomFieldDefinitionStore>();
        _ = services.AddScoped<Application.CustomFields.Printing.ICustomPrintTemplateStore, EfCustomPrintTemplateStore>();
        _ = services.AddScoped<IPlatformAdminDirectory, PlatformAdminDirectory>();
        _ = services.AddOpenBankingInfrastructure(configuration);
        _ = services.AddOptions<EcbExchangeRateOptions>().Bind(configuration.GetSection(EcbExchangeRateOptions.SectionName));
        _ = services.AddHttpClient<IExchangeRateProvider, EcbExchangeRateProvider>();
        _ = services.AddPrivacyGovernanceInfrastructure(configuration);
        _ = services.AddOptions<ReportLinkOptions>().Bind(configuration.GetSection(ReportLinkOptions.SectionName));
        _ = services.AddOptions<OcrExtractionOptions>().Bind(configuration.GetSection(OcrExtractionOptions.SectionName));
        _ = services.AddOptions<PagoPaEbillHubOptions>().Bind(configuration.GetSection(PagoPaEbillHubOptions.SectionName));
        _ = services.AddOptions<TelegramBotOptions>().Bind(configuration.GetSection(TelegramBotOptions.SectionName));
        _ = services.AddItalianVatInfrastructure();
        _ = services.AddSdiInfrastructure(configuration);
        _ = services.AddArubaInfrastructure(configuration);
        _ = services.AddCustomsInfrastructure(configuration);
        _ = services.AddAuditLedgerInfrastructure(configuration);
        _ = services.AddSwissEbillInfrastructure(configuration);
        _ = services.AddOpenApiInvoiceInfrastructure(configuration);
        _ = services.AddOmnichannelInfrastructure(configuration);
        _ = services.AddCommunicationInfrastructure(configuration);
        _ = services.AddCollaborationWorkspaceInfrastructure(configuration);
        _ = services.AddPagoPaInfrastructure(configuration);
        _ = services.AddDocumentTrustInfrastructure();
        _ = services.AddDigitalPreservationInfrastructure();

        // Authentication and security (slice A5): secrets are protected with Data Protection, the mail transport and the
        // breach lookup have documented do-nothing defaults.
        _ = services.AddDataProtection();
        services.TryAddSingleton<ISecretProtector, DataProtectionSecretProtector>();
        services.TryAddMailer<IAuthMailer, SmtpAuthMailer, LoggingAuthMailer>();
        services.TryAddScoped<IBreachedPasswordChecker, NullBreachedPasswordChecker>();
        _ = services.AddScoped<IAccountGateway, AccountGateway>();
        _ = services.AddScoped<Application.LocalizationAdmin.IUserLocaleWriter, UserLocaleWriter>();
        _ = services.AddScoped<Application.LocalizationAdmin.ITranslationDictionaryReader, EfTranslationDictionaryReader>();
        _ = services.AddScoped<IInvitationAccountGateway, InvitationAccountGateway>();
        services.TryAddSingleton<IPiiFieldReader, EmptyPiiFieldReader>();
        _ = services.AddScoped<ITwoFactorGateway, TwoFactorGateway>();
        _ = services.AddPasskeys(configuration);
        _ = services.AddSsoInfrastructure(configuration);
        _ = services.AddEcommerceInfrastructure(configuration);
        services.TryAddSingleton<IWebhookTransport, WebhookHttpTransport>();
        _ = services.AddScoped<Application.Platform.RecycleBin.IRecycleBinStore, EfRecycleBinStore>();
        _ = services.AddHttpClient(StripePaymentLinkGateway.ClientName, client => client.Timeout = TimeSpan.FromSeconds(20))
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false })
            .RemoveAllLoggers();
        _ = services.AddSingleton<IPaymentLinkGateway, StripePaymentLinkGateway>();
        _ = services.AddSupplierMasterInfrastructure(configuration);
        services.TryAddScoped<ICarrierGateway, DeferredCarrierGateway>();
        services.TryAddScoped<IVlmGateway, LoggingVlmGateway>();
        _ = services.AddOptions<SafetySheetStorageOptions>().Bind(configuration.GetSection(SafetySheetStorageOptions.SectionName));
        services.TryAddScoped<ISafetySheetFileStore, FileSystemSafetySheetFileStore>();
        _ = services.AddOptions<BulkStorageOptions>().Bind(configuration.GetSection(BulkStorageOptions.SectionName));
        services.TryAddScoped<IBulkFileStore, FileSystemBulkFileStore>();
        services.TryAddScoped<IBulkReferenceInspector, EfBulkReferenceInspector>();
        _ = services.AddOptions<HrDocumentStorageOptions>().Bind(configuration.GetSection(HrDocumentStorageOptions.SectionName));
        services.TryAddScoped<IHrDocumentFileStore, FileSystemHrDocumentFileStore>();
        _ = services.AddOptions<DmsVaultOptions>().Bind(configuration.GetSection(DmsVaultOptions.SectionName));
        services.TryAddScoped<IDmsVault, FileSystemDmsVault>();
        _ = services.AddOptions<ExpenseReceiptStorageOptions>().Bind(configuration.GetSection(ExpenseReceiptStorageOptions.SectionName));
        services.TryAddScoped<IExpenseReceiptStore, FileSystemExpenseReceiptStore>();
        _ = services.AddOptions<SignatureStorageOptions>().Bind(configuration.GetSection(SignatureStorageOptions.SectionName));
        services.TryAddScoped<ISignatureFileStore, FileSystemSignatureFileStore>();
        services.TryAddMailer<ISignatureNotifier, SmtpSignatureNotifier, LoggingSignatureNotifier>();
        _ = services.AddOptions<SignatureTrustListOptions>().Bind(configuration.GetSection(SignatureTrustListOptions.SectionName));
        _ = services.AddHttpClient<ITrustListFetcher, HttpTrustListFetcher>();
        _ = services.AddIntrastatTransmission(configuration);
        services.TryAddSingleton<ISignedDocumentInspector, SignedDocumentInspector>();
        services.TryAddScoped<IProjectEvmAlertNotifier, LoggingProjectEvmAlertNotifier>();
        services.TryAddSingleton<IPayslipPdfSplitter, PdfPigPayslipSplitter>();
        _ = services.AddOptions<PlmDocumentStorageOptions>().Bind(configuration.GetSection(PlmDocumentStorageOptions.SectionName));
        services.TryAddScoped<IPlmDocumentStore, FileSystemPlmDocumentStore>();
        _ = services.AddOptions<QualityEvidenceStorageOptions>().Bind(configuration.GetSection(QualityEvidenceStorageOptions.SectionName));
        services.TryAddScoped<IQualityEvidenceStore, FileSystemQualityEvidenceStore>();
        _ = services.AddOptions<TreasuryStorageOptions>().Bind(configuration.GetSection(TreasuryStorageOptions.SectionName));
        services.TryAddScoped<ITreasuryFileStore, FileSystemTreasuryFileStore>();
        services.TryAddScoped<Application.Common.Interfaces.ITabularPdfRenderer, SimpleTabularPdfRenderer>();
        services.TryAddMailer<ISddPreNotificationMailer, SmtpSddPreNotificationMailer, UnavailableSddPreNotificationMailer>();
        services.TryAddMailer<IDunningNoticeTransport, SmtpDunningNoticeTransport, LoggingDunningNoticeTransport>();
        services.TryAddScoped<IEnforcementSubmissionChannel, LoggingEnforcementSubmissionChannel>();
        services.TryAddMailer<ISafetySheetMailer, SmtpSafetySheetMailer, UnavailableSafetySheetMailer>();
        _ = services.AddOptions<RmaPhotoStorageOptions>().Bind(configuration.GetSection(RmaPhotoStorageOptions.SectionName));
        services.TryAddScoped<IRmaPhotoStore, FileSystemRmaPhotoStore>();
        _ = services.AddOptions<PortalAttachmentStorageOptions>().Bind(configuration.GetSection(PortalAttachmentStorageOptions.SectionName));
        services.TryAddScoped<IPortalAttachmentStore, FileSystemPortalAttachmentStore>();
        services.TryAddMailer<IPortalMailer, SmtpPortalMailer, LoggingPortalMailer>();
        services.TryAddMailer<ISupplierBankChangeNotifier, SmtpSupplierBankChangeNotifier, LoggingSupplierBankChangeNotifier>();
        services.TryAddMailer<IVendorRatingNotifier, SmtpVendorRatingNotifier, LoggingVendorRatingNotifier>();
        services.TryAddMailer<IOrderProposalNotifier, SmtpOrderProposalNotifier, LoggingOrderProposalNotifier>();
        services.TryAddMailer<IAsnNotifier, SmtpAsnNotifier, LoggingAsnNotifier>();
        services.TryAddMailer<IRtiStatementMailer, SmtpRtiStatementMailer, LoggingRtiStatementMailer>();
        services.TryAddMailer<IRequisitionApprovalMailer, SmtpRequisitionApprovalMailer, LoggingRequisitionApprovalMailer>();
        _ = services.AddOptions<SupplierOriginStorageOptions>().Bind(configuration.GetSection(SupplierOriginStorageOptions.SectionName));
        services.TryAddScoped<ISupplierOriginFileStore, FileSystemSupplierOriginFileStore>();
        services.TryAddScoped<Application.SupplierPortals.SelfBilling.ISelfBillingLock, EfSelfBillingLock>();
        services.TryAddScoped<Application.SupplierPortals.SelfBilling.ISelfBillingSalSource, UncertifiedSalSource>();
        _ = services.AddScoped<IMfaDirectory, MfaDirectory>();
        _ = services.AddScoped<IScimUserDirectory, ScimUserDirectory>();

        // Second factor challenge (slice A5c): in-memory single-node stores and do-nothing transports by default.
        _ = services.AddMemoryCache();
        services.TryAddSingleton<ITwoFactorChallengeStore, MemoryTwoFactorChallengeStore>();
        services.TryAddSingleton<IOneTimeCodeStore, MemoryOneTimeCodeStore>();
        services.TryAddScoped<ISmsSender, LoggingSmsSender>();
        services.TryAddScoped<IPushChallengeGateway, UnavailablePushChallengeGateway>();
        _ = services.AddScoped<IFactorAccountGateway, FactorAccountGateway>();

        // The model maps the Identity schema version 3 (passkeys); every host shares it.
        _ = services.Configure<IdentityOptions>(options => options.Stores.SchemaVersion = IdentitySchemaVersions.Version3);
        _ = services.AddOptions<PasswordHasherOptions>();
        services.TryAddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();

        _ = services.AddScoped<IDataSeeder, SystemRoleSeeder>();
        _ = services.AddScoped<IDataSeeder, ModulePermissionSeeder>();
        _ = services.AddScoped<IDataSeeder, TranslationSeeder>();
        _ = services.AddScoped<IDataSeeder, FiscalCalendarTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, FiscalYearBackfillSeeder>();
        _ = services.AddScoped<IDataSeeder, ChartAccountTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, AccountingTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, FiscalRuleSeeder>();
        _ = services.AddScoped<IDataSeeder, PortfolioStampRuleSeeder>();
        _ = services.AddScoped<IDataSeeder, EsterometroClassificationRuleSeeder>();
        _ = services.AddScoped<IDataSeeder, TaxEngineReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, MultiCountryTaxReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, AdrReferenceSeeder>();
        _ = services.AddOptions<PortfolioScanStorageOptions>().Bind(configuration.GetSection(PortfolioScanStorageOptions.SectionName));
        services.TryAddScoped<IPortfolioScanStore, FileSystemPortfolioScanStore>();
        _ = services.AddScoped<IDataSeeder, AcademyContentSeeder>();
        _ = services.AddScoped<IDataSeeder, AdventureParksWorkshopSeeder>();
        _ = services.AddScoped<IDataSeeder, AdventureParksWaiverSeeder>();
        _ = services.AddScoped<IDataSeeder, FiscalParameterSeeder>();
        _ = services.AddScoped<IDataSeeder, DunningInterestRateSeeder>();
        _ = services.AddScoped<IDataSeeder, DunningTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, NotificationTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, FxHedgingReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, FiscalDepreciationRateSeeder>();
        _ = services.AddScoped<IDataSeeder, ExpenseManagementReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, PayrollReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, BorderMunicipalitySeeder>();
        _ = services.AddScoped<IDataSeeder, CustomsOriginReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, CustomsMasterDataSeeder>();
        _ = services.AddScoped<IDataSeeder, ClmClauseTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, SwissVatTaxCodeSeeder>();
        _ = services.AddScoped<IDataSeeder, CostAllocationDriverSeeder>();
        _ = services.AddScoped<IDataSeeder, PrintBindingFieldSeeder>();
        _ = services.AddScoped<IDataSeeder, PrintSystemTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, CertifiedReplyTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, CustomPrintTemplateSeeder>();
        _ = services.AddScoped<IDataSeeder, GelatoReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, TaxPaymentReferenceSeeder>();
        _ = services.AddScoped<IDataSeeder, TransferPricingReferenceSeeder>();
        _ = services.AddOptions<TransferPricingStorageOptions>().Bind(configuration.GetSection(TransferPricingStorageOptions.SectionName));
        services.TryAddScoped<ITransferPricingFileStore, FileSystemTransferPricingFileStore>();
        _ = services.AddOptions<StatutoryStorageOptions>().Bind(configuration.GetSection(StatutoryStorageOptions.SectionName));
        services.TryAddScoped<IStatutoryFileStore, FileSystemStatutoryFileStore>();
        _ = services.AddOptions<ReportStorageOptions>().Bind(configuration.GetSection(ReportStorageOptions.SectionName));
        services.TryAddScoped<IReportFileStore, FileSystemReportFileStore>();
        _ = services.AddOptions<PlatformScaleOptions>().Bind(configuration.GetSection(PlatformScaleOptions.SectionName));
        _ = services.AddOptions<DataExportStorageOptions>().Bind(configuration.GetSection(DataExportStorageOptions.SectionName));
        services.TryAddScoped<IDataExportFileStore, FileSystemDataExportFileStore>();
        services.TryAddMailer<IReportDeliveryGateway, SmtpReportDeliveryGateway, UnavailableReportDeliveryGateway>();
        _ = services.AddOptions<PrintAssetStorageOptions>().Bind(configuration.GetSection(PrintAssetStorageOptions.SectionName));
        services.TryAddScoped<IPrintAssetStore, FileSystemPrintAssetStore>();
        _ = services.AddScoped<IDataSeeder, EventSchemaSeeder>();
        _ = services.AddScoped<IDataSeeder, DevelopmentDataSeeder>();
        _ = services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
        return services;
    }

    /// <summary>
    /// Adds the readiness check of the database (tag "ready").
    /// </summary>
    /// <param name="builder">The health checks builder.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IHealthChecksBuilder AddInfrastructureHealthChecks(this IHealthChecksBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.AddDbContextCheck<ApplicationDbContext>("database", tags: ["ready"]);
    }

    /// <summary>
    /// Prepares the database and runs the seeders in a dedicated scope.
    /// </summary>
    /// <param name="services">The root service provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the database is ready.</returns>
    public static Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);
        return InitializeDatabaseCoreAsync(services, cancellationToken);
    }

    private static async Task InitializeDatabaseCoreAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
            await initializer.InitializeAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private static void ConfigureDbContext(IServiceProvider provider, DbContextOptionsBuilder options, Action<DbContextOptionsBuilder>? overrideProvider)
    {
        if (overrideProvider is not null)
        {
            overrideProvider(options);
        }
        else
        {
            var persistence = provider.GetRequiredService<IOptions<PersistenceOptions>>().Value;
            _ = persistence.Provider == DatabaseProvider.PostgreSql
                ? options.UseNpgsql(persistence.ConnectionString, npgsql => npgsql.MigrationsAssembly(PostgreSqlMigrationsAssembly))
                : options.UseSqlite(persistence.ConnectionString, sqlite => sqlite.MigrationsAssembly(SqliteMigrationsAssembly));
        }

        _ = options
            .UseInvariantCaseTranslation()
            .AddInterceptors(
                // First, so that the rows it adds are checked and stamped like any other.
                provider.GetRequiredService<OutboxSaveChangesInterceptor>(),
                provider.GetRequiredService<UuidV7Interceptor>(),
                provider.GetRequiredService<TenantStampingInterceptor>(),
                provider.GetRequiredService<PosFiscalImmutabilityInterceptor>(),
                provider.GetRequiredService<AuditableEntityInterceptor>())
            .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));

        if (provider.GetService<QueryProfilingInterceptor>() is { } profiling)
        {
            _ = options.AddInterceptors(profiling);
        }

        // Added last so that new rows already carry their identifier and tenant; absent in compositions without the application layer.
        if (provider.GetService<IntercompanyDocumentSignals>() is { } signals)
        {
            _ = options.AddInterceptors(new IntercompanyDocumentSignalInterceptor(signals));
        }
    }
}
