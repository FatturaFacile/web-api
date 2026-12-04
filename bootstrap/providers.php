<?php

use App\Providers\AppServiceProvider;
use App\Providers\CookieAuthenticationServiceProvider;
use App\Providers\HttpsServiceProvider;
use Enterprise\AiGateway\Providers\AiGatewayServiceProvider;
use Enterprise\AuditLedger\Providers\AuditLedgerServiceProvider;
use Enterprise\EventBus\Providers\EventBusServiceProvider;
use Enterprise\FeatureFlags\Providers\FeatureFlagsServiceProvider;
use Enterprise\Foundation\Providers\EnterpriseFoundationServiceProvider;
use Enterprise\MultiTenant\Providers\MultiTenantServiceProvider;
use Enterprise\OpenApi\Providers\OpenApiServiceProvider;
use Modules\Academy\Providers\AcademyServiceProvider;
use Modules\AccountsPayable\Providers\AccountsPayableServiceProvider;
use Modules\AdventureParks\Providers\AdventureParksServiceProvider;
use Modules\AgentCommissions\Providers\AgentCommissionsServiceProvider;
use Modules\AiCognitive\Providers\AiCognitiveServiceProvider;
use Modules\AiGovernance\Providers\AiGovernanceServiceProvider;
use Modules\AiOrchestrator\Providers\AiOrchestratorServiceProvider;
use Modules\AnalyticalAccounting\Providers\AnalyticalAccountingServiceProvider;
use Modules\Analytics\Providers\AnalyticsServiceProvider;
use Modules\AnalyticsDss\Providers\AnalyticsDssServiceProvider;
use Modules\ArtisanalGelato\Providers\ArtisanalGelatoServiceProvider;
use Modules\ArubaEInvoicing\Providers\ArubaEInvoicingServiceProvider;
use Modules\AssetManagement\Providers\AssetManagementServiceProvider;
use Modules\Assistant\Providers\AssistantServiceProvider;
use Modules\Associations\Providers\AssociationsServiceProvider;
use Modules\AttendanceTracking\Providers\AttendanceTrackingServiceProvider;
use Modules\Beekeeping\Providers\BeekeepingServiceProvider;
use Modules\BillsPortfolio\Providers\BillsPortfolioServiceProvider;
use Modules\BondedWarehouses\Providers\BondedWarehousesServiceProvider;
use Modules\Budgeting\Providers\BudgetingServiceProvider;
use Modules\BulkOperations\Providers\BulkOperationsServiceProvider;
use Modules\BusinessIntelligence\Providers\BusinessIntelligenceServiceProvider;
use Modules\CertifiedMailNlpGateway\Providers\CertifiedMailNlpGatewayServiceProvider;
use Modules\Childcare\Providers\ChildcareServiceProvider;
use Modules\Cmms\Providers\CmmsServiceProvider;
use Modules\Collaboration\Providers\CollaborationServiceProvider;
use Modules\CollaborationWorkspace\Providers\CollaborationWorkspaceServiceProvider;
use Modules\CollectionRemittances\Providers\CollectionRemittancesServiceProvider;
use Modules\Communication\Providers\CommunicationServiceProvider;
use Modules\Configurator\Providers\ConfiguratorServiceProvider;
use Modules\ConsignmentStock\Providers\ConsignmentStockServiceProvider;
use Modules\ConstructionTrades\Providers\ConstructionTradesServiceProvider;
use Modules\Contracts\Providers\ContractsServiceProvider;
use Modules\Controlling\Providers\ControllingServiceProvider;
use Modules\ConversationalPortalAiBot\Providers\ConversationalPortalAiBotServiceProvider;
use Modules\Copilot\Providers\CopilotServiceProvider;
use Modules\CorporateConventions\Providers\CorporateConventionsServiceProvider;
use Modules\CorporateGroup\Providers\CorporateGroupServiceProvider;
use Modules\CorporateInsurance\Providers\CorporateInsuranceServiceProvider;
use Modules\CpqConfigurator\Providers\CpqConfiguratorServiceProvider;
use Modules\CreditManagement\Providers\CreditManagementServiceProvider;
use Modules\CrisisMonitoring\Providers\CrisisMonitoringServiceProvider;
use Modules\CRM\Providers\CRMServiceProvider;
use Modules\CustomerSatisfaction\Providers\CustomerSatisfactionServiceProvider;
use Modules\CustomFields\Providers\CustomFieldsServiceProvider;
use Modules\Customs\Providers\CustomsServiceProvider;
use Modules\CuttingOptimizer\Providers\CuttingOptimizerServiceProvider;
use Modules\DairyCheeseManufacturing\Providers\DairyCheeseManufacturingServiceProvider;
use Modules\DangerousGoods\Providers\DangerousGoodsServiceProvider;
use Modules\DataExport\Providers\DataExportServiceProvider;
use Modules\DataMigration\Providers\DataMigrationServiceProvider;
use Modules\DataResidency\Providers\DataResidencyServiceProvider;
use Modules\DebtAndLeasing\Providers\DebtAndLeasingServiceProvider;
use Modules\DebtCollection\Providers\DebtCollectionServiceProvider;
use Modules\DigitalPreservation\Providers\DigitalPreservationServiceProvider;
use Modules\Distribution\Providers\DistributionServiceProvider;
use Modules\DockScheduling\Providers\DockSchedulingServiceProvider;
use Modules\Documents\Providers\DocumentsServiceProvider;
use Modules\DocumentTrust\Providers\DocumentTrustServiceProvider;
use Modules\DownPayments\Providers\DownPaymentsServiceProvider;
use Modules\DynamicMultiCurrencyPricing\Providers\DynamicMultiCurrencyPricingServiceProvider;
use Modules\EDocumentNetworks\Providers\EDocumentNetworksServiceProvider;
use Modules\ElectronicSignature\Providers\ElectronicSignatureServiceProvider;
use Modules\ElectronicsRepair\Providers\ElectronicsRepairServiceProvider;
use Modules\EquineVertical\Providers\EquineVerticalServiceProvider;
use Modules\Esterometro\Providers\EsterometroServiceProvider;
use Modules\Events\Providers\EventsServiceProvider;
use Modules\ExpenseManagement\Providers\ExpenseManagementServiceProvider;
use Modules\EyewearManufacturing\Providers\EyewearManufacturingServiceProvider;
use Modules\Facility\Providers\FacilityServiceProvider;
use Modules\FiduciaryPortal\Providers\FiduciaryPortalServiceProvider;
use Modules\FiscalEngine\Providers\FiscalEngineServiceProvider;
use Modules\FiscalPrinters\Providers\FiscalPrintersServiceProvider;
use Modules\FiscalRetail\Providers\FiscalRetailServiceProvider;
use Modules\Fleet\Providers\FleetServiceProvider;
use Modules\Forecasting\Providers\ForecastingServiceProvider;
use Modules\ForeignVatRefund\Providers\ForeignVatRefundServiceProvider;
use Modules\FranchiseNetwork\Providers\FranchiseNetworkServiceProvider;
use Modules\FxHedgingTreasury\Providers\FxHedgingTreasuryServiceProvider;
use Modules\GdoTradeTerms\Providers\GdoTradeTermsServiceProvider;
use Modules\GeneralLedger\Providers\GeneralLedgerServiceProvider;
use Modules\GoodsReceiving\Providers\GoodsReceivingServiceProvider;
use Modules\Governance\Providers\GovernanceServiceProvider;
use Modules\GrantsInnovation\Providers\GrantsInnovationServiceProvider;
use Modules\GreenCare\Providers\GreenCareServiceProvider;
use Modules\GroupConsolidation\Providers\GroupConsolidationServiceProvider;
use Modules\HealthExpenses\Providers\HealthExpensesServiceProvider;
use Modules\Hospitality\Providers\HospitalityServiceProvider;
use Modules\Hse\Providers\HseServiceProvider;
use Modules\HumanResources\Providers\HumanResourcesServiceProvider;
use Modules\IndustrialCostAccounting\Providers\IndustrialCostAccountingServiceProvider;
use Modules\IndustrialEam\Providers\IndustrialEamServiceProvider;
use Modules\IndustrialIot\Providers\IndustrialIotServiceProvider;
use Modules\IndustrialLaundry\Providers\IndustrialLaundryServiceProvider;
use Modules\Integrations\Providers\IntegrationsServiceProvider;
use Modules\IntellectualProperty\Providers\IntellectualPropertyServiceProvider;
use Modules\Intercompany\Providers\IntercompanyServiceProvider;
use Modules\InternationalTaxEngine\Providers\InternationalTaxEngineServiceProvider;
use Modules\Intrastat\Providers\IntrastatServiceProvider;
use Modules\Inventory\Providers\InventoryServiceProvider;
use Modules\Invoicing\Providers\InvoicingServiceProvider;
use Modules\ItalianPayroll\Providers\ItalianPayrollServiceProvider;
use Modules\ItalianVat\Providers\ItalianVatServiceProvider;
use Modules\JobCostAllocation\Providers\JobCostAllocationServiceProvider;
use Modules\KpiDashboards\Providers\KpiDashboardsServiceProvider;
use Modules\LeaseAccounting\Providers\LeaseAccountingServiceProvider;
use Modules\LeaveManagement\Providers\LeaveManagementServiceProvider;
use Modules\LiquidityPlanning\Providers\LiquidityPlanningServiceProvider;
use Modules\Logistics\Providers\LogisticsServiceProvider;
use Modules\Manufacturing\Providers\ManufacturingServiceProvider;
use Modules\ManufacturingCosting\Providers\ManufacturingCostingServiceProvider;
use Modules\MarketingAutomation\Providers\MarketingAutomationServiceProvider;
use Modules\Marketplace\Providers\MarketplaceServiceProvider;
use Modules\MasterDataManagement\Providers\MasterDataManagementServiceProvider;
use Modules\MasterProductionSchedule\Providers\MasterProductionScheduleServiceProvider;
use Modules\McpServer\Providers\McpServerServiceProvider;
use Modules\MrpPlanning\Providers\MrpPlanningServiceProvider;
use Modules\MultiBranch\Providers\MultiBranchServiceProvider;
use Modules\MultiCountryTaxEngine\Providers\MultiCountryTaxEngineServiceProvider;
use Modules\MultiEchelonInventory\Providers\MultiEchelonInventoryServiceProvider;
use Modules\NotaryVertical\Providers\NotaryVerticalServiceProvider;
use Modules\NutritionPractice\Providers\NutritionPracticeServiceProvider;
use Modules\Observability\Providers\ObservabilityServiceProvider;
use Modules\OcrExtraction\Providers\OcrExtractionServiceProvider;
use Modules\OliveMillAndGrainMill\Providers\OliveMillServiceProvider;
use Modules\OmnichannelMessaging\Providers\OmnichannelMessagingServiceProvider;
use Modules\OpenApiInvoice\Providers\OpenApiInvoiceServiceProvider;
use Modules\OutpatientSurgeryClinic\Providers\OutpatientSurgeryClinicServiceProvider;
use Modules\PackagingCompliance\Providers\PackagingComplianceServiceProvider;
use Modules\PagoPaEbillHub\Providers\PagoPaEbillHubServiceProvider;
use Modules\PassengerTransport\Providers\PassengerTransportServiceProvider;
use Modules\Payroll\Providers\PayrollServiceProvider;
use Modules\Planning\Providers\PlanningServiceProvider;
use Modules\Platform\Identity\Providers\IdentityServiceProvider;
use Modules\Platform\Providers\PlatformServiceProvider;
use Modules\PlatformScalability\Providers\PlatformScalabilityServiceProvider;
use Modules\Plm\Providers\PlmServiceProvider;
use Modules\PluginMarketplace\Providers\PluginMarketplaceServiceProvider;
use Modules\PoolWellness\Providers\PoolWellnessServiceProvider;
use Modules\PosTerminal\Providers\PosTerminalServiceProvider;
use Modules\PracticeManagement\Providers\PracticeManagementServiceProvider;
use Modules\Pricing\Providers\PricingServiceProvider;
use Modules\PrintDesigner\Providers\PrintDesignerServiceProvider;
use Modules\PrivateSchoolManagement\Providers\PrivateSchoolManagementServiceProvider;
use Modules\PrivateSecurityVigilance\Providers\PrivateSecurityVigilanceServiceProvider;
use Modules\Procurement\Providers\ProcurementServiceProvider;
use Modules\ProductCatalog\Providers\ProductCatalogServiceProvider;
use Modules\ProjectPortfolio\Providers\ProjectPortfolioServiceProvider;
use Modules\Projects\Providers\ProjectsServiceProvider;
use Modules\PublicAdministration\Providers\PublicAdministrationServiceProvider;
use Modules\Quality\Providers\QualityServiceProvider;
use Modules\QualityInspection\Providers\QualityInspectionServiceProvider;
use Modules\QualityMaintenance\Providers\QualityMaintenanceServiceProvider;
use Modules\Quoting\Providers\QuotingServiceProvider;
use Modules\Rebates\Providers\RebatesServiceProvider;
use Modules\ResourcePlanning\Providers\ResourcePlanningServiceProvider;
use Modules\ReturnableTransportItems\Providers\ReturnableTransportItemsServiceProvider;
use Modules\Returns\Providers\ReturnsServiceProvider;
use Modules\RmaEngine\Providers\RmaEngineServiceProvider;
use Modules\SalesBoundedContext\Providers\SalesBoundedContextServiceProvider;
use Modules\SandboxProvisioning\Providers\SandboxProvisioningServiceProvider;
use Modules\ScrapMetalTrading\Providers\ScrapMetalTradingServiceProvider;
use Modules\SDI\Providers\SdiServiceProvider;
use Modules\ServiceManagement\Providers\ServiceManagementServiceProvider;
use Modules\ShiftPlanning\Providers\ShiftPlanningServiceProvider;
use Modules\SiemAccessLogs\Providers\SiemAccessLogsServiceProvider;
use Modules\SkiOutdoorSchool\Providers\SkiOutdoorSchoolServiceProvider;
use Modules\SoftwareMspOperations\Providers\SoftwareMspOperationsServiceProvider;
use Modules\SolarOm\Providers\SolarOmServiceProvider;
use Modules\StatisticalSurveys\Providers\StatisticalSurveysServiceProvider;
use Modules\StatutoryFinancials\Providers\StatutoryFinancialsServiceProvider;
use Modules\StrategicFinancialPlanning\Providers\StrategicFinancialPlanningServiceProvider;
use Modules\Subcontracting\Providers\SubcontractingServiceProvider;
use Modules\SubscriptionBilling\Providers\SubscriptionBillingServiceProvider;
use Modules\SupplierCatalog\Providers\SupplierCatalogServiceProvider;
use Modules\SupplierMaster\Providers\SupplierMasterServiceProvider;
use Modules\SupplierPortal\Providers\SupplierPortalServiceProvider;
use Modules\Sustainability\Providers\SustainabilityServiceProvider;
use Modules\SwissEbill\Providers\SwissEbillServiceProvider;
use Modules\SwissFiscal\Providers\SwissFiscalServiceProvider;
use Modules\SwissVat\Providers\SwissVatServiceProvider;
use Modules\TalentLearning\Providers\TalentLearningServiceProvider;
use Modules\TaxPaymentCompliance\Providers\TaxPaymentComplianceServiceProvider;
use Modules\TenderManagement\Providers\TenderManagementServiceProvider;
use Modules\TimeTravel\Providers\TimeTravelServiceProvider;
use Modules\TransferPricing\Providers\TransferPricingServiceProvider;
use Modules\Transportation\Providers\TransportationServiceProvider;
use Modules\TravelExpense\Providers\TravelExpenseServiceProvider;
use Modules\Treasury\Currency\Providers\CurrencyServiceProvider;
use Modules\Treasury\Providers\TreasuryServiceProvider;
use Modules\UniversalBankStatementImporter\Providers\UniversalBankStatementImporterServiceProvider;
use Modules\UniversitySis\Providers\UniversitySisServiceProvider;
use Modules\VanSalesAndFieldForce\Providers\VanSalesAndFieldForceServiceProvider;
use Modules\Visitors\Providers\VisitorsServiceProvider;
use Modules\VoiceAssistants\Providers\VoiceAssistantsServiceProvider;
use Modules\WithholdingRecipients\Providers\WithholdingRecipientsServiceProvider;
use Modules\Wms\Providers\WmsServiceProvider;
use Modules\Workflow\Providers\WorkflowServiceProvider;
use Modules\Workshop\Providers\WorkshopServiceProvider;
use Modules\WorkshopTireShop\Providers\WorkshopTireShopServiceProvider;
use Modules\WorkspaceSync\Providers\WorkspaceSyncServiceProvider;

