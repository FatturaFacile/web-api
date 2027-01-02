// <copyright file="ApplicationLayerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AnalyticalAccounting;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.AnalyticsDss;
using FatturaFacile.Application.ArtisanalGelato;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.AssetManagement;
using FatturaFacile.Application.Assistant;
using FatturaFacile.Application.Associations;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Banking;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.BillsPortfolio;
using FatturaFacile.Application.BondedWarehouses;
using FatturaFacile.Application.Budgeting;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Buying;
using FatturaFacile.Application.Catalog;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Clm;
using FatturaFacile.Application.Cmms;
using FatturaFacile.Application.Collaboration;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.CollectionRemittances;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.ConsignmentStock;
using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.ContractAuthoring;
using FatturaFacile.Application.ContractRegister;
using FatturaFacile.Application.Controlling;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.CreditManagement;
using FatturaFacile.Application.Crm;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Customs;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Application.Dashboard;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.DataMigration;
using FatturaFacile.Application.DebtCollection;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.DockScheduling;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.DownPayments;
using FatturaFacile.Application.Ecommerce;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.FiscalEngine;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Forecasting;
using FatturaFacile.Application.FxHedging;
using FatturaFacile.Application.GoodsReceiving;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.HealthExpenses;
using FatturaFacile.Application.HumanResources;
using FatturaFacile.Application.Iam;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Application.IndustrialCosting;
using FatturaFacile.Application.Integrations;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Inventory;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.InventoryOptimization;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.KpiDashboards;
using FatturaFacile.Application.LeaseAccounting;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.LiquidityPlanning;
using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Application.ManufacturingCosting;
using FatturaFacile.Application.ManufacturingMes;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.MasterData;
using FatturaFacile.Application.MasterSchedule;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.MrpPlanning;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Application.MrpPlanning.Schedule;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Application.MultiCountryTaxEngine;
using FatturaFacile.Application.Observability;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Operations.Alerts;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.PlatformScalability;
using FatturaFacile.Application.Plm;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Pricing;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Privacy.Compliance;
using FatturaFacile.Application.Privacy.Governance;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.ProductionMasterData;
using FatturaFacile.Application.ProductionOrders;
using FatturaFacile.Application.ProductionPlanning;
using FatturaFacile.Application.ProjectManagement;
using FatturaFacile.Application.ProjectManagement.PortfolioPlans;
using FatturaFacile.Application.Purchases;
using FatturaFacile.Application.Quality;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Application.QualityMaintenance;
using FatturaFacile.Application.Quoting;
using FatturaFacile.Application.Rebates;
using FatturaFacile.Application.RecurringContracts;
using FatturaFacile.Application.Reports;
using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Application.ResponsibilityCenters;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Application.Returns;
using FatturaFacile.Application.RmaEngine;
using FatturaFacile.Application.Sales;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Application.Sdi;
using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Application.ShopControl;
using FatturaFacile.Application.ShopFloor;
using FatturaFacile.Application.Siem;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Application.SubscriptionBilling;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Application.SwissEbill;
using FatturaFacile.Application.SwissVat;
using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Application.Tools;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Application.Travel;
using FatturaFacile.Application.Treasury;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Application.Wms;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Instances;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application;

