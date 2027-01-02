// <copyright file="ApplicationDbContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.ResponsibilityCenters;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.BoundedContext;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.StatutoryFinancials;
using FatturaFacile.Domain.TransferPricing;
using FatturaFacile.Domain.Workflows;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// The EF Core context of the platform (SQLite for local development and tests, PostgreSQL in production). Entity
/// configurations are discovered from the assembly; tenant, company and soft-delete rules are applied as named query
/// filters ("Tenant", "Company", "SoftDelete") that can be bypassed one by one with "IgnoreQueryFilters".
/// </summary>
/// <param name="options">The context options.</param>
/// <param name="tenantProvider">The active tenant, read by the tenant query filter.</param>
/// <param name="companyBranchProvider">The company scope, read by the company query filter.</param>
public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ITenantProvider tenantProvider,
    ICompanyBranchProvider companyBranchProvider)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    /// <summary>
    /// Gets the tenants.
    /// </summary>
    public DbSet<Tenant> Tenants => Set<Tenant>();

    /// <summary>
    /// Gets the tenant memberships.
    /// </summary>
    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();

    /// <summary>
    /// Gets the requests of users to join a company, decided by the platform administrators.
    /// </summary>
    public DbSet<TenantAccessRequest> TenantAccessRequests => Set<TenantAccessRequest>();

    /// <summary>
    /// Gets the companies.
    /// </summary>
    public DbSet<Company> Companies => Set<Company>();

    /// <summary>Gets the sites of the companies.</summary>
    public DbSet<CompanySite> CompanySites => Set<CompanySite>();

    /// <summary>Gets the accesses of users to companies.</summary>
    public DbSet<CompanyMember> CompanyMembers => Set<CompanyMember>();

    /// <summary>Gets the intercompany accounts of the companies.</summary>
    public DbSet<CompanyAccountingSetting> CompanyAccountingSettings => Set<CompanyAccountingSetting>();

    /// <summary>Gets the intercompany operations of the corporate groups.</summary>
    public DbSet<CorporateIntercompanyTransaction> CorporateIntercompanyTransactions => Set<CorporateIntercompanyTransaction>();

    /// <summary>Gets the documents of the corporate intercompany operations.</summary>
    public DbSet<CorporateIntercompanyDocument> CorporateIntercompanyDocuments => Set<CorporateIntercompanyDocument>();

    /// <summary>Gets the document counters of the companies.</summary>
    public DbSet<CompanyDocumentSequence> CompanyDocumentSequences => Set<CompanyDocumentSequence>();

    /// <summary>Gets the consolidation runs of the corporate groups.</summary>
    public DbSet<CorporateConsolidationRun> CorporateConsolidationRuns => Set<CorporateConsolidationRun>();

    /// <summary>Gets the accounts of the corporate consolidation runs.</summary>
    public DbSet<CorporateConsolidationLine> CorporateConsolidationLines => Set<CorporateConsolidationLine>();

    /// <summary>Gets the eliminations of the corporate consolidation runs.</summary>
    public DbSet<CorporateConsolidationElimination> CorporateConsolidationEliminations => Set<CorporateConsolidationElimination>();

    /// <summary>
    /// Gets the branches.
    /// </summary>
    public DbSet<Branch> Branches => Set<Branch>();

    /// <summary>
    /// Gets the branch assignments.
    /// </summary>
    public DbSet<UserBranchAssignment> UserBranchAssignments => Set<UserBranchAssignment>();

    /// <summary>
    /// Gets the separate VAT activities of art. 36 DPR 633/72.
    /// </summary>
    public DbSet<SeparateVatActivityArt36> SeparateVatActivitiesArt36 => Set<SeparateVatActivityArt36>();

    /// <summary>
    /// Gets the sectional numbering sequences of the branches.
    /// </summary>
    public DbSet<SectionalDocumentSequence> SectionalDocumentSequences => Set<SectionalDocumentSequence>();

    /// <summary>
    /// Gets the geographic and regional price lists.
    /// </summary>
    public DbSet<GeographicRegionalPriceList> GeographicRegionalPriceLists => Set<GeographicRegionalPriceList>();

    /// <summary>
    /// Gets the item prices of the geographic price lists.
    /// </summary>
    public DbSet<GeographicPriceListItemOverride> GeographicPriceListItemOverrides => Set<GeographicPriceListItemOverride>();

    /// <summary>Gets the intercompany agreements of the transfer pricing module.</summary>
    public DbSet<TransferPricingAgreement> TransferPricingAgreements => Set<TransferPricingAgreement>();

    /// <summary>Gets the transfer pricing allocation runs.</summary>
    public DbSet<TransferPricingRun> TransferPricingRuns => Set<TransferPricingRun>();

    /// <summary>Gets the lines of the allocation runs.</summary>
    public DbSet<TransferPricingRunLine> TransferPricingRunLines => Set<TransferPricingRunLine>();

    /// <summary>Gets the invoices of the allocation runs.</summary>
    public DbSet<TransferPricingRunInvoice> TransferPricingRunInvoices => Set<TransferPricingRunInvoice>();

    /// <summary>Gets the benefit test dossiers.</summary>
    public DbSet<TransferPricingDossier> TransferPricingDossiers => Set<TransferPricingDossier>();

    /// <summary>Gets the responsibility centers.</summary>
    public DbSet<ResponsibilityCenter> ResponsibilityCenters => Set<ResponsibilityCenter>();

    /// <summary>Gets the internal transfers between responsibility centers.</summary>
    public DbSet<InternalTransfer> InternalTransfers => Set<InternalTransfer>();

    /// <summary>Gets the statutory financial statement dossiers.</summary>
    public DbSet<StatutoryDossier> StatutoryDossiers => Set<StatutoryDossier>();

    /// <summary>Gets the notes of the statutory dossiers.</summary>
    public DbSet<StatutoryNotes> StatutoryNotes => Set<StatutoryNotes>();

    /// <summary>Gets the saved analytics reports.</summary>
    public DbSet<ReportDefinition> AnalyticsReportDefinitions => Set<ReportDefinition>();

    /// <summary>Gets the designed analytics reports.</summary>
    public DbSet<DesignedReport> AnalyticsDesignedReports => Set<DesignedReport>();

    /// <summary>Gets the daily KPI snapshots.</summary>
    public DbSet<KpiSnapshot> AnalyticsKpiSnapshots => Set<KpiSnapshot>();

    /// <summary>Gets the analytics export schedules.</summary>
    public DbSet<ExportSchedule> AnalyticsExportSchedules => Set<ExportSchedule>();

    /// <summary>Gets the analytics export runs.</summary>
    public DbSet<ExportRun> AnalyticsExportRuns => Set<ExportRun>();

    /// <summary>Gets the documents of the statutory dossiers.</summary>
    public DbSet<StatutoryArtifact> StatutoryArtifacts => Set<StatutoryArtifact>();

    /// <summary>Gets the deposit packages of the statutory dossiers.</summary>
    public DbSet<StatutoryPackage> StatutoryPackages => Set<StatutoryPackage>();

    /// <summary>Gets the benchmark studies of the transfer pricing module.</summary>
    public DbSet<BenchmarkCorridor> BenchmarkCorridors => Set<BenchmarkCorridor>();

    /// <summary>Gets the consolidation perimeters.</summary>
    public DbSet<GroupPerimeter> GroupPerimeters => Set<GroupPerimeter>();

    /// <summary>Gets the nodes of the ownership trees.</summary>
    public DbSet<OwnershipNode> OwnershipNodes => Set<OwnershipNode>();

    /// <summary>Gets the exchange rates of the perimeters.</summary>
    public DbSet<PerimeterExchangeRate> PerimeterExchangeRates => Set<PerimeterExchangeRate>();

    /// <summary>Gets the audit trail of the perimeters.</summary>
    public DbSet<PerimeterAuditEvent> PerimeterAuditEvents => Set<PerimeterAuditEvent>();

    /// <summary>Gets the account mappings of the perimeters.</summary>
    public DbSet<PerimeterAccountMapping> PerimeterAccountMappings => Set<PerimeterAccountMapping>();

    /// <summary>Gets the reporting packages.</summary>
    public DbSet<ReportingPackage> ReportingPackages => Set<ReportingPackage>();

    /// <summary>Gets the rows of the reporting packages.</summary>
    public DbSet<ReportingPackageLine> ReportingPackageLines => Set<ReportingPackageLine>();

    /// <summary>Gets the translated balances of the runs.</summary>
    public DbSet<CurrencyTranslationRun> CurrencyTranslationRuns => Set<CurrencyTranslationRun>();

    /// <summary>Gets the consolidation journals.</summary>
    public DbSet<EliminationJournal> EliminationJournals => Set<EliminationJournal>();

    /// <summary>Gets the lines of the consolidation journals.</summary>
    public DbSet<EliminationJournalLine> EliminationJournalLines => Set<EliminationJournalLine>();

    /// <summary>Gets the goodwill schedules.</summary>
    public DbSet<GoodwillSchedule> GoodwillSchedules => Set<GoodwillSchedule>();

    /// <summary>Gets the lots with unrealized profit.</summary>
    public DbSet<InventoryProfitLot> InventoryProfitLots => Set<InventoryProfitLot>();

    /// <summary>
    /// Gets the internal transfer invoices between separate VAT activities.
    /// </summary>
    public DbSet<Art36InternalTransfer> Art36InternalTransfers => Set<Art36InternalTransfer>();

    /// <summary>
    /// Gets the RBAC roles.
    /// </summary>
    public DbSet<Role> TenantRoles => Set<Role>();

    /// <summary>
    /// Gets the role assignments.
    /// </summary>
    public DbSet<RoleAssignment> RoleAssignments => Set<RoleAssignment>();

    /// <summary>
    /// Gets the module permissions.
    /// </summary>
    public DbSet<ModulePermission> ModulePermissions => Set<ModulePermission>();

    /// <summary>
    /// Gets the translations.
    /// </summary>
    public DbSet<TranslationEntry> Translations => Set<TranslationEntry>();

    /// <summary>Gets the translations of master data records.</summary>
    public DbSet<RecordTranslation> RecordTranslations => Set<RecordTranslation>();

    /// <summary>Gets the in-app notifications.</summary>
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

    /// <summary>Gets the notification preferences of the users.</summary>
    public DbSet<UserNotificationPreference> UserNotificationPreferences => Set<UserNotificationPreference>();

    /// <summary>Gets the notification settings of the users.</summary>
    public DbSet<UserNotificationSetting> UserNotificationSettings => Set<UserNotificationSetting>();

    /// <summary>Gets the push devices.</summary>
    public DbSet<NotificationDevice> NotificationDevices => Set<NotificationDevice>();

    /// <summary>Gets the notification delivery register.</summary>
    public DbSet<NotificationDelivery> NotificationDeliveries => Set<NotificationDelivery>();

    /// <summary>Gets the notification e-mail templates.</summary>
    public DbSet<NotificationEmailTemplate> NotificationEmailTemplates => Set<NotificationEmailTemplate>();

    /// <summary>Gets the notification e-mail branding.</summary>
    public DbSet<NotificationBrandingSetting> NotificationBrandingSettings => Set<NotificationBrandingSetting>();

    /// <summary>Gets the notification alert rules.</summary>
    public DbSet<NotificationAlertRule> NotificationAlertRules => Set<NotificationAlertRule>();

    /// <summary>Gets the raised alert subjects.</summary>
    public DbSet<NotificationAlertHit> NotificationAlertHits => Set<NotificationAlertHit>();

    /// <summary>
    /// Gets the outbound notification webhooks.
    /// </summary>
    public DbSet<NotificationWebhook> NotificationWebhooks => Set<NotificationWebhook>();

    /// <summary>Gets the applications of the terminology presets.</summary>
    public DbSet<AppliedTerminologyPreset> AppliedTerminologyPresets => Set<AppliedTerminologyPreset>();

    /// <summary>Gets the delta manifests of the translation bundles.</summary>
    public DbSet<TranslationBundleManifest> TranslationBundleManifests => Set<TranslationBundleManifest>();

    /// <summary>
    /// Gets the idempotency records.
    /// </summary>
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    /// <summary>
    /// Gets the alerts.
    /// </summary>
    public DbSet<Alert> Alerts => Set<Alert>();

    /// <summary>
    /// Gets the document templates (branding of the PDF documents of a tenant).
    /// </summary>
    public DbSet<DocumentTemplate> DocumentTemplates => Set<DocumentTemplate>();

    /// <summary>
    /// Gets the exchange rates.
    /// </summary>
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();

    /// <summary>
    /// Gets the product brands.
    /// </summary>
    public DbSet<ProductBrand> ProductBrands => Set<ProductBrand>();

    /// <summary>
    /// Gets the product categories.
    /// </summary>
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

    /// <summary>
    /// Gets the catalogue products and their variants.
    /// </summary>
    public DbSet<CatalogProduct> CatalogProducts => Set<CatalogProduct>();

    /// <summary>
    /// Gets the units of measure.
    /// </summary>
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();

    /// <summary>
    /// Gets the payment terms.
    /// </summary>
    public DbSet<PaymentTerm> PaymentTerms => Set<PaymentTerm>();

    /// <summary>
    /// Gets the payment term installments.
    /// </summary>
    public DbSet<PaymentTermInstallment> PaymentTermInstallments => Set<PaymentTermInstallment>();

    /// <summary>
    /// Gets the price lists.
    /// </summary>
    public DbSet<PriceList> PriceLists => Set<PriceList>();

    /// <summary>
    /// Gets the price list items.
    /// </summary>
    public DbSet<PriceListItem> PriceListItems => Set<PriceListItem>();

    /// <summary>
    /// Gets the customs tariff codes.
    /// </summary>
    public DbSet<CustomsTaricCode> CustomsTaricCodes => Set<CustomsTaricCode>();

    /// <summary>
    /// Gets the free trade agreements.
    /// </summary>
    public DbSet<FreeTradeAgreement> FreeTradeAgreements => Set<FreeTradeAgreement>();

    /// <summary>
    /// Gets the contacts (customers, suppliers and leads).
    /// </summary>
    public DbSet<Contact> Contacts => Set<Contact>();

    /// <summary>
    /// Gets the contact addresses.
    /// </summary>
    public DbSet<ContactAddress> ContactAddresses => Set<ContactAddress>();

    /// <summary>
    /// Gets the contact persons.
    /// </summary>
    public DbSet<ContactPerson> ContactPersons => Set<ContactPerson>();

    /// <summary>
    /// Gets the customer portal settings.
    /// </summary>
    public DbSet<PortalSetting> PortalSettings => Set<PortalSetting>();

    /// <summary>
    /// Gets the customer portal access tokens.
    /// </summary>
    public DbSet<PortalAccessToken> PortalAccessTokens => Set<PortalAccessToken>();

    /// <summary>
    /// Gets the customer portal activity logs.
    /// </summary>
    public DbSet<PortalActivityLog> PortalActivityLogs => Set<PortalActivityLog>();

    /// <summary>
    /// Gets the customer portal appointments.
    /// </summary>
    public DbSet<PortalAppointment> PortalAppointments => Set<PortalAppointment>();

    /// <summary>
    /// Gets the customer portal attachments.
    /// </summary>
    public DbSet<PortalAttachment> PortalAttachments => Set<PortalAttachment>();

    /// <summary>
    /// Gets the customer portal support tickets.
    /// </summary>
    public DbSet<PortalTicket> PortalTickets => Set<PortalTicket>();

    /// <summary>
    /// Gets the customer portal support ticket messages.
    /// </summary>
    public DbSet<PortalTicketMessage> PortalTicketMessages => Set<PortalTicketMessage>();

    /// <summary>
    /// Gets the customer portal service reports.
    /// </summary>
    public DbSet<PortalServiceReport> PortalServiceReports => Set<PortalServiceReport>();

    /// <summary>
    /// Gets the customer portal service report lines.
    /// </summary>
    public DbSet<PortalServiceReportLine> PortalServiceReportLines => Set<PortalServiceReportLine>();

    /// <summary>
    /// Gets the customer portal payment links.
    /// </summary>
    public DbSet<PortalPaymentLink> PortalPaymentLinks => Set<PortalPaymentLink>();

    /// <summary>
    /// Gets the quotes.
    /// </summary>
    public DbSet<Quote> Quotes => Set<Quote>();

    /// <summary>
    /// Gets the quote lines.
    /// </summary>
    public DbSet<QuoteItem> QuoteItems => Set<QuoteItem>();

    /// <summary>
    /// Gets the sales orders.
    /// </summary>
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();

    /// <summary>
    /// Gets the sales order lines.
    /// </summary>
    public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();

    /// <summary>
    /// Gets the sales delivery notes.
    /// </summary>
    public DbSet<DeliveryNote> DeliveryNotes => Set<DeliveryNote>();

    /// <summary>
    /// Gets the sales delivery note lines.
    /// </summary>
    public DbSet<DeliveryNoteItem> DeliveryNoteItems => Set<DeliveryNoteItem>();

    /// <summary>
    /// Gets the sales invoices, credit notes and proformas.
    /// </summary>
    public DbSet<Invoice> Invoices => Set<Invoice>();

    /// <summary>
    /// Gets the payment reminders of the sales invoices.
    /// </summary>
    public DbSet<PaymentReminder> PaymentReminders => Set<PaymentReminder>();

    /// <summary>
    /// Gets the sales invoice lines.
    /// </summary>
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    /// <summary>
    /// Gets the payments collected against sales invoices.
    /// </summary>
    public DbSet<InvoicePayment> InvoicePayments => Set<InvoicePayment>();

    /// <summary>
    /// Gets the applications of credit notes to invoices.
    /// </summary>
    public DbSet<InvoiceCreditApplication> InvoiceCreditApplications => Set<InvoiceCreditApplication>();

    /// <summary>
    /// Gets the approval tiers of the quotes.
    /// </summary>
    public DbSet<QuoteApprovalTier> QuoteApprovalTiers => Set<QuoteApprovalTier>();

    /// <summary>
    /// Gets the approval requests of the quotes.
    /// </summary>
    public DbSet<QuoteApprovalRequest> QuoteApprovalRequests => Set<QuoteApprovalRequest>();

    /// <summary>
    /// Gets the signature links of the quotes.
    /// </summary>
    public DbSet<QuoteSignatureRequest> QuoteSignatureRequests => Set<QuoteSignatureRequest>();

    /// <summary>
    /// Gets the discount policies.
    /// </summary>
    public DbSet<DiscountPolicy> DiscountPolicies => Set<DiscountPolicy>();

    /// <summary>
    /// Gets the discount policy rules.
    /// </summary>
    public DbSet<DiscountPolicyRule> DiscountPolicyRules => Set<DiscountPolicyRule>();

    /// <summary>
    /// Gets the declarations of intent.
    /// </summary>
    public DbSet<DeclarationOfIntent> DeclarationsOfIntent => Set<DeclarationOfIntent>();

    /// <summary>
    /// Gets the sales representatives.
    /// </summary>
    public DbSet<SalesRepresentative> SalesRepresentatives => Set<SalesRepresentative>();

    /// <summary>
    /// Gets the customer dossier records of the sales bounded context.
    /// </summary>
    public DbSet<SbcCustomerDossier> SbcCustomerDossiers => Set<SbcCustomerDossier>();

    /// <summary>
    /// Gets the omnichannel lead records of the sales bounded context.
    /// </summary>
    public DbSet<SbcOmnichannelLead> SbcOmnichannelLeads => Set<SbcOmnichannelLead>();

    /// <summary>
    /// Gets the opportunity forecast records of the sales bounded context.
    /// </summary>
    public DbSet<SbcOpportunityForecast> SbcOpportunityForecasts => Set<SbcOpportunityForecast>();

    /// <summary>
    /// Gets the technical CPQ configuration records of the sales bounded context.
    /// </summary>
    public DbSet<SbcCpqConfiguration> SbcCpqConfigurations => Set<SbcCpqConfiguration>();

    /// <summary>
    /// Gets the CPQ quote records of the sales bounded context.
    /// </summary>
    public DbSet<SbcCpqQuote> SbcCpqQuotes => Set<SbcCpqQuote>();

    /// <summary>
    /// Gets the framework or sales order records of the sales bounded context.
    /// </summary>
    public DbSet<SbcFrameworkOrder> SbcFrameworkOrders => Set<SbcFrameworkOrder>();

    /// <summary>
    /// Gets the pricing guardrail records of the sales bounded context.
    /// </summary>
    public DbSet<SbcPricingGuardrail> SbcPricingGuardrails => Set<SbcPricingGuardrail>();

    /// <summary>
    /// Gets the recurring subscription records of the sales bounded context.
    /// </summary>
    public DbSet<SbcRecurringSubscription> SbcRecurringSubscriptions => Set<SbcRecurringSubscription>();

    /// <summary>
    /// Gets the DDT, invoice or credit note records of the sales bounded context.
    /// </summary>
    public DbSet<SbcDdtInvoice> SbcDdtInvoices => Set<SbcDdtInvoice>();

    /// <summary>
    /// Gets the agent commission statement records of the sales bounded context.
    /// </summary>
    public DbSet<SbcCommissionStatement> SbcCommissionStatements => Set<SbcCommissionStatement>();

    /// <summary>
    /// Gets the portal transaction records of the sales bounded context.
    /// </summary>
    public DbSet<SbcPortalTransaction> SbcPortalTransactions => Set<SbcPortalTransaction>();

    /// <summary>
    /// Gets the marketing campaign records of the sales bounded context.
    /// </summary>
    public DbSet<SbcMarketingCampaign> SbcMarketingCampaigns => Set<SbcMarketingCampaign>();

    /// <summary>
    /// Gets the public or private tender records of the sales bounded context.
    /// </summary>
    public DbSet<SbcPublicPrivateTender> SbcPublicPrivateTenders => Set<SbcPublicPrivateTender>();

    /// <summary>
    /// Gets the GDO rebate agreement records of the sales bounded context.
    /// </summary>
    public DbSet<SbcGdoRebateAgreement> SbcGdoRebateAgreements => Set<SbcGdoRebateAgreement>();

    /// <summary>
    /// Gets the reverse logistics return records of the sales bounded context.
    /// </summary>
    public DbSet<SbcReverseLogisticsReturn> SbcReverseLogisticsReturns => Set<SbcReverseLogisticsReturn>();

    /// <summary>
    /// Gets the van selling route records of the sales bounded context.
    /// </summary>
    public DbSet<SbcVanSellingRoute> SbcVanSellingRoutes => Set<SbcVanSellingRoute>();

    /// <summary>
    /// Gets the franchising affiliate records of the sales bounded context.
    /// </summary>
    public DbSet<SbcFranchisingAffiliate> SbcFranchisingAffiliates => Set<SbcFranchisingAffiliate>();

    /// <summary>
    /// Gets the post-delivery survey records of the sales bounded context.
    /// </summary>
    public DbSet<SbcPostDeliverySurvey> SbcPostDeliverySurveies => Set<SbcPostDeliverySurvey>();

    /// <summary>
    /// Gets the corporate welfare convention records of the sales bounded context.
    /// </summary>
    public DbSet<SbcCorporateWelfareConvention> SbcCorporateWelfareConventions => Set<SbcCorporateWelfareConvention>();

    /// <summary>
    /// Gets the sales teams.
    /// </summary>
    public DbSet<SalesTeam> SalesTeams => Set<SalesTeam>();

    /// <summary>
    /// Gets the sales targets.
    /// </summary>
    public DbSet<SalesTarget> SalesTargets => Set<SalesTarget>();

    /// <summary>
    /// Gets the sales commissions.
    /// </summary>
    public DbSet<SalesCommission> SalesCommissions => Set<SalesCommission>();

    /// <summary>
    /// Gets the commission statements.
    /// </summary>
    public DbSet<SalesCommissionStatement> SalesCommissionStatements => Set<SalesCommissionStatement>();

    /// <summary>
    /// Gets the commission settings.
    /// </summary>
    public DbSet<SalesCommissionSetting> SalesCommissionSettings => Set<SalesCommissionSetting>();

    /// <summary>
    /// Gets the blanket agreements.
    /// </summary>
    public DbSet<BlanketAgreement> BlanketAgreements => Set<BlanketAgreement>();

    /// <summary>
    /// Gets the lines of the blanket agreements.
    /// </summary>
    public DbSet<BlanketAgreementLine> BlanketAgreementLines => Set<BlanketAgreementLine>();

    /// <summary>
    /// Gets the credit profiles of the customers.
    /// </summary>
    public DbSet<CustomerCreditProfile> CustomerCreditProfiles => Set<CustomerCreditProfile>();

    /// <summary>
    /// Gets the credit limits of the customers.
    /// </summary>
    public DbSet<CreditLimit> CreditLimits => Set<CreditLimit>();

    /// <summary>
    /// Gets the credit overrides of the customers.
    /// </summary>
    public DbSet<CustomerCreditOverride> CustomerCreditOverrides => Set<CustomerCreditOverride>();

    /// <summary>
    /// Gets the holds on sales orders.
    /// </summary>
    public DbSet<SalesOrderHold> SalesOrderHolds => Set<SalesOrderHold>();

    /// <summary>
    /// Gets the entries of the customer sub-ledger.
    /// </summary>
    public DbSet<CustomerLedgerEntry> CustomerLedgerEntries => Set<CustomerLedgerEntry>();

    /// <summary>
    /// Gets the open items of the receivables.
    /// </summary>
    public DbSet<ReceivableOpenItem> ReceivableItems => Set<ReceivableOpenItem>();

    /// <summary>
    /// Gets the open items of the supplier ledger.
    /// </summary>
    public DbSet<PayableOpenItem> PayableOpenItems => Set<PayableOpenItem>();

    /// <summary>
    /// Gets the audit history of the supplier open items.
    /// </summary>
    public DbSet<PayableOpenItemEvent> PayableOpenItemEvents => Set<PayableOpenItemEvent>();

    /// <summary>
    /// Gets the payment runs (batches) of the supplier ledger.
    /// </summary>
    public DbSet<PayablePaymentRun> PayablePaymentRuns => Set<PayablePaymentRun>();

    /// <summary>
    /// Gets the rows of the payment runs.
    /// </summary>
    public DbSet<PayablePaymentRunItem> PayablePaymentRunItems => Set<PayablePaymentRunItem>();

    /// <summary>
    /// Gets the bank transfers of the payment runs.
    /// </summary>
    public DbSet<PayablePaymentRunTransfer> PayablePaymentRunTransfers => Set<PayablePaymentRunTransfer>();

    /// <summary>
    /// Gets the credit note offsets of the payment runs.
    /// </summary>
    public DbSet<PayablePaymentRunOffset> PayablePaymentRunOffsets => Set<PayablePaymentRunOffset>();

    /// <summary>
    /// Gets the cash-discount agreements with the suppliers.
    /// </summary>
    public DbSet<PayableSupplierTerm> PayableSupplierTerms => Set<PayableSupplierTerm>();

    /// <summary>
    /// Gets the allocations that settle the open items.
    /// </summary>
    public DbSet<ReceivableSettlement> ReceivableAllocations => Set<ReceivableSettlement>();

    /// <summary>
    /// Gets the requests to e-mail an account statement.
    /// </summary>
    public DbSet<CustomerStatementDispatch> CustomerStatementDispatches => Set<CustomerStatementDispatch>();

    /// <summary>
    /// Gets the bad debt provision adjustments that were booked.
    /// </summary>
    public DbSet<ReceivableProvisionPosting> ReceivableProvisionPostings => Set<ReceivableProvisionPosting>();

    /// <summary>
    /// Gets the provision rates by aging bucket.
    /// </summary>
    public DbSet<ReceivableProvisionRate> ReceivableProvisionRates => Set<ReceivableProvisionRate>();

    /// <summary>
    /// Gets the billing plans.
    /// </summary>
    public DbSet<BillingSchedule> BillingSchedules => Set<BillingSchedule>();

    /// <summary>
    /// Gets the items of the billing plans.
    /// </summary>
    public DbSet<BillingScheduleItem> BillingScheduleItems => Set<BillingScheduleItem>();

    /// <summary>
    /// Gets the payment schedule installments of the invoices.
    /// </summary>
    public DbSet<InvoiceInstallment> InvoiceInstallments => Set<InvoiceInstallment>();

    /// <summary>
    /// Gets the sales returns.
    /// </summary>
    public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();

    /// <summary>
    /// Gets the sales return lines.
    /// </summary>
    public DbSet<SalesReturnItem> SalesReturnItems => Set<SalesReturnItem>();

    /// <summary>
    /// Gets the bank statement imports.
    /// </summary>
    public DbSet<PaymentImport> PaymentImports => Set<PaymentImport>();

    /// <summary>
    /// Gets the bank statement credits.
    /// </summary>
    public DbSet<PaymentImportLine> PaymentImportLines => Set<PaymentImportLine>();

    /// <summary>
    /// Gets the document numbering series.
    /// </summary>
    public DbSet<DocumentSequence> DocumentSequences => Set<DocumentSequence>();

    /// <summary>
    /// Gets the audit timeline of the sales documents.
    /// </summary>
    public DbSet<DocumentEvent> DocumentEvents => Set<DocumentEvent>();

    /// <summary>
    /// Gets the purchase orders.
    /// </summary>
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    /// <summary>
    /// Gets the purchase order lines.
    /// </summary>
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();

    /// <summary>
    /// Gets the goods receipts.
    /// </summary>
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();

    /// <summary>
    /// Gets the goods receipt lines.
    /// </summary>
    public DbSet<GoodsReceiptItem> GoodsReceiptItems => Set<GoodsReceiptItem>();

    /// <summary>
    /// Gets the internal purchase requests.
    /// </summary>
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();

    /// <summary>
    /// Gets the warehouses.
    /// </summary>
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    /// <summary>
    /// Gets the stock ledger movements.
    /// </summary>
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    /// <summary>
    /// Gets the stock item categories.
    /// </summary>
    public DbSet<StockItemCategory> StockItemCategories => Set<StockItemCategory>();

    /// <summary>
    /// Gets the stock items.
    /// </summary>
    public DbSet<StockItem> StockItems => Set<StockItem>();

    /// <summary>
    /// Gets the stock lots.
    /// </summary>
    public DbSet<StockLot> StockLots => Set<StockLot>();

    /// <summary>
    /// Gets the genealogy links between lots.
    /// </summary>
    public DbSet<StockLotLink> StockLotLinks => Set<StockLotLink>();

    /// <summary>
    /// Gets the stock serial numbers.
    /// </summary>
    public DbSet<StockSerialNumber> StockSerialNumbers => Set<StockSerialNumber>();

    /// <summary>
    /// Gets the warehouse zones.
    /// </summary>
    public DbSet<WarehouseZone> WarehouseZones => Set<WarehouseZone>();

    /// <summary>
    /// Gets the warehouse aisles.
    /// </summary>
    public DbSet<WarehouseAisle> WarehouseAisles => Set<WarehouseAisle>();

    /// <summary>
    /// Gets the warehouse racks.
    /// </summary>
    public DbSet<WarehouseRack> WarehouseRacks => Set<WarehouseRack>();

    /// <summary>
    /// Gets the warehouse bins.
    /// </summary>
    public DbSet<WarehouseBin> WarehouseBins => Set<WarehouseBin>();

    /// <summary>
    /// Gets the stock quants.
    /// </summary>
    public DbSet<StockQuant> StockQuants => Set<StockQuant>();

    /// <summary>
    /// Gets the inventory adjustments.
    /// </summary>
    public DbSet<InventoryAdjustment> InventoryAdjustments => Set<InventoryAdjustment>();

    /// <summary>
    /// Gets the lines of the inventory adjustments.
    /// </summary>
    public DbSet<InventoryAdjustmentLine> InventoryAdjustmentLines => Set<InventoryAdjustmentLine>();

    /// <summary>
    /// Gets the ABC classification runs.
    /// </summary>
    public DbSet<InventoryAbcRun> InventoryAbcRuns => Set<InventoryAbcRun>();

    /// <summary>
    /// Gets the ranked items of the ABC classification runs.
    /// </summary>
    public DbSet<InventoryAbcRunItem> InventoryAbcRunItems => Set<InventoryAbcRunItem>();

    /// <summary>
    /// Gets the manual ABC class decisions.
    /// </summary>
    public DbSet<InventoryAbcOverride> InventoryAbcOverrides => Set<InventoryAbcOverride>();

    /// <summary>
    /// Gets the counting policies.
    /// </summary>
    public DbSet<InventoryCountPolicy> InventoryCountPolicies => Set<InventoryCountPolicy>();

    /// <summary>
    /// Gets the stored exports of the inventory book.
    /// </summary>
    public DbSet<InventoryBookExport> InventoryBookExports => Set<InventoryBookExport>();

    /// <summary>
    /// Gets the monthly inventory closings.
    /// </summary>
    public DbSet<InventoryPeriodClosing> InventoryPeriodClosings => Set<InventoryPeriodClosing>();

    /// <summary>
    /// Gets the valuation lines of the inventory closings.
    /// </summary>
    public DbSet<InventoryPeriodClosingLine> InventoryPeriodClosingLines => Set<InventoryPeriodClosingLine>();

    /// <summary>
    /// Gets the pick lists.
    /// </summary>
    public DbSet<StockPickList> StockPickLists => Set<StockPickList>();

    /// <summary>
    /// Gets the stops of the pick lists.
    /// </summary>
    public DbSet<StockPickLine> StockPickLines => Set<StockPickLine>();

    /// <summary>
    /// Gets the putaway rules.
    /// </summary>
    public DbSet<PutawayRule> PutawayRules => Set<PutawayRule>();

    /// <summary>
    /// Gets the movement requests of customers.
    /// </summary>
    public DbSet<PortalMovementRequest> PortalMovementRequests => Set<PortalMovementRequest>();

    /// <summary>
    /// Gets the stock reservations.
    /// </summary>
    public DbSet<StockReservation> StockReservations => Set<StockReservation>();

    /// <summary>
    /// Gets the stock records a reservation holds.
    /// </summary>
    public DbSet<StockReservationLine> StockReservationLines => Set<StockReservationLine>();

    /// <summary>
    /// Gets the runs that reserved stock for sales orders.
    /// </summary>
    public DbSet<SalesOrderAutoReservation> SalesOrderAutoReservations => Set<SalesOrderAutoReservation>();

    /// <summary>
    /// Gets the min/max reorder rules.
    /// </summary>
    public DbSet<StockReorderRule> StockReorderRules => Set<StockReorderRule>();

    /// <summary>
    /// Gets the customer and sales channel shelf-life rules.
    /// </summary>
    public DbSet<CustomerShelfLifeRule> CustomerShelfLifeRules => Set<CustomerShelfLifeRule>();

    /// <summary>
    /// Gets the audit log of the FEFO and shelf-life overrides.
    /// </summary>
    public DbSet<AllocationOverrideLog> AllocationOverrideLogs => Set<AllocationOverrideLog>();

    /// <summary>
    /// Gets the shipments booked with the carriers.
    /// </summary>
    public DbSet<Shipment> Shipments => Set<Shipment>();

    /// <summary>
    /// Gets the tracking events of the shipments.
    /// </summary>
    public DbSet<ShipmentTrackingEvent> ShipmentTrackingEvents => Set<ShipmentTrackingEvent>();

    /// <summary>
    /// Gets the scans of the handheld barcode terminals.
    /// </summary>
    public DbSet<StockTerminalScan> StockTerminalScans => Set<StockTerminalScan>();

    /// <summary>
    /// Gets the transfer orders between warehouses.
    /// </summary>
    public DbSet<TransferOrder> TransferOrders => Set<TransferOrder>();

    /// <summary>
    /// Gets the lines of the transfer orders.
    /// </summary>
    public DbSet<TransferOrderLine> TransferOrderLines => Set<TransferOrderLine>();

    /// <summary>
    /// Gets the lots shipped for the lines of the transfer orders.
    /// </summary>
    public DbSet<TransferOrderLineLot> TransferOrderLineLots => Set<TransferOrderLineLot>();

    /// <summary>
    /// Gets the discrepancies found when the transfer orders were received.
    /// </summary>
    public DbSet<TransferDiscrepancy> TransferDiscrepancies => Set<TransferDiscrepancy>();

    /// <summary>
    /// Gets the daily valuation snapshots of the items per warehouse.
    /// </summary>
    public DbSet<StockValuationSnapshot> StockValuationSnapshots => Set<StockValuationSnapshot>();

    /// <summary>
    /// Gets the safety data sheets.
    /// </summary>
    public DbSet<SafetyDataSheet> SafetyDataSheets => Set<SafetyDataSheet>();

    /// <summary>
    /// Gets the revisions of the safety data sheets.
    /// </summary>
    public DbSet<SafetyDataSheetVersion> SafetyDataSheetVersions => Set<SafetyDataSheetVersion>();

    /// <summary>
    /// Gets the records of the safety data sheet revisions sent with the delivery notes.
    /// </summary>
    public DbSet<SafetyDataSheetDelivery> SafetyDataSheetDeliveries => Set<SafetyDataSheetDelivery>();

    /// <summary>
    /// Gets the repair orders.
    /// </summary>
    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();

    /// <summary>
    /// Gets the spare parts used on repairs.
    /// </summary>
    public DbSet<RepairOrderLine> RepairOrderLines => Set<RepairOrderLine>();

    /// <summary>
    /// Gets the shipping carriers.
    /// </summary>
    public DbSet<ShippingCarrier> ShippingCarriers => Set<ShippingCarrier>();

    /// <summary>
    /// Gets the inventory count sessions.
    /// </summary>
    public DbSet<InventoryCountSession> InventoryCountSessions => Set<InventoryCountSession>();

    /// <summary>
    /// Gets the lines of the inventory count sessions.
    /// </summary>
    public DbSet<InventoryCountLine> InventoryCountLines => Set<InventoryCountLine>();

    /// <summary>
    /// Gets the audit trail of the inventory count sessions.
    /// </summary>
    public DbSet<InventoryCountEvent> InventoryCountEvents => Set<InventoryCountEvent>();

    /// <summary>
    /// Gets the counts recorded on the lines of the inventory count sessions.
    /// </summary>
    public DbSet<InventoryCountEntry> InventoryCountEntries => Set<InventoryCountEntry>();

    /// <summary>
    /// Gets the approval levels of the differences of the inventory count sessions.
    /// </summary>
    public DbSet<InventoryCountApproval> InventoryCountApprovals => Set<InventoryCountApproval>();

    /// <summary>
    /// Gets the cycle count plans.
    /// </summary>
    public DbSet<CycleCountPlan> CycleCountPlans => Set<CycleCountPlan>();

    /// <summary>
    /// Gets the supplier cost rules.
    /// </summary>
    public DbSet<SupplierCostRule> SupplierCostRules => Set<SupplierCostRule>();

    /// <summary>
    /// Gets the personal data breach incidents.
    /// </summary>
    public DbSet<Domain.Privacy.DataBreachIncident> DataBreachIncidents => Set<Domain.Privacy.DataBreachIncident>();

    /// <summary>
    /// Gets the data subject access requests.
    /// </summary>
    public DbSet<Domain.Privacy.DsarRequest> DsarRequests => Set<Domain.Privacy.DsarRequest>();

    /// <summary>
    /// Gets the entries of the consent ledger.
    /// </summary>
    public DbSet<Domain.Privacy.ConsentLedgerEntry> ConsentLedgerEntries => Set<Domain.Privacy.ConsentLedgerEntry>();

    /// <summary>
    /// Gets the data retention rules.
    /// </summary>
    public DbSet<Domain.Privacy.DataRetentionRule> DataRetentionRules => Set<Domain.Privacy.DataRetentionRule>();

    /// <summary>
    /// Gets the logs of the retention purge runs.
    /// </summary>
    public DbSet<Domain.Privacy.RetentionRunLog> RetentionRunLogs => Set<Domain.Privacy.RetentionRunLog>();

    /// <summary>
    /// Gets the records of processing activities.
    /// </summary>
    public DbSet<Domain.Privacy.RopaRecord> RopaRecords => Set<Domain.Privacy.RopaRecord>();

    /// <summary>
    /// Gets the documents received from suppliers.
    /// </summary>
    public DbSet<PassiveInvoice> PassiveInvoices => Set<PassiveInvoice>();

    /// <summary>
    /// Gets the lines of the received documents.
    /// </summary>
    public DbSet<PassiveInvoiceLine> PassiveInvoiceLines => Set<PassiveInvoiceLine>();

    /// <summary>
    /// Gets the withholding taxes of the received documents.
    /// </summary>
    public DbSet<PassiveInvoiceWithholding> PassiveInvoiceWithholdings => Set<PassiveInvoiceWithholding>();

    /// <summary>
    /// Gets the payments made to suppliers.
    /// </summary>
    public DbSet<SupplierPayment> SupplierPayments => Set<SupplierPayment>();

    /// <summary>
    /// Gets the fiscal retail commercial documents.
    /// </summary>
    public DbSet<CommercialDocument> CommercialDocuments => Set<CommercialDocument>();

    /// <summary>Gets the lines of the commercial documents.</summary>
    public DbSet<CommercialDocumentLine> CommercialDocumentLines => Set<CommercialDocumentLine>();

    /// <summary>Gets the POS promotions.</summary>
    public DbSet<Domain.FiscalRetail.RetailPromotion> RetailPromotions => Set<Domain.FiscalRetail.RetailPromotion>();

    /// <summary>Gets the stock holds of the channels.</summary>
    public DbSet<Domain.FiscalRetail.RetailStockReservation> RetailStockReservations => Set<Domain.FiscalRetail.RetailStockReservation>();

    /// <summary>Gets the channel events.</summary>
    public DbSet<Domain.FiscalRetail.RetailChannelEvent> RetailChannelEvents => Set<Domain.FiscalRetail.RetailChannelEvent>();

    /// <summary>Gets the returns of till sales.</summary>
    public DbSet<Domain.FiscalRetail.RetailReturn> RetailReturns => Set<Domain.FiscalRetail.RetailReturn>();

    /// <summary>Gets the offline sales waiting for a manager.</summary>
    public DbSet<Domain.FiscalRetail.RetailSyncConflict> RetailSyncConflicts => Set<Domain.FiscalRetail.RetailSyncConflict>();

    /// <summary>Gets the promotions applied to till sales.</summary>
    public DbSet<Domain.FiscalRetail.RetailSalePromotion> RetailSalePromotions => Set<Domain.FiscalRetail.RetailSalePromotion>();

    /// <summary>Gets the returned lines.</summary>
    public DbSet<Domain.FiscalRetail.RetailReturnLine> RetailReturnLines => Set<Domain.FiscalRetail.RetailReturnLine>();

    /// <summary>Gets the gift cards.</summary>
    public DbSet<Domain.FiscalRetail.RetailGiftCard> RetailGiftCards => Set<Domain.FiscalRetail.RetailGiftCard>();

    /// <summary>Gets the movements of the gift cards.</summary>
    public DbSet<Domain.FiscalRetail.RetailGiftCardTransaction> RetailGiftCardTransactions => Set<Domain.FiscalRetail.RetailGiftCardTransaction>();

    /// <summary>
    /// Gets the password reset tokens.
    /// </summary>
    public DbSet<Domain.Iam.PasswordResetToken> PasswordResetTokens => Set<Domain.Iam.PasswordResetToken>();

    /// <summary>
    /// Gets the e-mail verification tokens.
    /// </summary>
    public DbSet<Domain.Iam.EmailVerificationToken> EmailVerificationTokens => Set<Domain.Iam.EmailVerificationToken>();

    /// <summary>
    /// Gets the password history entries.
    /// </summary>
    public DbSet<Domain.Iam.PasswordHistoryEntry> PasswordHistoryEntries => Set<Domain.Iam.PasswordHistoryEntry>();

    /// <summary>
    /// Gets the trusted devices.
    /// </summary>
    public DbSet<Domain.Iam.TrustedDevice> TrustedDevices => Set<Domain.Iam.TrustedDevice>();

    /// <summary>
    /// Gets the WebAuthn credentials (passkeys).
    /// </summary>
    public DbSet<Domain.Iam.WebAuthnCredential> WebAuthnCredentials => Set<Domain.Iam.WebAuthnCredential>();

    /// <summary>
    /// Gets the authenticated sessions.
    /// </summary>
    public DbSet<Domain.Iam.UserSession> UserSessions => Set<Domain.Iam.UserSession>();

    /// <summary>Gets the SIEM UserAccessLogs.</summary>
    public DbSet<Domain.Siem.UserAccessLog> UserAccessLogs => Set<Domain.Siem.UserAccessLog>();

    /// <summary>Gets the SIEM PersonalDataAccessLogs.</summary>
    public DbSet<Domain.Siem.PersonalDataAccessLog> PersonalDataAccessLogs => Set<Domain.Siem.PersonalDataAccessLog>();

    /// <summary>Gets the SIEM TechnicalErrorLogs.</summary>
    public DbSet<Domain.Siem.TechnicalErrorLog> TechnicalErrorLogs => Set<Domain.Siem.TechnicalErrorLog>();

    /// <summary>Gets the observability SlowQueryCaptures.</summary>
    public DbSet<Domain.Observability.SlowQueryCapture> SlowQueryCaptures => Set<Domain.Observability.SlowQueryCapture>();

    /// <summary>Gets the observability EndpointSamples.</summary>
    public DbSet<Domain.Observability.EndpointSample> EndpointSamples => Set<Domain.Observability.EndpointSample>();

    /// <summary>Gets the observability ConnectorChecks.</summary>
    public DbSet<Domain.Observability.ConnectorCheck> ConnectorChecks => Set<Domain.Observability.ConnectorCheck>();

    /// <summary>Gets the observability ConnectorStatuses.</summary>
    public DbSet<Domain.Observability.ConnectorStatus> ConnectorStatuses => Set<Domain.Observability.ConnectorStatus>();

    /// <summary>Gets the observability MetricSnapshots.</summary>
    public DbSet<Domain.Observability.MetricSnapshot> MetricSnapshots => Set<Domain.Observability.MetricSnapshot>();

    /// <summary>Gets the observability AlertRules.</summary>
    public DbSet<Domain.Observability.AlertRule> AlertRules => Set<Domain.Observability.AlertRule>();

    /// <summary>Gets the observability AlertIncidents.</summary>
    public DbSet<Domain.Observability.AlertIncident> AlertIncidents => Set<Domain.Observability.AlertIncident>();

    /// <summary>Gets the observability Runbooks.</summary>
    public DbSet<Domain.Observability.Runbook> Runbooks => Set<Domain.Observability.Runbook>();

    /// <summary>Gets the observability MaintenanceWindows.</summary>
    public DbSet<Domain.Observability.MaintenanceWindow> MaintenanceWindows => Set<Domain.Observability.MaintenanceWindow>();

    /// <summary>Gets the observability StatusDays.</summary>
    public DbSet<Domain.Observability.StatusDay> StatusDays => Set<Domain.Observability.StatusDay>();

    /// <summary>Gets the observability SloObjectives.</summary>
    public DbSet<Domain.Observability.SloObjective> SloObjectives => Set<Domain.Observability.SloObjective>();

    /// <summary>Gets the observability ObservabilitySettings.</summary>
    public DbSet<Domain.Observability.ObservabilitySetting> ObservabilitySettings => Set<Domain.Observability.ObservabilitySetting>();

    /// <summary>
    /// Gets the tenant security policies.
    /// </summary>
    public DbSet<Domain.Iam.TenantSecurityPolicy> TenantSecurityPolicies => Set<Domain.Iam.TenantSecurityPolicy>();

    /// <summary>
    /// Gets the tenant invitations.
    /// </summary>
    public DbSet<Domain.Iam.TenantInvitation> TenantInvitations => Set<Domain.Iam.TenantInvitation>();

    /// <summary>
    /// Gets the access delegations.
    /// </summary>
    public DbSet<Domain.Iam.AccessDelegation> AccessDelegations => Set<Domain.Iam.AccessDelegation>();

    /// <summary>
    /// Gets the security audit trail.
    /// </summary>
    public DbSet<Domain.Iam.SecurityAuditEntry> SecurityAuditEntries => Set<Domain.Iam.SecurityAuditEntry>();

    /// <summary>
    /// Gets the OpenID Connect single sign-on providers.
    /// </summary>
    public DbSet<Domain.Iam.SsoProvider> SsoProviders => Set<Domain.Iam.SsoProvider>();

    /// <summary>
    /// Gets the SAML identity providers.
    /// </summary>
    public DbSet<Domain.Iam.SamlProvider> SamlProviders => Set<Domain.Iam.SamlProvider>();

    /// <summary>
    /// Gets the SCIM tokens.
    /// </summary>
    public DbSet<Domain.Iam.ScimToken> ScimTokens => Set<Domain.Iam.ScimToken>();

    /// <summary>
    /// Gets the SCIM group mappings.
    /// </summary>
    public DbSet<Domain.Iam.ScimGroupMapping> ScimGroupMappings => Set<Domain.Iam.ScimGroupMapping>();

    /// <summary>
    /// Gets the SCIM provisioning logs.
    /// </summary>
    public DbSet<Domain.Iam.ScimProvisioningLog> ScimProvisioningLogs => Set<Domain.Iam.ScimProvisioningLog>();

    /// <summary>
    /// Gets the eBill issuers.
    /// </summary>
    public DbSet<Domain.SwissEbill.EbillSetting> EbillSettings => Set<Domain.SwissEbill.EbillSetting>();

    /// <summary>
    /// Gets the cached eBill directory answers.
    /// </summary>
    public DbSet<Domain.SwissEbill.EbillParticipantLookup> EbillParticipantLookups => Set<Domain.SwissEbill.EbillParticipantLookup>();

    /// <summary>
    /// Gets the eBill transmissions.
    /// </summary>
    public DbSet<Domain.SwissEbill.EbillTransmission> EbillTransmissions => Set<Domain.SwissEbill.EbillTransmission>();

    /// <summary>
    /// Gets the audit trail of the eBill transmissions.
    /// </summary>
    public DbSet<Domain.SwissEbill.EbillTransmissionEvent> EbillTransmissionEvents => Set<Domain.SwissEbill.EbillTransmissionEvent>();

    /// <summary>
    /// Gets the deduplication ledger of the eBill webhooks.
    /// </summary>
    public DbSet<Domain.SwissEbill.EbillWebhookEvent> EbillWebhookEvents => Set<Domain.SwissEbill.EbillWebhookEvent>();

    /// <summary>Gets the childcare groups.</summary>
    public DbSet<ChildcareGroup> ChildcareGroups => Set<ChildcareGroup>();

    /// <summary>Gets the children of the childcare module.</summary>
    public DbSet<ChildcareChild> ChildcareChildren => Set<ChildcareChild>();

    /// <summary>Gets the reference persons of the children.</summary>
    public DbSet<ChildcareReferencePerson> ChildcareReferencePersons => Set<ChildcareReferencePerson>();

    /// <summary>Gets the weekly plans of the children.</summary>
    public DbSet<ChildcareWeeklyPlan> ChildcareWeeklyPlans => Set<ChildcareWeeklyPlan>();

    /// <summary>Gets the childcare fee plans.</summary>
    public DbSet<ChildcareFeePlan> ChildcareFeePlans => Set<ChildcareFeePlan>();

    /// <summary>Gets the fee assignments of the children.</summary>
    public DbSet<ChildcareChildFee> ChildcareChildFees => Set<ChildcareChildFee>();

    /// <summary>Gets the childcare attendances.</summary>
    public DbSet<ChildcareAttendance> ChildcareAttendances => Set<ChildcareAttendance>();

    /// <summary>Gets the childcare attendance corrections.</summary>
    public DbSet<ChildcareAttendanceCorrection> ChildcareAttendanceCorrections => Set<ChildcareAttendanceCorrection>();

    /// <summary>Gets the childcare notes.</summary>
    public DbSet<ChildcareNote> ChildcareNotes => Set<ChildcareNote>();

    /// <summary>Gets the childcare staff shifts.</summary>
    public DbSet<ChildcareStaffShift> ChildcareStaffShifts => Set<ChildcareStaffShift>();

    /// <summary>Gets the childcare activities.</summary>
    public DbSet<ChildcareActivity> ChildcareActivities => Set<ChildcareActivity>();

    /// <summary>Gets the childcare activity enrolments.</summary>
    public DbSet<ChildcareActivityEnrolment> ChildcareActivityEnrolments => Set<ChildcareActivityEnrolment>();

    /// <summary>Gets the childcare messages.</summary>
    public DbSet<ChildcareMessage> ChildcareMessages => Set<ChildcareMessage>();

    /// <summary>Gets the childcare required forms.</summary>
    public DbSet<ChildcareDocumentRequirement> ChildcareDocumentRequirements => Set<ChildcareDocumentRequirement>();

    /// <summary>Gets the documents of the children.</summary>
    public DbSet<ChildcareChildDocument> ChildcareChildDocuments => Set<ChildcareChildDocument>();

    /// <summary>Gets the childcare subsidy rules.</summary>
    public DbSet<ChildcareSubsidyRule> ChildcareSubsidyRules => Set<ChildcareSubsidyRule>();

    /// <summary>Gets the childcare monthly bills.</summary>
    public DbSet<ChildcareMonthlyBill> ChildcareMonthlyBills => Set<ChildcareMonthlyBill>();

    /// <summary>Gets the assoc_social_roles rows.</summary>
    public DbSet<AssociationSocialRole> AssociationSocialRoles => Set<AssociationSocialRole>();

    /// <summary>Gets the assoc_custom_fields rows.</summary>
    public DbSet<AssociationCustomField> AssociationCustomFields => Set<AssociationCustomField>();

    /// <summary>Gets the assoc_families rows.</summary>
    public DbSet<AssociationFamily> AssociationFamilies => Set<AssociationFamily>();

    /// <summary>Gets the assoc_disciplines rows.</summary>
    public DbSet<AssociationDiscipline> AssociationDisciplines => Set<AssociationDiscipline>();

    /// <summary>Gets the assoc_departments rows.</summary>
    public DbSet<AssociationDepartment> AssociationDepartments => Set<AssociationDepartment>();

    /// <summary>Gets the assoc_volunteer_trainings rows.</summary>
    public DbSet<AssociationVolunteerTraining> AssociationVolunteerTrainings => Set<AssociationVolunteerTraining>();

    /// <summary>Gets the assoc_shifts rows.</summary>
    public DbSet<AssociationShift> AssociationShifts => Set<AssociationShift>();

    /// <summary>Gets the assoc_campaigns rows.</summary>
    public DbSet<AssociationCampaign> AssociationCampaigns => Set<AssociationCampaign>();

    /// <summary>Gets the assoc_campaign_expenses rows.</summary>
    public DbSet<AssociationCampaignExpense> AssociationCampaignExpenses => Set<AssociationCampaignExpense>();

    /// <summary>Gets the allocations of the 5x1000.</summary>
    public DbSet<AssociationFivePerMilleAllocation> AssociationFivePerMilleAllocations => Set<AssociationFivePerMilleAllocation>();

    /// <summary>Gets the assoc_donor_tax_certificates rows.</summary>
    public DbSet<AssociationDonorTaxCertificate> AssociationDonorTaxCertificates => Set<AssociationDonorTaxCertificate>();

    /// <summary>Gets the assoc_fund_projects rows.</summary>
    public DbSet<AssociationFundProject> AssociationFundProjects => Set<AssociationFundProject>();

    /// <summary>Gets the assoc_fund_movements rows.</summary>
    public DbSet<AssociationFundMovement> AssociationFundMovements => Set<AssociationFundMovement>();

    /// <summary>Gets the assoc_fee_campaigns rows.</summary>
    public DbSet<AssociationFeeCampaign> AssociationFeeCampaigns => Set<AssociationFeeCampaign>();

    /// <summary>Gets the assoc_fee_campaign_items rows.</summary>
    public DbSet<AssociationFeeCampaignItem> AssociationFeeCampaignItems => Set<AssociationFeeCampaignItem>();

    /// <summary>Gets the assoc_donations rows.</summary>
    public DbSet<AssociationDonation> AssociationDonations => Set<AssociationDonation>();

    /// <summary>Gets the donation receipts.</summary>
    public DbSet<AssociationDonationReceipt> AssociationDonationReceipts => Set<AssociationDonationReceipt>();

    /// <summary>Gets the assoc_legal_parameters rows.</summary>
    public DbSet<AssociationLegalParameter> AssociationLegalParameters => Set<AssociationLegalParameter>();

    /// <summary>Gets the assoc_privacy_subjects rows.</summary>
    public DbSet<AssociationPrivacySubject> AssociationPrivacySubjects => Set<AssociationPrivacySubject>();

    /// <summary>Gets the assoc_data_assets rows.</summary>
    public DbSet<AssociationDataAsset> AssociationDataAssets => Set<AssociationDataAsset>();

    /// <summary>Gets the assoc_processing_activities rows.</summary>
    public DbSet<AssociationProcessingActivity> AssociationProcessingActivities => Set<AssociationProcessingActivity>();

    /// <summary>Gets the assoc_data_subject_requests rows.</summary>
    public DbSet<AssociationDataSubjectRequest> AssociationDataSubjectRequests => Set<AssociationDataSubjectRequest>();

    /// <summary>Gets the assoc_import_batches rows.</summary>
    public DbSet<AssociationImportBatch> AssociationImportBatches => Set<AssociationImportBatch>();

    /// <summary>Gets the assoc_reimbursement_attachments rows.</summary>
    public DbSet<AssociationReimbursementAttachment> AssociationReimbursementAttachments => Set<AssociationReimbursementAttachment>();

    /// <summary>Gets the assoc_shift_assignments rows.</summary>
    public DbSet<AssociationShiftAssignment> AssociationShiftAssignments => Set<AssociationShiftAssignment>();

    /// <summary>Gets the assoc_shift_availabilities rows.</summary>
    public DbSet<AssociationShiftAvailability> AssociationShiftAvailabilities => Set<AssociationShiftAvailability>();

    /// <summary>Gets the assoc_statement_mappings rows.</summary>
    public DbSet<AssociationStatementMapping> AssociationStatementMappings => Set<AssociationStatementMapping>();

    /// <summary>Gets the assoc_consents rows.</summary>
    public DbSet<AssociationConsent> AssociationConsents => Set<AssociationConsent>();

    /// <summary>Gets the assoc_donors rows.</summary>
    public DbSet<AssociationDonor> AssociationDonors => Set<AssociationDonor>();

    /// <summary>Gets the assoc_sponsors rows.</summary>
    public DbSet<AssociationSponsor> AssociationSponsors => Set<AssociationSponsor>();

    /// <summary>Gets the assoc_sponsor_contracts rows.</summary>
    public DbSet<AssociationSponsorContract> AssociationSponsorContracts => Set<AssociationSponsorContract>();

    /// <summary>Gets the assoc_expense_categories rows.</summary>
    public DbSet<AssociationExpenseCategory> AssociationExpenseCategories => Set<AssociationExpenseCategory>();

    /// <summary>Gets the assoc_general_interest_activities rows.</summary>
    public DbSet<AssociationGeneralInterestActivity> AssociationGeneralInterestActivities => Set<AssociationGeneralInterestActivity>();

    /// <summary>Gets the assoc_sport_collaborators rows.</summary>
    public DbSet<AssociationSportCollaborator> AssociationSportCollaborators => Set<AssociationSportCollaborator>();

    /// <summary>Gets the assoc_sport_contracts rows.</summary>
    public DbSet<AssociationSportContract> AssociationSportContracts => Set<AssociationSportContract>();

    /// <summary>Gets the assoc_sections rows.</summary>
    public DbSet<AssociationSection> AssociationSections => Set<AssociationSection>();

    /// <summary>Gets the association member documents.</summary>
    public DbSet<AssociationMemberDocument> AssociationMemberDocuments => Set<AssociationMemberDocument>();

    /// <summary>Gets the association receipts.</summary>
    public DbSet<AssociationReceipt> AssociationReceipts => Set<AssociationReceipt>();

    /// <summary>Gets the association fee payments.</summary>
    public DbSet<AssociationFeePayment> AssociationFeePayments => Set<AssociationFeePayment>();

    /// <summary>Gets the association enrolment forms.</summary>
    public DbSet<AssociationEnrolmentForm> AssociationEnrolmentForms => Set<AssociationEnrolmentForm>();

    /// <summary>Gets the association enrolment form documents.</summary>
    public DbSet<AssociationEnrolmentFormDocument> AssociationEnrolmentFormDocuments => Set<AssociationEnrolmentFormDocument>();

    /// <summary>Gets the association enrolment applications.</summary>
    public DbSet<AssociationEnrolmentApplication> AssociationEnrolmentApplications => Set<AssociationEnrolmentApplication>();

    /// <summary>Gets the association enrolment uploads.</summary>
    public DbSet<AssociationEnrolmentUpload> AssociationEnrolmentUploads => Set<AssociationEnrolmentUpload>();

    /// <summary>Gets the association registry types.</summary>
    public DbSet<AssociationRegistryType> AssociationRegistryTypes => Set<AssociationRegistryType>();

    /// <summary>Gets the association registry assignments.</summary>
    public DbSet<AssociationRegistryAssignment> AssociationRegistryAssignments => Set<AssociationRegistryAssignment>();

    /// <summary>Gets the association family discounts.</summary>
    public DbSet<AssociationFamilyDiscount> AssociationFamilyDiscounts => Set<AssociationFamilyDiscount>();

    /// <summary>Gets the association agenda items.</summary>
    public DbSet<AssociationMeetingAgendaItem> AssociationMeetingAgendaItems => Set<AssociationMeetingAgendaItem>();

    /// <summary>Gets the affiliations to parent bodies.</summary>
    public DbSet<AssociationNetworkLink> AssociationNetworkLinks => Set<AssociationNetworkLink>();

    /// <summary>Gets the association minutes.</summary>
    public DbSet<AssociationMinutes> AssociationMinutes => Set<AssociationMinutes>();

    /// <summary>Gets the deliveries of notices and minutes of the associations module.</summary>
    public DbSet<AssociationDelivery> AssociationDeliveries => Set<AssociationDelivery>();

    /// <summary>Gets the association protocol entries.</summary>
    public DbSet<AssociationProtocolEntry> AssociationProtocolEntries => Set<AssociationProtocolEntry>();

    /// <summary>Gets the association volunteers.</summary>
    public DbSet<AssociationVolunteer> AssociationVolunteers => Set<AssociationVolunteer>();

    /// <summary>Gets the association reimbursements.</summary>
    public DbSet<AssociationReimbursement> AssociationReimbursements => Set<AssociationReimbursement>();

    /// <summary>Gets the association bookable resources.</summary>
    public DbSet<AssociationResource> AssociationResources => Set<AssociationResource>();

    /// <summary>Gets the association resource bookings.</summary>
    public DbSet<AssociationResourceBooking> AssociationResourceBookings => Set<AssociationResourceBooking>();

    /// <summary>Gets the association settings.</summary>
    public DbSet<AssociationSetting> AssociationSettings => Set<AssociationSetting>();

    /// <summary>Gets the association years.</summary>
    public DbSet<AssociationYear> AssociationYears => Set<AssociationYear>();

    /// <summary>Gets the association members.</summary>
    public DbSet<AssociationMember> AssociationMembers => Set<AssociationMember>();

    /// <summary>Gets the offices people hold in the association.</summary>
    public DbSet<AssociationMemberSocialRole> AssociationMemberSocialRoles => Set<AssociationMemberSocialRole>();

    /// <summary>Gets the association guardianships.</summary>
    public DbSet<AssociationGuardianship> AssociationGuardianships => Set<AssociationGuardianship>();

    /// <summary>Gets the association authorizations.</summary>
    public DbSet<AssociationAuthorization> AssociationAuthorizations => Set<AssociationAuthorization>();

    /// <summary>Gets the association membership types.</summary>
    public DbSet<AssociationMembershipType> AssociationMembershipTypes => Set<AssociationMembershipType>();

    /// <summary>Gets the association memberships.</summary>
    public DbSet<AssociationMembership> AssociationMemberships => Set<AssociationMembership>();

    /// <summary>Gets the association credentials.</summary>
    public DbSet<AssociationCredential> AssociationCredentials => Set<AssociationCredential>();

    /// <summary>Gets the association access areas.</summary>
    public DbSet<AssociationAccessArea> AssociationAccessAreas => Set<AssociationAccessArea>();

    /// <summary>Gets the association access devices.</summary>
    public DbSet<AssociationAccessDevice> AssociationAccessDevices => Set<AssociationAccessDevice>();

    /// <summary>Gets the association area presences.</summary>
    public DbSet<AssociationAreaPresence> AssociationAreaPresences => Set<AssociationAreaPresence>();

    /// <summary>Gets the association access logs.</summary>
    public DbSet<AssociationAccessLog> AssociationAccessLogs => Set<AssociationAccessLog>();

    /// <summary>Gets the association courses.</summary>
    public DbSet<AssociationCourse> AssociationCourses => Set<AssociationCourse>();

    /// <summary>Gets the association ticket types.</summary>
    public DbSet<AssociationTicketType> AssociationTicketTypes => Set<AssociationTicketType>();

    /// <summary>Gets the association event registrations.</summary>
    public DbSet<AssociationEventRegistration> AssociationEventRegistrations => Set<AssociationEventRegistration>();

    /// <summary>Gets the association course schedules.</summary>
    public DbSet<AssociationCourseSchedule> AssociationCourseSchedules => Set<AssociationCourseSchedule>();

    /// <summary>Gets the association course suspensions.</summary>
    public DbSet<AssociationCourseSuspension> AssociationCourseSuspensions => Set<AssociationCourseSuspension>();

    /// <summary>Gets the association course instructors.</summary>
    public DbSet<AssociationCourseInstructor> AssociationCourseInstructors => Set<AssociationCourseInstructor>();

    /// <summary>Gets the association course enrolments.</summary>
    public DbSet<AssociationCourseEnrolment> AssociationCourseEnrolments => Set<AssociationCourseEnrolment>();

    /// <summary>Gets the association attendances.</summary>
    public DbSet<AssociationAttendance> AssociationAttendances => Set<AssociationAttendance>();

    /// <summary>Gets the association fee plans.</summary>
    public DbSet<AssociationFeePlan> AssociationFeePlans => Set<AssociationFeePlan>();

    /// <summary>Gets the association fee assignments.</summary>
    public DbSet<AssociationFeeAssignment> AssociationFeeAssignments => Set<AssociationFeeAssignment>();

    /// <summary>Gets the association fee instalments.</summary>
    public DbSet<AssociationFeeInstalment> AssociationFeeInstalments => Set<AssociationFeeInstalment>();

    /// <summary>Gets the association payment links.</summary>
    public DbSet<AssociationPaymentLink> AssociationPaymentLinks => Set<AssociationPaymentLink>();

    /// <summary>Gets the association medical certificates.</summary>
    public DbSet<AssociationMedicalCertificate> AssociationMedicalCertificates => Set<AssociationMedicalCertificate>();

    /// <summary>Gets the association meetings.</summary>
    public DbSet<AssociationMeeting> AssociationMeetings => Set<AssociationMeeting>();

    /// <summary>Gets the expenses of the 5x1000.</summary>
    public DbSet<AssociationFivePerMilleExpense> AssociationFivePerMilleExpenses => Set<AssociationFivePerMilleExpense>();

    /// <summary>Gets the register of Law 398/1991.</summary>
    public DbSet<AssociationLex398Entry> AssociationLex398Entries => Set<AssociationLex398Entry>();

    /// <summary>Gets the meeting attachments.</summary>
    public DbSet<AssociationMeetingAttachment> AssociationMeetingAttachments => Set<AssociationMeetingAttachment>();

    /// <summary>Gets the association meeting participants.</summary>
    public DbSet<AssociationMeetingParticipant> AssociationMeetingParticipants => Set<AssociationMeetingParticipant>();

    /// <summary>Gets the association ballots.</summary>
    public DbSet<AssociationBallot> AssociationBallots => Set<AssociationBallot>();

    /// <summary>Gets the association ballot voters.</summary>
    public DbSet<AssociationBallotVoter> AssociationBallotVoters => Set<AssociationBallotVoter>();

    /// <summary>Gets the association ballot votes.</summary>
    public DbSet<AssociationBallotVote> AssociationBallotVotes => Set<AssociationBallotVote>();

    /// <summary>Gets the payment behaviour models of the customers.</summary>
    public DbSet<CustomerPaymentModel> CustomerPaymentModels => Set<CustomerPaymentModel>();

    /// <summary>Gets the expected collection dates of the open receivables.</summary>
    public DbSet<InvoiceExpectedCollection> InvoiceExpectedCollections => Set<InvoiceExpectedCollection>();

    /// <summary>Gets the stored liquidity projections.</summary>
    public DbSet<LiquidityForecastRun> LiquidityForecastRuns => Set<LiquidityForecastRun>();

    /// <summary>Gets the workflow definitions.</summary>
    public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();

    /// <summary>Gets the nodes of the workflow definitions.</summary>
    public DbSet<WorkflowNode> WorkflowNodes => Set<WorkflowNode>();

    /// <summary>Gets the transitions of the workflow definitions.</summary>
    public DbSet<WorkflowTransition> WorkflowTransitions => Set<WorkflowTransition>();

    /// <summary>Gets the workflow instances.</summary>
    public DbSet<WorkflowInstance> WorkflowInstances => Set<WorkflowInstance>();

    /// <summary>Gets the approval steps of the workflow instances.</summary>
    public DbSet<WorkflowInstanceStep> WorkflowInstanceSteps => Set<WorkflowInstanceStep>();

    /// <summary>Gets the recorded approval decisions.</summary>
    public DbSet<WorkflowApprovalDecision> WorkflowApprovalDecisions => Set<WorkflowApprovalDecision>();

    /// <summary>Gets the audit chain of the workflow instances.</summary>
    public DbSet<WorkflowAuditEntry> WorkflowAuditEntries => Set<WorkflowAuditEntry>();

    /// <summary>Gets the approval matrices.</summary>
    public DbSet<WorkflowApprovalMatrix> WorkflowApprovalMatrices => Set<WorkflowApprovalMatrix>();

    /// <summary>Gets the approval delegations.</summary>
    public DbSet<WorkflowDelegation> WorkflowDelegations => Set<WorkflowDelegation>();

    /// <summary>Gets the escalation rules.</summary>
    public DbSet<WorkflowEscalationRule> WorkflowEscalationRules => Set<WorkflowEscalationRule>();

    /// <summary>Gets the business calendars of the approvals.</summary>
    public DbSet<WorkflowBusinessCalendar> WorkflowBusinessCalendars => Set<WorkflowBusinessCalendar>();

    /// <summary>Gets the holidays of the business calendars.</summary>
    public DbSet<WorkflowCalendarHoliday> WorkflowCalendarHolidays => Set<WorkflowCalendarHoliday>();

    /// <summary>Gets the single-use approval links.</summary>
    public DbSet<WorkflowApprovalToken> WorkflowApprovalTokens => Set<WorkflowApprovalToken>();

    /// <summary>Gets the SKU demand forecasts.</summary>
    public DbSet<SkuDemandForecast> SkuDemandForecasts => Set<SkuDemandForecast>();

    /// <summary>Gets the business intelligence dashboards.</summary>
    public DbSet<BiDashboard> BiDashboards => Set<BiDashboard>();

    /// <summary>Gets the dashboard widgets.</summary>
    public DbSet<BiDashboardWidget> BiDashboardWidgets => Set<BiDashboardWidget>();

    /// <summary>Gets the saved queries.</summary>
    public DbSet<BiSavedQuery> BiSavedQueries => Set<BiSavedQuery>();

    /// <summary>Gets the calculated measures.</summary>
    public DbSet<BiCalculatedMeasure> BiCalculatedMeasures => Set<BiCalculatedMeasure>();

    /// <summary>Gets the shares of dashboards and saved queries.</summary>
    public DbSet<BiShare> BiShares => Set<BiShare>();

    /// <summary>Gets the business intelligence snapshots.</summary>
    public DbSet<BiSnapshot> BiSnapshots => Set<BiSnapshot>();

    /// <summary>Gets the bulk operations.</summary>
    public DbSet<BulkOperation> BulkOperations => Set<BulkOperation>();

    /// <summary>Gets the snapshots of bulk operations.</summary>
    public DbSet<BulkOperationSnapshot> BulkOperationSnapshots => Set<BulkOperationSnapshot>();

    /// <summary>Gets the rejected rows of bulk operations.</summary>
    public DbSet<BulkOperationError> BulkOperationErrors => Set<BulkOperationError>();

    /// <summary>Gets the parked duplicates of bulk operations.</summary>
    public DbSet<BulkDuplicateReview> BulkDuplicateReviews => Set<BulkDuplicateReview>();

    /// <summary>
    /// Gets the data quality rules of the bulk engine.
    /// </summary>
    public DbSet<BulkDataQualityRule> BulkDataQualityRules => Set<BulkDataQualityRule>();

    /// <summary>Gets the data exports.</summary>
    public DbSet<DataExportJob> DataExportJobs => Set<DataExportJob>();

    /// <summary>Gets the background tasks.</summary>
    public DbSet<Domain.PlatformScalability.BackgroundTask> BackgroundTasks => Set<Domain.PlatformScalability.BackgroundTask>();

    /// <summary>Gets the recurring data exports.</summary>
    public DbSet<DataExportSchedule> DataExportSchedules => Set<DataExportSchedule>();

    /// <summary>Gets the API keys.</summary>
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();

    /// <summary>Gets the OpenAPI.com Invoice connections.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiSetting> OaiSettings => Set<Domain.OpenApiInvoice.OaiSetting>();

    /// <summary>Gets the companies registered at OpenAPI.com.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiCompanyConfiguration> OaiCompanyConfigurations => Set<Domain.OpenApiInvoice.OaiCompanyConfiguration>();

    /// <summary>Gets the recorded OpenAPI.com calls.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiApiLog> OaiApiLogs => Set<Domain.OpenApiInvoice.OaiApiLog>();

    /// <summary>Gets the cashiers of the e-receipt flow.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiCashier> OaiCashiers => Set<Domain.OpenApiInvoice.OaiCashier>();

    /// <summary>Gets the callbacks received from OpenAPI.com.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiWebhookEvent> OaiWebhookEvents => Set<Domain.OpenApiInvoice.OaiWebhookEvent>();

    /// <summary>Gets the journal of the store actions.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiStoreEvent> OaiStoreEvents => Set<Domain.OpenApiInvoice.OaiStoreEvent>();

    /// <summary>Gets the French e-reports and payment notifications.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiEreport> OaiEreports => Set<Domain.OpenApiInvoice.OaiEreport>();

    /// <summary>Gets the Italian receipts and e-receipts.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiReceipt> OaiReceipts => Set<Domain.OpenApiInvoice.OaiReceipt>();

    /// <summary>Gets the electronic invoices exchanged through OpenAPI.com.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiInvoice> OaiInvoices => Set<Domain.OpenApiInvoice.OaiInvoice>();

    /// <summary>Gets the timeline entries of the electronic invoices.</summary>
    public DbSet<Domain.OpenApiInvoice.OaiInvoiceEvent> OaiInvoiceEvents => Set<Domain.OpenApiInvoice.OaiInvoiceEvent>();

    /// <summary>Gets the webhook endpoints.</summary>
    public DbSet<WebhookEndpoint> WebhookEndpoints => Set<WebhookEndpoint>();

    /// <summary>Gets the payment gateway settings.</summary>
    public DbSet<PaymentGatewaySetting> PaymentGatewaySettings => Set<PaymentGatewaySetting>();

    /// <summary>Gets the processed payment webhook events.</summary>
    public DbSet<PaymentWebhookEvent> PaymentWebhookEvents => Set<PaymentWebhookEvent>();

    /// <summary>Gets the communication templates.</summary>
    public DbSet<CommunicationTemplate> CommunicationTemplates => Set<CommunicationTemplate>();

    /// <summary>Gets the communication channel configurations.</summary>
    public DbSet<CommunicationChannelSetting> CommunicationChannelSettings => Set<CommunicationChannelSetting>();

    /// <summary>Gets the communication campaigns.</summary>
    public DbSet<CommunicationCampaign> CommunicationCampaigns => Set<CommunicationCampaign>();

    /// <summary>Gets the send log of the campaigns.</summary>
    public DbSet<CampaignRecipient> CampaignRecipients => Set<CampaignRecipient>();

    /// <summary>
    /// Gets the recipient lists of mail merge campaigns.
    /// </summary>
    public DbSet<CampaignRecipientList> CampaignRecipientLists => Set<CampaignRecipientList>();

    /// <summary>Gets the conversations of the communication inbox.</summary>
    public DbSet<CommunicationConversation> CommunicationConversations => Set<CommunicationConversation>();

    /// <summary>Gets the messages of the communication inbox.</summary>
    public DbSet<ConversationMessage> CommunicationConversationMessages => Set<ConversationMessage>();

    /// <summary>Gets the channel opt-outs of contacts.</summary>
    public DbSet<ContactChannelPreference> ContactChannelPreferences => Set<ContactChannelPreference>();

    /// <summary>Gets the CRM segments.</summary>
    public DbSet<CrmSegment> CrmSegments => Set<CrmSegment>();

    /// <summary>Gets the CRM campaigns.</summary>
    public DbSet<CrmCampaign> CrmCampaigns => Set<CrmCampaign>();

    /// <summary>Gets the CRM campaign members.</summary>
    public DbSet<CrmCampaignMember> CrmCampaignMembers => Set<CrmCampaignMember>();

    /// <summary>Gets the CRM consent details.</summary>
    public DbSet<CrmConsentRecord> CrmConsentRecords => Set<CrmConsentRecord>();

    /// <summary>Gets the CRM contact merges.</summary>
    public DbSet<CrmContactMerge> CrmContactMerges => Set<CrmContactMerge>();

    /// <summary>Gets the CRM partner tiers.</summary>
    public DbSet<CrmPartnerTier> CrmPartnerTiers => Set<CrmPartnerTier>();

    /// <summary>Gets the CRM partners.</summary>
    public DbSet<CrmPartner> CrmPartners => Set<CrmPartner>();

    /// <summary>Gets the CRM pricing rules.</summary>
    public DbSet<CrmPricingRule> CrmPricingRules => Set<CrmPricingRule>();

    /// <summary>Gets the CRM discount thresholds.</summary>
    public DbSet<CrmDiscountThreshold> CrmDiscountThresholds => Set<CrmDiscountThreshold>();

    /// <summary>Gets the CRM quote configurations.</summary>
    public DbSet<CrmQuoteConfiguration> CrmQuoteConfigurations => Set<CrmQuoteConfiguration>();

    /// <summary>Gets the CRM automation sequences.</summary>
    public DbSet<CrmAutomationSequence> CrmAutomationSequences => Set<CrmAutomationSequence>();

    /// <summary>Gets the CRM automation steps.</summary>
    public DbSet<CrmAutomationStep> CrmAutomationSteps => Set<CrmAutomationStep>();

    /// <summary>Gets the CRM automation enrolments.</summary>
    public DbSet<CrmAutomationEnrollment> CrmAutomationEnrollments => Set<CrmAutomationEnrollment>();

    /// <summary>Gets the CRM automation step logs.</summary>
    public DbSet<CrmAutomationStepLog> CrmAutomationStepLogs => Set<CrmAutomationStepLog>();

    /// <summary>Gets the CRM deal registrations.</summary>
    public DbSet<CrmDealRegistration> CrmDealRegistrations => Set<CrmDealRegistration>();

    /// <summary>Gets the CRM market development funds.</summary>
    public DbSet<CrmMdfFund> CrmMdfFunds => Set<CrmMdfFund>();

    /// <summary>Gets the CRM fund claims.</summary>
    public DbSet<CrmMdfClaim> CrmMdfClaims => Set<CrmMdfClaim>();

    /// <summary>Gets the crm accounts set.</summary>
    public DbSet<CrmAccount> CrmAccounts => Set<CrmAccount>();

    /// <summary>Gets the crm contact roles set.</summary>
    public DbSet<CrmContactRole> CrmContactRoles => Set<CrmContactRole>();

    /// <summary>Gets the crm party links set.</summary>
    public DbSet<CrmPartyLink> CrmPartyLinks => Set<CrmPartyLink>();

    /// <summary>Gets the CrmLeadSetting set.</summary>
    public DbSet<CrmLeadSetting> CrmLeadSettings => Set<CrmLeadSetting>();

    /// <summary>Gets the CrmLeadActivityEvent set.</summary>
    public DbSet<CrmLeadActivityEvent> CrmLeadActivityEvents => Set<CrmLeadActivityEvent>();

    /// <summary>Gets the CrmLeadScoringRule set.</summary>
    public DbSet<CrmLeadScoringRule> CrmLeadScoringRules => Set<CrmLeadScoringRule>();

    /// <summary>Gets the CrmLeadRoutingRule set.</summary>
    public DbSet<CrmLeadRoutingRule> CrmLeadRoutingRules => Set<CrmLeadRoutingRule>();

    /// <summary>Gets the CrmLeadDuplicateCandidate set.</summary>
    public DbSet<CrmLeadDuplicateCandidate> CrmLeadDuplicateCandidates => Set<CrmLeadDuplicateCandidate>();

    /// <summary>Gets the CrmLeadWebhookEndpoint set.</summary>
    public DbSet<CrmLeadWebhookEndpoint> CrmLeadWebhookEndpoints => Set<CrmLeadWebhookEndpoint>();

    /// <summary>Gets the CrmSalesForecast set.</summary>
    public DbSet<CrmSalesForecast> CrmSalesForecasts => Set<CrmSalesForecast>();

    /// <summary>Gets the CrmSalesQuota set.</summary>
    public DbSet<CrmSalesQuota> CrmSalesQuotas => Set<CrmSalesQuota>();

    /// <summary>Gets the CrmSalesTerritory set.</summary>
    public DbSet<CrmSalesTerritory> CrmSalesTerritories => Set<CrmSalesTerritory>();

    /// <summary>Gets the crm account health profiles set.</summary>
    public DbSet<CrmAccountHealthProfile> CrmAccountHealthProfiles => Set<CrmAccountHealthProfile>();

    /// <summary>Gets the crm lead sources set.</summary>
    public DbSet<CrmLeadSource> CrmLeadSources => Set<CrmLeadSource>();

    /// <summary>Gets the crm leads set.</summary>
    public DbSet<CrmLead> CrmLeads => Set<CrmLead>();

    /// <summary>Gets the crm pipelines set.</summary>
    public DbSet<CrmPipeline> CrmPipelines => Set<CrmPipeline>();

    /// <summary>Gets the crm pipeline stages set.</summary>
    public DbSet<CrmPipelineStage> CrmPipelineStages => Set<CrmPipelineStage>();

    /// <summary>Gets the crm loss reasons set.</summary>
    public DbSet<CrmLossReason> CrmLossReasons => Set<CrmLossReason>();

    /// <summary>Gets the crm opportunities set.</summary>
    public DbSet<CrmOpportunity> CrmOpportunities => Set<CrmOpportunity>();

    /// <summary>Gets the crm opportunity line items set.</summary>
    public DbSet<CrmOpportunityLineItem> CrmOpportunityLineItems => Set<CrmOpportunityLineItem>();

    /// <summary>Gets the crm opportunity stage history set.</summary>
    public DbSet<CrmOpportunityStageHistory> CrmOpportunityStageHistory => Set<CrmOpportunityStageHistory>();

    /// <summary>Gets the crm activities set.</summary>
    public DbSet<CrmActivity> CrmActivities => Set<CrmActivity>();

    /// <summary>Gets the delivery log.</summary>
    public DbSet<DeliveryLog> DeliveryLogs => Set<DeliveryLog>();

    /// <summary>Gets the messaging accounts.</summary>
    public DbSet<OmniMessagingAccount> OmniMessagingAccounts => Set<OmniMessagingAccount>();

    /// <summary>Gets the message templates.</summary>
    public DbSet<OmniMessageTemplate> OmniMessageTemplates => Set<OmniMessageTemplate>();

    /// <summary>
    /// Gets the conversations of the shared inbox.
    /// </summary>
    public DbSet<OmniConversationThread> OmniConversationThreads => Set<OmniConversationThread>();

    /// <summary>
    /// Gets the messages of the conversations.
    /// </summary>
    public DbSet<OmniMessage> OmniMessages => Set<OmniMessage>();

    /// <summary>
    /// Gets the messaging consents.
    /// </summary>
    public DbSet<OmniContactConsent> OmniContactConsents => Set<OmniContactConsent>();

    /// <summary>
    /// Gets the comments on records.
    /// </summary>
    public DbSet<CollabComment> CollabComments => Set<CollabComment>();

    /// <summary>Gets the shared tags of collaboration.</summary>
    public DbSet<CollabTag> CollabTags => Set<CollabTag>();

    /// <summary>Gets the links of the collaboration tags to records.</summary>
    public DbSet<CollabTaggable> CollabTaggables => Set<CollabTaggable>();

    /// <summary>Gets the risk register.</summary>
    public DbSet<GovRisk> GovRisks => Set<GovRisk>();

    /// <summary>Gets the controls library.</summary>
    public DbSet<GovControl> GovControls => Set<GovControl>();

    /// <summary>Gets the links between risks and controls.</summary>
    public DbSet<GovRiskControl> GovRiskControls => Set<GovRiskControl>();

    /// <summary>Gets the tests of the controls.</summary>
    public DbSet<GovControlTestRun> GovControlTestRuns => Set<GovControlTestRun>();

    /// <summary>Gets the governance findings.</summary>
    public DbSet<GovFinding> GovFindings => Set<GovFinding>();

    /// <summary>Gets the annual audit plans.</summary>
    public DbSet<GovAuditPlan> GovAuditPlans => Set<GovAuditPlan>();

    /// <summary>Gets the internal audits.</summary>
    public DbSet<GovAudit> GovAudits => Set<GovAudit>();

    /// <summary>Gets the remediation actions of governance.</summary>
    public DbSet<GovAction> GovActions => Set<GovAction>();

    /// <summary>Gets the compliance calendar.</summary>
    public DbSet<GovObligation> GovObligations => Set<GovObligation>();

    /// <summary>Gets the segregation of duties rules.</summary>
    public DbSet<GovSodRule> GovSodRules => Set<GovSodRule>();

    /// <summary>Gets the segregation of duties exceptions.</summary>
    public DbSet<GovSodWaiver> GovSodWaivers => Set<GovSodWaiver>();

    /// <summary>Gets the segregation of duties violations.</summary>
    public DbSet<GovSodViolation> GovSodViolations => Set<GovSodViolation>();

    /// <summary>Gets the per-document segregation rules.</summary>
    public DbSet<GovSodDocumentRule> GovSodDocumentRules => Set<GovSodDocumentRule>();

    /// <summary>Gets the connected Teams, Slack and Google workspaces.</summary>
    public DbSet<WorkspaceIntegration> WorkspaceIntegrations => Set<WorkspaceIntegration>();

    /// <summary>Gets the personal accounts linked on the platforms.</summary>
    public DbSet<WorkspaceUserIdentity> WorkspaceUserIdentities => Set<WorkspaceUserIdentity>();

    /// <summary>Gets the approval cards sent into chats.</summary>
    public DbSet<ApprovalCardDelivery> ApprovalCardDeliveries => Set<ApprovalCardDelivery>();

    /// <summary>Gets the bound calendars.</summary>
    public DbSet<CalendarSyncBinding> CalendarSyncBindings => Set<CalendarSyncBinding>();

    /// <summary>Gets the events published to bound calendars.</summary>
    public DbSet<CalendarSyncedEvent> CalendarSyncedEvents => Set<CalendarSyncedEvent>();

    /// <summary>Gets the provider callbacks already applied.</summary>
    public DbSet<OmniWebhookReceipt> OmniWebhookReceipts => Set<OmniWebhookReceipt>();

    /// <summary>Gets the webhook deliveries.</summary>
    public DbSet<WebhookDelivery> WebhookDeliveries => Set<WebhookDelivery>();

    /// <summary>Gets the webhook delivery attempts.</summary>
    public DbSet<WebhookDeliveryAttempt> WebhookDeliveryAttempts => Set<WebhookDeliveryAttempt>();

    /// <summary>Gets the custom field definitions.</summary>
    public DbSet<CustomFieldDefinition> CustomFieldDefinitions => Set<CustomFieldDefinition>();

    /// <summary>Gets the custom fields form layouts.</summary>
    public DbSet<CustomFormLayout> CustomFormLayouts => Set<CustomFormLayout>();

    /// <summary>Gets the custom field values of records.</summary>
    public DbSet<CustomFieldValue> CustomFieldValues => Set<CustomFieldValue>();

    /// <summary>Gets the print templates of documents.</summary>
    public DbSet<CustomPrintTemplate> CustomPrintTemplates => Set<CustomPrintTemplate>();

    /// <summary>Gets the print templates chosen for single documents.</summary>
    public DbSet<DocumentPrintTemplate> DocumentPrintTemplates => Set<DocumentPrintTemplate>();

    /// <summary>Gets the KPI cockpit layouts.</summary>
    public DbSet<KpiDashboard> KpiDashboards => Set<KpiDashboard>();

    /// <summary>Gets the duplicate candidates.</summary>
    public DbSet<DuplicateCandidate> DuplicateCandidates => Set<DuplicateCandidate>();

    /// <summary>Gets the partner merge records.</summary>
    public DbSet<PartnerMergeAudit> PartnerMergeAudits => Set<PartnerMergeAudit>();

    /// <summary>Gets the KPI cockpit widgets.</summary>
    public DbSet<KpiWidget> KpiWidgets => Set<KpiWidget>();

    /// <summary>Gets the KPI threshold rules.</summary>
    public DbSet<KpiThresholdRule> KpiThresholdRules => Set<KpiThresholdRule>();

    /// <summary>Gets the KPI threshold breaches.</summary>
    public DbSet<KpiThresholdAlert> KpiThresholdAlerts => Set<KpiThresholdAlert>();

    /// <summary>Gets the events waiting in, or delivered from, the outbox.</summary>
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    /// <summary>Gets the events already processed by each consumer.</summary>
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    /// <summary>Gets the published event contracts.</summary>
    public DbSet<EventSchema> EventSchemas => Set<EventSchema>();

    /// <summary>
    /// Gets or sets a value indicating whether a save writes the events collected in the scope to the outbox. Only the
    /// context of the scope does; contexts created by the factory serve side tasks.
    /// </summary>
    public bool CollectsDomainEvents { get; set; }

    /// <summary>Gets the AdrUnCatalogEntries set.</summary>
    public DbSet<AdrUnCatalogEntry> AdrUnCatalogEntries => Set<AdrUnCatalogEntry>();

    /// <summary>Gets the AdrMixedLoadingRules set.</summary>
    public DbSet<AdrMixedLoadingRule> AdrMixedLoadingRules => Set<AdrMixedLoadingRule>();

    /// <summary>Gets the ProductDangerousProfiles set.</summary>
    public DbSet<ProductDangerousProfile> ProductDangerousProfiles => Set<ProductDangerousProfile>();

    /// <summary>Gets the SdsDocumentRevisions set.</summary>
    public DbSet<SdsDocumentRevision> SdsDocumentRevisions => Set<SdsDocumentRevision>();

    /// <summary>Gets the CustomerSdsDeliveries set.</summary>
    public DbSet<CustomerSdsDelivery> CustomerSdsDeliveries => Set<CustomerSdsDelivery>();

    /// <summary>Gets the AdrDriverCertificates set.</summary>
    public DbSet<AdrDriverCertificate> AdrDriverCertificates => Set<AdrDriverCertificate>();

    /// <summary>Gets the AdrVehicleProfiles set.</summary>
    public DbSet<AdrVehicleProfile> AdrVehicleProfiles => Set<AdrVehicleProfile>();

    /// <summary>Gets the DeliveryNoteAdrSummaries set.</summary>
    public DbSet<DeliveryNoteAdrSummary> DeliveryNoteAdrSummaries => Set<DeliveryNoteAdrSummary>();

    /// <summary>Gets the dock scheduling SchedulingDocks set.</summary>
    public DbSet<DockSchedulingDock> DockSchedulingDocks => Set<DockSchedulingDock>();

    /// <summary>Gets the dock scheduling Bookings set.</summary>
    public DbSet<DockBooking> DockBookings => Set<DockBooking>();

    /// <summary>Gets the dock scheduling Milestones set.</summary>
    public DbSet<DockMilestone> DockMilestones => Set<DockMilestone>();

    /// <summary>Gets the dock scheduling SchedulingSettings set.</summary>
    public DbSet<DockSchedulingSetting> DockSchedulingSettings => Set<DockSchedulingSetting>();

    /// <summary>
    /// Gets the active tenant; read by the tenant query filter for each query.
    /// </summary>
    public Guid? CurrentTenantId => tenantProvider.TenantId;

    /// <summary>
    /// Gets a value indicating whether the company query filter restricts the rows.
    /// </summary>
    public bool IsCompanyScoped => companyBranchProvider.ActiveCompanyId is not null || companyBranchProvider.AllowedCompanyIds is not null;

    /// <summary>
    /// Gets the companies visible through the company query filter: the active company, else the allowed companies.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S2365:Properties should not copy collections", Justification = "Read as an EF Core query filter expression property.")]
    public IList<Guid> CompanyScopeIds => companyBranchProvider.ActiveCompanyId is { } active
        ? [active]
        : [.. companyBranchProvider.AllowedCompanyIds ?? []];

    /// <summary>Gets the point of sale tills.</summary>
    public DbSet<Domain.PointOfSale.PosTerminal> PosTerminals => Set<Domain.PointOfSale.PosTerminal>();

    /// <summary>Gets the cashier shifts.</summary>
    public DbSet<Domain.PointOfSale.PosSession> PosSessions => Set<Domain.PointOfSale.PosSession>();

    /// <summary>Gets the cash drawer movements.</summary>
    public DbSet<Domain.PointOfSale.PosCashMovement> PosCashMovements => Set<Domain.PointOfSale.PosCashMovement>();

    /// <summary>Gets the till orders.</summary>
    public DbSet<Domain.PointOfSale.PosOrder> PosOrders => Set<Domain.PointOfSale.PosOrder>();

    /// <summary>Gets the till payment lines.</summary>
    public DbSet<Domain.PointOfSale.PosPaymentLine> PosPaymentLines => Set<Domain.PointOfSale.PosPaymentLine>();

    /// <summary>Gets the till order lines.</summary>
    public DbSet<Domain.PointOfSale.PosOrderLine> PosOrderLines => Set<Domain.PointOfSale.PosOrderLine>();

    /// <summary>Gets the Z reports.</summary>
    public DbSet<Domain.PointOfSale.PosZReport> PosZReports => Set<Domain.PointOfSale.PosZReport>();

    /// <summary>Gets the goods sold beyond the stock.</summary>
    public DbSet<Domain.PointOfSale.PosStockShortfall> PosStockShortfalls => Set<Domain.PointOfSale.PosStockShortfall>();

    /// <summary>Gets the fiscal devices.</summary>
    public DbSet<Domain.FiscalPrinters.FiscalPrinterDevice> FiscalPrinterDevices => Set<Domain.FiscalPrinters.FiscalPrinterDevice>();

    /// <summary>Gets the fiscal documents.</summary>
    public DbSet<Domain.FiscalPrinters.FiscalReceiptEmission> FiscalReceiptEmissions => Set<Domain.FiscalPrinters.FiscalReceiptEmission>();

    /// <summary>Gets the daily Z closures.</summary>
    public DbSet<Domain.FiscalPrinters.DailyCorrispettiviClosure> DailyCorrispettiviClosures => Set<Domain.FiscalPrinters.DailyCorrispettiviClosure>();

    /// <summary>Gets the terminal payments.</summary>
    public DbSet<Domain.FiscalPrinters.PaymentTerminalTransaction> PaymentTerminalTransactions => Set<Domain.FiscalPrinters.PaymentTerminalTransaction>();

    /// <summary>Gets the drafts of the utilities of the "Tools" section.</summary>
    public DbSet<Domain.Tools.ToolDocument> ToolDocuments => Set<Domain.Tools.ToolDocument>();

    /// <summary>Gets the consignment agreements.</summary>
    public DbSet<Domain.ConsignmentStock.ConsignmentAgreement> ConsignmentAgreements => Set<Domain.ConsignmentStock.ConsignmentAgreement>();

    /// <summary>Gets the consignment lot positions.</summary>
    public DbSet<Domain.ConsignmentStock.ConsignmentLotPosition> ConsignmentLotPositions => Set<Domain.ConsignmentStock.ConsignmentLotPosition>();

    /// <summary>Gets the consumption declarations.</summary>
    public DbSet<Domain.ConsignmentStock.ConsignmentDeclaration> ConsignmentDeclarations => Set<Domain.ConsignmentStock.ConsignmentDeclaration>();

    /// <summary>Gets the consignment register entries.</summary>
    public DbSet<Domain.ConsignmentStock.ConsignmentRegisterEntry> ConsignmentRegisterEntries => Set<Domain.ConsignmentStock.ConsignmentRegisterEntry>();

    /// <summary>Gets the inventory optimization policies.</summary>
    public DbSet<Domain.InventoryOptimization.OptimizationPolicy> OptimizationPolicies => Set<Domain.InventoryOptimization.OptimizationPolicy>();

    /// <summary>Gets the ABC/XYZ classifications.</summary>
    public DbSet<Domain.InventoryOptimization.AbcXyzClassification> AbcXyzClassifications => Set<Domain.InventoryOptimization.AbcXyzClassification>();

    /// <summary>Gets the seasonal indices.</summary>
    public DbSet<Domain.InventoryOptimization.SeasonalIndex> SeasonalIndices => Set<Domain.InventoryOptimization.SeasonalIndex>();

    /// <summary>Gets the safety stock calculations.</summary>
    public DbSet<Domain.InventoryOptimization.SafetyStockCalculation> SafetyStockCalculations => Set<Domain.InventoryOptimization.SafetyStockCalculation>();

    /// <summary>Gets the inter-branch transfer suggestions.</summary>
    public DbSet<Domain.InventoryOptimization.TransferSuggestion> TransferSuggestions => Set<Domain.InventoryOptimization.TransferSuggestion>();

    /// <summary>Gets the executed purchase drafts.</summary>
    public DbSet<Domain.InventoryOptimization.PurchaseDraftExecution> PurchaseDraftExecutions => Set<Domain.InventoryOptimization.PurchaseDraftExecution>();

    /// <summary>Gets the purchasing consortia.</summary>
    public DbSet<Domain.InventoryOptimization.PurchasingConsortium> PurchasingConsortia => Set<Domain.InventoryOptimization.PurchasingConsortium>();

    /// <summary>Gets the consortium members.</summary>
    public DbSet<Domain.InventoryOptimization.ConsortiumMember> ConsortiumMembers => Set<Domain.InventoryOptimization.ConsortiumMember>();

    /// <summary>Gets the consortium price breaks.</summary>
    public DbSet<Domain.InventoryOptimization.ConsortiumPriceBreak> ConsortiumPriceBreaks => Set<Domain.InventoryOptimization.ConsortiumPriceBreak>();

    /// <summary>Gets the consortium runs.</summary>
    public DbSet<Domain.InventoryOptimization.ConsortiumRun> ConsortiumRuns => Set<Domain.InventoryOptimization.ConsortiumRun>();

    /// <summary>Gets the consortium run lines.</summary>
    public DbSet<Domain.InventoryOptimization.ConsortiumRunLine> ConsortiumRunLines => Set<Domain.InventoryOptimization.ConsortiumRunLine>();

    /// <summary>Gets the consortium cost allocations.</summary>
    public DbSet<Domain.InventoryOptimization.ConsortiumAllocation> ConsortiumAllocations => Set<Domain.InventoryOptimization.ConsortiumAllocation>();

    /// <summary>Gets the survey rules of customer satisfaction.</summary>
    public DbSet<Domain.CustomerSatisfaction.SurveyTemplate> SurveyTemplates => Set<Domain.CustomerSatisfaction.SurveyTemplate>();

    /// <summary>Gets the survey invitations.</summary>
    public DbSet<Domain.CustomerSatisfaction.SurveyDispatch> SurveyDispatches => Set<Domain.CustomerSatisfaction.SurveyDispatch>();

    /// <summary>Gets the survey opt-outs.</summary>
    public DbSet<Domain.CustomerSatisfaction.SurveyOptOut> SurveyOptOuts => Set<Domain.CustomerSatisfaction.SurveyOptOut>();

    /// <summary>Gets the survey answers.</summary>
    public DbSet<Domain.CustomerSatisfaction.SurveyResponse> SurveyResponses => Set<Domain.CustomerSatisfaction.SurveyResponse>();

    /// <summary>Gets the recovery cases of detractors.</summary>
    public DbSet<Domain.CustomerSatisfaction.DetractorRecoveryCase> DetractorRecoveryCases => Set<Domain.CustomerSatisfaction.DetractorRecoveryCase>();

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.OnModelCreating(builder);
        IdentityTables.Configure(builder);
        _ = builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        QueryFilterBuilder.Apply(builder, this);
        NamingConventions.ApplySnakeCaseColumns(builder);
    }

    /// <inheritdoc/>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);
        _ = configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        _ = configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }
}