return [
    AppServiceProvider::class,
    HttpsServiceProvider::class,
    CookieAuthenticationServiceProvider::class,
    EnterpriseFoundationServiceProvider::class,
    MultiTenantServiceProvider::class,
    AuditLedgerServiceProvider::class,
    AiGatewayServiceProvider::class,
    EventBusServiceProvider::class,
    FeatureFlagsServiceProvider::class,
    OpenApiServiceProvider::class,
    WorkflowServiceProvider::class,
    ProcurementServiceProvider::class,
    InventoryServiceProvider::class,
    ProjectsServiceProvider::class,
    GeneralLedgerServiceProvider::class,
    TreasuryServiceProvider::class,
    CurrencyServiceProvider::class,
    InvoicingServiceProvider::class,
    CRMServiceProvider::class,
    AssetManagementServiceProvider::class,
    HumanResourcesServiceProvider::class,
    PayrollServiceProvider::class,
    ServiceManagementServiceProvider::class,
    SubscriptionBillingServiceProvider::class,
    ManufacturingServiceProvider::class,
    SdiServiceProvider::class,
    AssociationsServiceProvider::class,
    CustomsServiceProvider::class,
    FiscalRetailServiceProvider::class,
    HealthExpensesServiceProvider::class,
    DataExportServiceProvider::class,
    IntegrationsServiceProvider::class,
    CommunicationServiceProvider::class,
    AnalyticsServiceProvider::class,
    DocumentTrustServiceProvider::class,
    DocumentsServiceProvider::class,
    ContractsServiceProvider::class,
    AssistantServiceProvider::class,
    CopilotServiceProvider::class,
    AcademyServiceProvider::class,
    EDocumentNetworksServiceProvider::class,
    WorkspaceSyncServiceProvider::class,
    WorkshopServiceProvider::class,
    ConstructionTradesServiceProvider::class,
    ChildcareServiceProvider::class,
    PracticeManagementServiceProvider::class,
    HospitalityServiceProvider::class,
    VisitorsServiceProvider::class,
    IntrastatServiceProvider::class,
    QualityServiceProvider::class,
    GovernanceServiceProvider::class,
    TravelExpenseServiceProvider::class,
    ConfiguratorServiceProvider::class,
    SupplierPortalServiceProvider::class,
    FacilityServiceProvider::class,
    LeaseAccountingServiceProvider::class,
    SustainabilityServiceProvider::class,
    FleetServiceProvider::class,
    CreditManagementServiceProvider::class,
    TalentLearningServiceProvider::class,
    PlanningServiceProvider::class,
    BudgetingServiceProvider::class,
    ControllingServiceProvider::class,
    AnalyticalAccountingServiceProvider::class,
    BusinessIntelligenceServiceProvider::class,
    MarketplaceServiceProvider::class,
    RebatesServiceProvider::class,
    PricingServiceProvider::class,
    EventsServiceProvider::class,
    PlmServiceProvider::class,
    PlatformServiceProvider::class,
    IdentityServiceProvider::class,
    CollaborationServiceProvider::class,
    ReturnsServiceProvider::class,
    WmsServiceProvider::class,
    TransportationServiceProvider::class,
    LogisticsServiceProvider::class,
    CorporateGroupServiceProvider::class,
    DigitalPreservationServiceProvider::class,
    ForecastingServiceProvider::class,
    OcrExtractionServiceProvider::class,
    AnalyticsDssServiceProvider::class,
    KpiDashboardsServiceProvider::class,
    ItalianPayrollServiceProvider::class,
    QuotingServiceProvider::class,
    SwissFiscalServiceProvider::class,
    ShiftPlanningServiceProvider::class,
    AiCognitiveServiceProvider::class,
    HseServiceProvider::class,
    MrpPlanningServiceProvider::class,
    MasterProductionScheduleServiceProvider::class,
    ResourcePlanningServiceProvider::class,
    ItalianVatServiceProvider::class,
    AccountsPayableServiceProvider::class,
    AdventureParksServiceProvider::class,
    LiquidityPlanningServiceProvider::class,
    SwissVatServiceProvider::class,
    LeaveManagementServiceProvider::class,
    MarketingAutomationServiceProvider::class,
    AgentCommissionsServiceProvider::class,
    WithholdingRecipientsServiceProvider::class,
    DairyCheeseManufacturingServiceProvider::class,
    BeekeepingServiceProvider::class,
    DebtCollectionServiceProvider::class,
    ExpenseManagementServiceProvider::class,
    ProjectPortfolioServiceProvider::class,
    TenderManagementServiceProvider::class,
    GdoTradeTermsServiceProvider::class,
    IndustrialLaundryServiceProvider::class,
    StatutoryFinancialsServiceProvider::class,
    PassengerTransportServiceProvider::class,
    CustomerSatisfactionServiceProvider::class,
    SubcontractingServiceProvider::class,
    DownPaymentsServiceProvider::class,
    EsterometroServiceProvider::class,
    FranchiseNetworkServiceProvider::class,
    DistributionServiceProvider::class,
    CorporateConventionsServiceProvider::class,
    ProductCatalogServiceProvider::class,
    DataMigrationServiceProvider::class,
    FiduciaryPortalServiceProvider::class,
    SwissEbillServiceProvider::class,
    ForeignVatRefundServiceProvider::class,
    ObservabilityServiceProvider::class,
    PlatformScalabilityServiceProvider::class,
    OmnichannelMessagingServiceProvider::class,
    RmaEngineServiceProvider::class,
    DockSchedulingServiceProvider::class,
    CollaborationWorkspaceServiceProvider::class,
    SandboxProvisioningServiceProvider::class,
    TimeTravelServiceProvider::class,
    GreenCareServiceProvider::class,
    CrisisMonitoringServiceProvider::class,
    BondedWarehousesServiceProvider::class,
    OliveMillServiceProvider::class,
    SkiOutdoorSchoolServiceProvider::class,
    EyewearManufacturingServiceProvider::class,
    ElectronicsRepairServiceProvider::class,
    EquineVerticalServiceProvider::class,
    StatisticalSurveysServiceProvider::class,
    NotaryVerticalServiceProvider::class,
    NutritionPracticeServiceProvider::class,
    McpServerServiceProvider::class,
    GoodsReceivingServiceProvider::class,
    AiGovernanceServiceProvider::class,
    PrintDesignerServiceProvider::class,
    VoiceAssistantsServiceProvider::class,
    IntellectualPropertyServiceProvider::class,
    IndustrialCostAccountingServiceProvider::class,
    ManufacturingCostingServiceProvider::class,
    GroupConsolidationServiceProvider::class,
    CorporateInsuranceServiceProvider::class,
    QualityInspectionServiceProvider::class,
    UniversalBankStatementImporterServiceProvider::class,
    CmmsServiceProvider::class,
    PublicAdministrationServiceProvider::class,
    InternationalTaxEngineServiceProvider::class,
    CertifiedMailNlpGatewayServiceProvider::class,
    ConversationalPortalAiBotServiceProvider::class,
    SoftwareMspOperationsServiceProvider::class,
    PrivateSecurityVigilanceServiceProvider::class,
    OutpatientSurgeryClinicServiceProvider::class,
    SiemAccessLogsServiceProvider::class,
    PagoPaEbillHubServiceProvider::class,
    UniversitySisServiceProvider::class,
    AttendanceTrackingServiceProvider::class,
    DangerousGoodsServiceProvider::class,
    PackagingComplianceServiceProvider::class,
    ConsignmentStockServiceProvider::class,
    ReturnableTransportItemsServiceProvider::class,
    MultiBranchServiceProvider::class,
    JobCostAllocationServiceProvider::class,
    TaxPaymentComplianceServiceProvider::class,
    DynamicMultiCurrencyPricingServiceProvider::class,
    CollectionRemittancesServiceProvider::class,
    BillsPortfolioServiceProvider::class,
    IndustrialEamServiceProvider::class,
    FiscalEngineServiceProvider::class,
    TransferPricingServiceProvider::class,
    DebtAndLeasingServiceProvider::class,
    FxHedgingTreasuryServiceProvider::class,
    StrategicFinancialPlanningServiceProvider::class,
    GrantsInnovationServiceProvider::class,
    CustomFieldsServiceProvider::class,
    BulkOperationsServiceProvider::class,
    AiOrchestratorServiceProvider::class,
    MasterDataManagementServiceProvider::class,
    SupplierMasterServiceProvider::class,
    MultiEchelonInventoryServiceProvider::class,
    FiscalPrintersServiceProvider::class,
    OpenApiInvoiceServiceProvider::class,
    ArubaEInvoicingServiceProvider::class,
    CuttingOptimizerServiceProvider::class,
    SupplierCatalogServiceProvider::class,
    SolarOmServiceProvider::class,
    PoolWellnessServiceProvider::class,
    ElectronicSignatureServiceProvider::class,
    IntercompanyServiceProvider::class,
    DataResidencyServiceProvider::class,
    ArtisanalGelatoServiceProvider::class,
    CpqConfiguratorServiceProvider::class,
    VanSalesAndFieldForceServiceProvider::class,
    SalesBoundedContextServiceProvider::class,
    PosTerminalServiceProvider::class,
    ScrapMetalTradingServiceProvider::class,
    MultiCountryTaxEngineServiceProvider::class,
    PrivateSchoolManagementServiceProvider::class,
    QualityMaintenanceServiceProvider::class,
    IndustrialIotServiceProvider::class,
    PluginMarketplaceServiceProvider::class,
    WorkshopTireShopServiceProvider::class,
];