/// <summary>
/// Registration of the Application layer, usable by the Web API and by the WPF client.
/// </summary>
public static class ApplicationLayerRegistration
{
    /// <summary>
    /// Gets the namespaces whose handlers and validators are registered by <see cref="AddApplication"/>. The
    /// desktop-only features of the assembly keep their own registration ("AddApplicationServices").
    /// </summary>
    public static IReadOnlyList<string> RegisteredNamespaces { get; } =
    [
        "FatturaFacile.Application.Academy",
        "FatturaFacile.Application.AdventureParks",
        "FatturaFacile.Application.AgentCommissions",
        "FatturaFacile.Application.AiCognitive",
        "FatturaFacile.Application.AiGovernance",
        "FatturaFacile.Application.ArubaEInvoicing",
        "FatturaFacile.Application.Assistant",
        "FatturaFacile.Application.AiOrchestrator",
        "FatturaFacile.Application.AssetManagement",
        "FatturaFacile.Application.Associations",
        "FatturaFacile.Application.Attendance",
        "FatturaFacile.Application.AuditLedger",
        "FatturaFacile.Application.Banking.Iso20022",
        "FatturaFacile.Application.Banking.Rules",
        "FatturaFacile.Application.Banking.Statements",
        "FatturaFacile.Application.CollectionRemittances",
        "FatturaFacile.Application.Buying.Requisitions",
        "FatturaFacile.Application.BillsPortfolio",
        "FatturaFacile.Application.Budgeting",
        "FatturaFacile.Application.IndustrialCosting",
        "FatturaFacile.Application.Integrations",
        "FatturaFacile.Application.BulkOperations",
        "FatturaFacile.Application.Catalog",
        "FatturaFacile.Application.CreditManagement",
        "FatturaFacile.Application.DebtCollection",
        "FatturaFacile.Application.Crm",
        "FatturaFacile.Application.CustomFields",
        "FatturaFacile.Application.DataMigration",
        "FatturaFacile.Application.Currencies.Exposure",
        "FatturaFacile.Application.Currencies.Rates",
        "FatturaFacile.Application.Currencies.Revaluations",
        "FatturaFacile.Application.Currencies.Settings",
        "FatturaFacile.Application.Currencies.Sync",
        "FatturaFacile.Application.DangerousGoods",
        "FatturaFacile.Application.Dashboard",
        "FatturaFacile.Application.DataExport",
        "FatturaFacile.Application.Outbox",
        "FatturaFacile.Application.PlatformScalability",
        "FatturaFacile.Application.Communication",
        "FatturaFacile.Application.Tools",
        "FatturaFacile.Application.OmnichannelMessaging",
        "FatturaFacile.Application.Collaboration",
        "FatturaFacile.Application.CollaborationWorkspace",
        "FatturaFacile.Application.Governance",
        "FatturaFacile.Application.Siem",
        "FatturaFacile.Application.Observability",
        "FatturaFacile.Application.OpenApiInvoice",
        "FatturaFacile.Application.DocumentManagement",
        "FatturaFacile.Application.DigitalPreservation",
        "FatturaFacile.Application.DocumentTrust",
        "FatturaFacile.Application.DownPayments",
        "FatturaFacile.Application.Ecommerce",
        "FatturaFacile.Application.ElectronicSignature",
        "FatturaFacile.Application.Esterometro",
        "FatturaFacile.Application.ExpenseManagement",
        "FatturaFacile.Application.FiscalEngine",
        "FatturaFacile.Application.FxHedging",
        "FatturaFacile.Application.GoodsReceiving",
        "FatturaFacile.Application.Iam",
        "FatturaFacile.Application.LocalizationAdmin",
        "FatturaFacile.Application.Platform.Notifications",
        "FatturaFacile.Application.Platform.RecycleBin",
        "FatturaFacile.Application.PointOfSale",
        "FatturaFacile.Application.FiscalPrinters",
        "FatturaFacile.Application.FiscalRetail",
        "FatturaFacile.Application.ItalianPayroll",
        "FatturaFacile.Application.Inventory",
        "FatturaFacile.Application.ItalianVat",
        "FatturaFacile.Application.LeaseAccounting",
        "FatturaFacile.Application.Ledger",
        "FatturaFacile.Application.PayrollManagement",
        "FatturaFacile.Application.LiquidityPlanning",
        "FatturaFacile.Application.AnalyticalAccounting",
        "FatturaFacile.Application.Controlling",
        "FatturaFacile.Application.ManufacturingCosting",
        "FatturaFacile.Application.ProductionMasterData",
        "FatturaFacile.Application.Plm",
        "FatturaFacile.Application.ProductionOrders",
        "FatturaFacile.Application.MrpPlanning",
        "FatturaFacile.Application.MasterSchedule",
        "FatturaFacile.Application.ProductionPlanning",
        "FatturaFacile.Application.ShopControl",
        "FatturaFacile.Application.ShopFloor",
        "FatturaFacile.Application.ManufacturingEdge",
        "FatturaFacile.Application.ManufacturingMes",
        "FatturaFacile.Application.Clm",
        "FatturaFacile.Application.Cmms",
        "FatturaFacile.Application.ContractAuthoring",
        "FatturaFacile.Application.ContractRegister",
        "FatturaFacile.Application.Mobile",
        "FatturaFacile.Application.Operations",
        "FatturaFacile.Application.Payables",
        "FatturaFacile.Application.Platform",
        "FatturaFacile.Application.Portal",
        "FatturaFacile.Application.Pricing",
        "FatturaFacile.Application.PrintDesigner",
        "FatturaFacile.Application.OcrExtraction",
        "FatturaFacile.Application.PagoPaEbillHub",
        "FatturaFacile.Application.Customs",
        "FatturaFacile.Application.Intrastat",
        "FatturaFacile.Application.TaxEngine",
        "FatturaFacile.Application.MultiCountryTaxEngine",
        "FatturaFacile.Application.PagoPa",
        "FatturaFacile.Application.ArtisanalGelato",
        "FatturaFacile.Application.Beekeeping",
        "FatturaFacile.Application.BondedWarehouses",
        "FatturaFacile.Application.ConsignmentStock",
        "FatturaFacile.Application.CustomerSatisfaction",
        "FatturaFacile.Application.InventoryOptimization",
        "FatturaFacile.Application.CertifiedMail",
        "FatturaFacile.Application.Childcare",
        "FatturaFacile.Application.HumanResources",
        "FatturaFacile.Application.LeaveManagement",
        "FatturaFacile.Application.Privacy",
        "FatturaFacile.Application.Procurement",
        "FatturaFacile.Application.ProjectManagement",
        "FatturaFacile.Application.Purchases",
        "FatturaFacile.Application.Quality",
        "FatturaFacile.Application.QualityMaintenance",
        "FatturaFacile.Application.Quoting",
        "FatturaFacile.Application.Rebates",
        "FatturaFacile.Application.ReturnableItems",
        "FatturaFacile.Application.SupplierCatalogs",
        "FatturaFacile.Application.RecurringContracts",
        "FatturaFacile.Application.ResourceCapacity",
        "FatturaFacile.Application.Reports",
        "FatturaFacile.Application.Returns",
        "FatturaFacile.Application.RmaEngine",
        "FatturaFacile.Application.SupplierMaster",
        "FatturaFacile.Application.SupplierPortals",
        "FatturaFacile.Application.SupportBootstrap",
        "FatturaFacile.Application.TenantBackups",
        "FatturaFacile.Application.Sales.BillingPlans",
        "FatturaFacile.Application.Sales.BoundedContext",
        "FatturaFacile.Application.Sales.BlanketAgreements",
        "FatturaFacile.Application.Sales.Cpq",
        "FatturaFacile.Application.Sales.CrossBorder",
        "FatturaFacile.Application.Sales.DeliveryNotes",
        "FatturaFacile.Application.Sales.Documents",
        "FatturaFacile.Application.Sales.Invoices",
        "FatturaFacile.Application.Sales.Kpis",
        "FatturaFacile.Application.Sales.Commissions",
        "FatturaFacile.Application.Sales.CreditNotes",
        "FatturaFacile.Application.Sales.DeclarationsOfIntent",
        "FatturaFacile.Application.Sales.NumberingSeries",
        "FatturaFacile.Application.Sales.Orders",
        "FatturaFacile.Application.Sales.PaymentImports",
        "FatturaFacile.Application.Sales.QrBills",
        "FatturaFacile.Application.Sales.Receivables",
        "FatturaFacile.Application.Sales.Reminders",
        "FatturaFacile.Application.Sales.Tax",
        "FatturaFacile.Application.Sales.Pricing",
        "FatturaFacile.Application.Sales.Quotes",
        "FatturaFacile.Application.Sales.Returns",
        "FatturaFacile.Application.Sdi",
        "FatturaFacile.Application.Settings",
        "FatturaFacile.Application.ShiftPlanning",
        "FatturaFacile.Application.SubscriptionBilling",
        "FatturaFacile.Application.SwissEbill",
        "FatturaFacile.Application.SwissFiscal",
        "FatturaFacile.Application.SwissVat.Adjustments",
        "FatturaFacile.Application.SwissVat.Bezugsteuer",
        "FatturaFacile.Application.SwissVat.Returns",
        "FatturaFacile.Application.SwissVat.Setup",
        "FatturaFacile.Application.MultiBranch",
        "FatturaFacile.Application.TaxPayments",
        "FatturaFacile.Application.HealthExpenses",
        "FatturaFacile.Application.Intercompany",
        "FatturaFacile.Application.WithholdingRecipients",
        "FatturaFacile.Application.Translations",
        "FatturaFacile.Application.TransferPricing",
        "FatturaFacile.Application.ResponsibilityCenters",
        "FatturaFacile.Application.StatutoryFinancials",
        "FatturaFacile.Application.Analytics",
        "FatturaFacile.Application.AnalyticsDss",
        "FatturaFacile.Application.BusinessIntelligence",
        "FatturaFacile.Application.Forecasting",
        "FatturaFacile.Application.KpiDashboards",
        "FatturaFacile.Application.MasterData",
        "FatturaFacile.Application.GroupConsolidation",
        "FatturaFacile.Application.CorporateGroup",
        "FatturaFacile.Application.Travel",
        "FatturaFacile.Application.Wms",
        "FatturaFacile.Application.DockScheduling",
        "FatturaFacile.Application.Treasury",
        "FatturaFacile.Application.Workflows",
    ];

    /// <summary>
    /// Registers MediatR (handlers and the logging, validation, idempotency, unit-of-work and outbox behaviors, in this order),
    /// FluentValidation, AutoMapper, the grid engine and the tenancy and RBAC services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional settings.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services, Action<ApplicationOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new ApplicationOptions();
        configure?.Invoke(options);
        var assembly = typeof(ApplicationLayerRegistration).Assembly;

        _ = services.AddAutoMapper(cfg =>
        {
            cfg.LicenseKey = options.AutoMapperLicenseKey;
            cfg.AddProfile<PlatformMappingProfile>();
            cfg.AddProfile<CommunicationMappingProfile>();
            cfg.AddProfile<ToolsMappingProfile>();
            cfg.AddProfile<MasterDataMappingProfile>();
            cfg.AddProfile<MultiBranchMappingProfile>();
            cfg.AddProfile<TransferPricingMappingProfile>();
            cfg.AddProfile<ResponsibilityCentersMappingProfile>();
            cfg.AddProfile<StatutoryFinancialsMappingProfile>();
            cfg.AddProfile<AnalyticsMappingProfile>();
            cfg.AddProfile<AnalyticsDssMappingProfile>();
            cfg.AddProfile<BusinessIntelligenceMappingProfile>();
            cfg.AddProfile<ForecastingMappingProfile>();
            cfg.AddProfile<WorkflowMappingProfile>();
            cfg.AddProfile<WorkflowInstanceMappingProfile>();
            cfg.AddProfile<KpiMappingProfile>();
            cfg.AddProfile<BulkOperationsMappingProfile>();
            cfg.AddProfile<DataExportMappingProfile>();
            cfg.AddProfile<PlatformScaleMappingProfile>();
            cfg.AddProfile<DataMigrationMappingProfile>();
            cfg.AddProfile<IntegrationsMappingProfile>();
            cfg.AddProfile<OpenApiInvoiceMappingProfile>();
            cfg.AddProfile<OmnichannelMappingProfile>();
            cfg.AddProfile<CollaborationMappingProfile>();
            cfg.AddProfile<GovernanceMappingProfile>();
            cfg.AddProfile<IdentityRolesMappingProfile>();
            cfg.AddProfile<CollaborationWorkspaceMappingProfile>();
            cfg.AddProfile<NotificationMappingProfile>();
            cfg.AddProfile<PosMappingProfile>();
            cfg.AddProfile<Associations.Privacy.AssociationPrivacyMappingProfile>();
            cfg.AddProfile<FiscalPrinterMappingProfile>();
            cfg.AddProfile<FiscalRetailMappingProfile>();
            cfg.AddProfile<CustomFieldsMappingProfile>();
            cfg.AddProfile<GroupConsolidationMappingProfile>();
            cfg.AddProfile<CorporateGroupMappingProfile>();
            cfg.AddProfile<MrpMapping>();
            cfg.AddProfile<MpsMapping>();
            cfg.AddProfile<MrpScheduleMapping>();
            cfg.AddProfile<BillsPortfolioMappingProfile>();
            cfg.AddProfile<CollectionRemittancesMappingProfile>();
            cfg.AddProfile<OperationsMappingProfile>();
            cfg.AddProfile<SettingsMappingProfile>();
            cfg.AddProfile<CatalogMappingProfile>();
            cfg.AddProfile<TaxPaymentMappingProfile>();
            cfg.AddProfile<WithholdingRecipientMappingProfile>();
            cfg.AddProfile<HealthExpenseMappingProfile>();
            cfg.AddProfile<IntercompanyMappingProfile>();
            cfg.AddProfile<CrmMappingProfile>();
            cfg.AddProfile<SalesMappingProfile>();
            cfg.AddProfile<InvoicingMappingProfile>();
            cfg.AddProfile<SalesBoundedContextMappingProfile>();
            cfg.AddProfile<PurchasesMappingProfile>();
            cfg.AddProfile<InventoryMappingProfile>();
            cfg.AddProfile<PrivacyGovernanceMappingProfile>();
            cfg.AddProfile<PrivacyComplianceMappingProfile>();
            cfg.AddProfile<IamMappingProfile>();
            cfg.AddProfile<BuyingMappingProfile>();
            cfg.AddProfile<BankingMappingProfile>();
            cfg.AddProfile<F24MappingProfile>();
            cfg.AddProfile<SddMandateMappingProfile>();
            cfg.AddProfile<SddCollectionMappingProfile>();
            cfg.AddProfile<ItalianVatMappingProfile>();
            cfg.AddProfile<SdiMappingProfile>();
            cfg.AddProfile<AiCognitiveMappingProfile>();
            cfg.AddProfile<AuditLedgerMappingProfile>();
            cfg.AddProfile<CreditManagementMappingProfile>();
            cfg.AddProfile<DebtCollectionMappingProfile>();
            cfg.AddProfile<LiquidityPlanningMappingProfile>();
            cfg.AddProfile<AnalyticalAccountingMappingProfile>();
            cfg.AddProfile<ControllingMappingProfile>();
            cfg.AddProfile<ManufacturingCostingMappingProfile>();
            cfg.AddProfile<ProductionMasterDataMappingProfile>();
            cfg.AddProfile<PlmMappingProfile>();
            cfg.AddProfile<ProductionOrderMappingProfile>();
            cfg.AddProfile<ProductionPlanningMappingProfile>();
            cfg.AddProfile<ShopControlMappingProfile>();
            cfg.AddProfile<ShopFloorMappingProfile>();
            cfg.AddProfile<FxHedgingMappingProfile>();
            cfg.AddProfile<AssetManagementMappingProfile>();
            cfg.AddProfile<LeaseAccountingMappingProfile>();
            cfg.AddProfile<BudgetingMappingProfile>();
            cfg.AddProfile<IndustrialCostingMappingProfile>();
            cfg.AddProfile<QualityMappingProfile>();
            cfg.AddProfile<QualityMaintenanceMappingProfile>();
            cfg.AddProfile<CmmsMappingProfile>();
            cfg.AddProfile<ProjectManagementMappingProfile>();
            cfg.AddProfile<AttendanceMappingProfile>();
            cfg.AddProfile<ProjectPortfolioMappingProfile>();
            cfg.AddProfile<HumanResourcesMappingProfile>();
            cfg.AddProfile<LeaveManagementMappingProfile>();
            cfg.AddProfile<TravelMappingProfile>();
            cfg.AddProfile<DmsMappingProfile>();
            cfg.AddProfile<DmsDocumentMappingProfile>();
            cfg.AddProfile<DocumentTrustMappingProfile>();
            cfg.AddProfile<DigitalPreservationMappingProfile>();
            cfg.AddProfile<ExpenseMappingProfile>();
            cfg.AddProfile<SignatureMappingProfile>();
            cfg.AddProfile<PrintDesignerMappingProfile>();
            cfg.AddProfile<OcrExtractionMappingProfile>();
            cfg.AddProfile<ArubaEInvoicingMappingProfile>();
            cfg.AddProfile<PagoPaEbillHubMappingProfile>();
            cfg.AddProfile<CustomsMappingProfile>();
            cfg.AddProfile<DangerousGoodsMappingProfile>();
            cfg.AddProfile<IntrastatMappingProfile>();
            cfg.AddProfile<TaxEngineMappingProfile>();
            cfg.AddProfile<MultiCountryTaxEngineMappingProfile>();
            cfg.AddProfile<PagoPaMappingProfile>();
            cfg.AddProfile<EsterometroMappingProfile>();
            cfg.AddProfile<ArtisanalGelatoMappingProfile>();
            cfg.AddProfile<BeekeepingMappingProfile>();
            cfg.AddProfile<BondedWarehousesMappingProfile>();
            cfg.AddProfile<CertifiedMailMappingProfile>();
            cfg.AddProfile<ChildcareMappingProfile>();
            cfg.AddProfile<PayrollMappingProfile>();
            cfg.AddProfile<ItalianPayrollMappingProfile>();
            cfg.AddProfile<HumanResourcesTimeReportsMappingProfile>();
            cfg.AddProfile<HumanResourcesTimeRulesMappingProfile>();
            cfg.AddProfile<HumanResourcesTimeBankMappingProfile>();
            cfg.AddProfile<ResourceCapacityMappingProfile>();
            cfg.AddProfile<WmsCrossDockMappingProfile>();
            cfg.AddProfile<WmsManifestMappingProfile>();
            cfg.AddProfile<WmsPackingMappingProfile>();
            cfg.AddProfile<WmsPalletMappingProfile>();
            cfg.AddProfile<WmsPickingTaskMappingProfile>();
            cfg.AddProfile<WmsPickingWaveMappingProfile>();
            cfg.AddProfile<WmsScanEventMappingProfile>();
            cfg.AddProfile<WmsShipmentMappingProfile>();
            cfg.AddProfile<SiemMappingProfile>();
            cfg.AddProfile<ObservabilityMappingProfile>();
            cfg.AddProfile<OutboxMappingProfile>();
            cfg.AddProfile<PeriodMappingProfile>();
        });

        _ = services.AddValidatorsFromAssembly(assembly, filter: r => IsRegistered(r.ValidatorType));

        _ = services.AddMediatR(cfg =>
        {
            cfg.LicenseKey = options.MediatRLicenseKey;
            cfg.TypeEvaluator = IsRegistered;
            _ = cfg.RegisterServicesFromAssembly(assembly);
            _ = cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            _ = cfg.AddOpenBehavior(typeof(RequestValidationBehavior<,>));
            _ = cfg.AddOpenBehavior(typeof(IdempotencyBehavior<,>));
            _ = cfg.AddOpenBehavior(typeof(PostingDateGuardBehavior<,>));
            _ = cfg.AddBehavior<IPipelineBehavior<ShipPickListCommand, ShipPickListResultDto>, PreShipmentReleaseBehavior>();
            _ = cfg.AddOpenBehavior(typeof(IntercompanyMirroringBehavior<,>));
            _ = cfg.AddOpenBehavior(typeof(UnitOfWorkBehavior<,>));
            _ = cfg.AddOpenBehavior(typeof(OutboxBehavior<,>));
        });

        _ = services.AddOptions<TenancyOptions>();
        _ = services.AddOutbox();
        _ = services.AddScoped<IGridQuery, GridQuery>();
        _ = services.AddScoped<AlertWriter>();
        _ = services.AddCatalog();
        _ = services.AddConsignmentStock();
        _ = services.AddCustomerSatisfaction();
        _ = services.AddInventoryOptimization();
        _ = services.AddReturnableItems();
        _ = services.AddSupplierCatalogs();
        _ = services.AddCrm();
        _ = services.AddSales();
        _ = services.AddPurchases();
        _ = services.AddPayables();
        _ = services.AddPrivacyGovernance();
        _ = services.AddPrivacyCompliance();
        _ = services.AddIam();
        _ = services.AddBuying();
        _ = services.AddProcurement();
        _ = services.AddLedger();
        _ = services.AddBanking();
        _ = services.AddSwissVat();
        _ = services.AddItalianVat();
        _ = services.AddItalianTax();
        _ = services.AddFiscalEngine();
        _ = services.AddSdi();
        _ = services.AddSwissEbill();
        _ = services.AddAcademy();
        _ = services.AddPlatformAdmin();
        _ = services.AddAgentCommissions();
        _ = services.AddAiCognitive();
        _ = services.AddAiOrchestrator();
        _ = services.AddAiGovernance();
        _ = services.AddMobile();
        _ = services.AddAuditLedger();
        _ = services.AddAdventureParks();
        _ = services.AddInventory();
        _ = services.AddDashboard();
        _ = services.AddDownPayments();
        _ = services.AddEcommerce();
        _ = services.AddRecurringContracts();
        _ = services.AddPricing();
        _ = services.AddGoodsReceiving();
        _ = services.AddQuoting();
        _ = services.AddReports();
        _ = services.AddReturns();
        _ = services.AddRmaEngine();
        _ = services.AddClm();
        _ = services.AddContractAuthoring();
        _ = services.AddContractRegister();
        _ = services.AddSubscriptionBilling();
        _ = services.AddRebates();
        _ = services.AddWms();
        _ = services.AddDockScheduling();
        _ = services.AddTreasury();
        _ = services.AddBillsPortfolio();
        _ = services.AddCollectionRemittances();
        _ = services.AddCreditScoring();
        _ = services.AddCreditMonitoring();
        _ = services.AddCreditInsurance();
        _ = services.AddCreditDunning();
        _ = services.AddDebtCollection();
        _ = services.AddCreditCollection();
        _ = services.AddLiquidityPlanning();
        _ = services.AddAnalyticalAccounting();
        _ = services.AddControlling();
        _ = services.AddManufacturingCosting();
        _ = services.AddProductionMasterData();
        _ = services.AddPlm();
        _ = services.AddProductionOrders();
        _ = services.AddMasterSchedule();
        _ = services.AddMrpPlanning();
        _ = services.AddProductionPlanning();
        _ = services.AddShopControl();
        _ = services.AddShopFloor();
        _ = services.AddManufacturingEdge();
        _ = services.AddQuality();
        _ = services.AddQualityMaintenance();
        _ = services.AddCmms();
        _ = services.AddProjectManagement();
        _ = services.AddAttendance();
        _ = services.AddProjectPortfolioPlans();
        _ = services.AddHumanResources();
        _ = services.AddLeaveManagement();
        _ = services.AddTravelExpense();
        _ = services.AddShiftPlanning();
        _ = services.AddDocumentManagement();
        _ = services.AddDocumentTrust();
        _ = services.AddDigitalPreservation();
        _ = services.AddExpenseManagement();
        _ = services.AddElectronicSignature();
        _ = services.AddEsterometro();
        _ = services.AddPrintDesigner();
        _ = services.AddOcrExtraction();
        _ = services.AddArubaEInvoicing();
        _ = services.AddAssistant();
        _ = services.AddAssociations();
        _ = services.AddPagoPaEbillHub();
        _ = services.AddCustoms();
        _ = services.AddBulkOperations();
        _ = services.AddDataExport();
        _ = services.AddPlatformScale();
        _ = services.AddDataMigration();
        _ = services.AddIntegrations();
        _ = services.AddOpenApiInvoice();
        _ = services.AddOmnichannelMessaging();
        _ = services.AddCollaboration();
        _ = services.AddCollaborationWorkspace();
        _ = services.AddSiem();
        _ = services.AddObservability();
        _ = services.AddCommunication();
        _ = services.AddTools();
        _ = services.AddGovernance();
        _ = services.AddIdentityRoles();
        _ = services.AddLocalizationAdministration();
        _ = services.AddPlatformNotifications();
        _ = services.AddPointOfSale();
        _ = services.AddFiscalPrinters();
        _ = services.AddFiscalRetail();
        Microsoft.Extensions.DependencyInjection.Extensions.ServiceCollectionDescriptorExtensions.TryAddScoped<Abstractions.IImpersonationContext, Iam.Impersonation.NoImpersonation>(services);
        _ = services.AddCustomFields();
        _ = services.AddDangerousGoods();
        _ = services.AddSupplierMaster();
        _ = services.AddSupplierPortals();
        _ = services.AddIntrastat();
        _ = services.AddTaxPayments();
        _ = services.AddWithholdingRecipients();
        _ = services.AddHealthExpenses();
        _ = services.AddIntercompany();
        _ = services.AddMultiBranch();
        _ = services.AddTransferPricing();
        _ = services.AddResponsibilityCenters();
        _ = services.AddStatutoryFinancials();
        _ = services.AddAnalytics();
        _ = services.AddAnalyticsDss();
        _ = services.AddBusinessIntelligence();
        _ = services.AddForecasting();
        _ = services.AddWorkflows();
        _ = services.AddKpiDashboards();
        _ = services.AddMasterData();
        _ = services.AddGroupConsolidation();
        _ = services.AddCorporateGroup();
        _ = services.AddTaxEngine();
        _ = services.AddMultiCountryTaxEngine();
        _ = services.AddPagoPa();
        _ = services.AddArtisanalGelato();
        _ = services.AddBeekeeping();
        _ = services.AddBondedWarehouses();
        _ = services.AddCertifiedMail();
        _ = services.AddChildcare();
        _ = services.AddPayrollModule();
        _ = services.AddResourceCapacity();
        _ = services.AddFxHedging();
        _ = services.AddAssetManagement();
        _ = services.AddLeaseAccounting();
        _ = services.AddBudgeting();
        _ = services.AddIndustrialCosting();
        _ = services.AddTenantBackups();
        _ = services.AddCustomerPortal();
        _ = services.AddInvoiceMatchingPayablesBridge();
        _ = services.AddScoped<IModuleAccessGate, ModuleAccessGate>();
        _ = services.AddScoped<ITenantResolver, TenantResolver>();
        _ = services.AddScoped<ICompanyScopeGuard, CompanyScopeGuard>();
        _ = services.AddScoped<IBranchScopeResolver, BranchScopeResolver>();
        _ = services.AddScoped<ITenantContextResolver, TenantContextResolver>();
        return services;
    }

    /// <summary>
    /// Determines whether a type belongs to the namespaces registered by <see cref="AddApplication"/>.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when the type is registered.</returns>
    public static bool IsRegistered(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        var ns = type.Namespace ?? string.Empty;
        return RegisteredNamespaces.Any(prefix =>
            string.Equals(ns, prefix, StringComparison.Ordinal) || ns.StartsWith(prefix + ".", StringComparison.Ordinal));
    }
}
