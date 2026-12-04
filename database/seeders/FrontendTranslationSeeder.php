<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\AcademyFrontendTranslations;
use Database\Seeders\Translations\AccountsPayableFrontendTranslations;
use Database\Seeders\Translations\AccrualsDeferralsFrontendTranslations;
use Database\Seeders\Translations\AdrLoadFrontendTranslations;
use Database\Seeders\Translations\AdrReachSdsTranslations;
use Database\Seeders\Translations\AdvancedAuthEnterpriseFrontendTranslations;
use Database\Seeders\Translations\AdvancedAuthMfaFrontendTranslations;
use Database\Seeders\Translations\AdventureParksFrontendTranslations;
use Database\Seeders\Translations\AgentCommissionsFrontendTranslations;
use Database\Seeders\Translations\AiCognitiveFrontendTranslations;
use Database\Seeders\Translations\AiForecastingFrontendTranslations;
use Database\Seeders\Translations\AiGovernanceFrontendTranslations;
use Database\Seeders\Translations\AiOrchestratorUiFrontendTranslations;
use Database\Seeders\Translations\AnalyticalAccountingFrontendTranslations;
use Database\Seeders\Translations\Area10DashboardFrontendTranslations;
use Database\Seeders\Translations\ArtisanalGelatoFrontendTranslations;
use Database\Seeders\Translations\ArubaUiFrontendTranslations;
use Database\Seeders\Translations\AttendanceFrontendTranslations;
use Database\Seeders\Translations\AuditLedgerFrontendTranslations;
use Database\Seeders\Translations\AuditTrailFrontendTranslations;
use Database\Seeders\Translations\BankStatementImportCatalogTranslations;
use Database\Seeders\Translations\BankStatementImportUiFrontendTranslations;
use Database\Seeders\Translations\BeekeepingFrontendTranslations;
use Database\Seeders\Translations\BillsPortfolioFrontendTranslations;
use Database\Seeders\Translations\BomManagementFrontendTranslations;
use Database\Seeders\Translations\BondedWarehousesFrontendTranslations;
use Database\Seeders\Translations\BudgetingSpendControlFrontendTranslations;
use Database\Seeders\Translations\BulkOperationsCatalogTranslations;
use Database\Seeders\Translations\BulkOperationsUiFrontendTranslations;
use Database\Seeders\Translations\CarrierConnectionsFrontendTranslations;
use Database\Seeders\Translations\CertifiedMailFrontendTranslations;
use Database\Seeders\Translations\ClmContractsFrontendTranslations;
use Database\Seeders\Translations\CmmsTranslations;
use Database\Seeders\Translations\CollaborationWorkspaceTranslations;
use Database\Seeders\Translations\CollaborationWorkspaceUiFrontendTranslations;
use Database\Seeders\Translations\CollectionRemittancesFrontendTranslations;
use Database\Seeders\Translations\CommunicationTemplatesFrontendTranslations;
use Database\Seeders\Translations\ConsignmentStockTranslations;
use Database\Seeders\Translations\CopilotFrontendTranslations;
use Database\Seeders\Translations\CorporateConventionsFrontendTranslations;
use Database\Seeders\Translations\CorporateInsuranceFrontendTranslations;
use Database\Seeders\Translations\CpqConfiguratorFrontendTranslations;
use Database\Seeders\Translations\CpqQuotesFrontendTranslations;
use Database\Seeders\Translations\CrisisMonitoringFrontendTranslations;
use Database\Seeders\Translations\CrisisMonitoringTranslations;
use Database\Seeders\Translations\CurrencyFxFrontendTranslations;
use Database\Seeders\Translations\Customer360FrontendTranslations;
use Database\Seeders\Translations\CustomerReturnsReverseLogisticsFrontendTranslations;
use Database\Seeders\Translations\CustomerSatisfactionFrontendTranslations;
use Database\Seeders\Translations\CustomFieldsCatalogTranslations;
use Database\Seeders\Translations\CustomFieldsUiFrontendTranslations;
use Database\Seeders\Translations\CustomsOriginCertificatesFrontendTranslations;
use Database\Seeders\Translations\CuttingOptimizerTranslations;
use Database\Seeders\Translations\DairyCheeseFrontendTranslations;
use Database\Seeders\Translations\DataMigrationFrontendTranslations;
use Database\Seeders\Translations\DataSovereigntyFrontendTranslations;
use Database\Seeders\Translations\DebtAndLeasingFrontendTranslations;
use Database\Seeders\Translations\DebtCollectionFrontendTranslations;
use Database\Seeders\Translations\DeveloperPortalFrontendTranslations;
use Database\Seeders\Translations\DistributionFrontendTranslations;
use Database\Seeders\Translations\DmsDossierFrontendTranslations;
use Database\Seeders\Translations\DockSchedulingTranslations;
use Database\Seeders\Translations\DownPaymentsFrontendTranslations;
use Database\Seeders\Translations\EamTranslations;
use Database\Seeders\Translations\EbillFrontendTranslations;
use Database\Seeders\Translations\ElectronicSignatureFrontendTranslations;
use Database\Seeders\Translations\ElectronicSignatureNotificationTranslations;
use Database\Seeders\Translations\ElectronicsRepairFrontendTranslations;
use Database\Seeders\Translations\EnglishFrontendTranslations;
use Database\Seeders\Translations\Epic140FiscalFrontendTranslations;
use Database\Seeders\Translations\EquineCatalogTranslations;
use Database\Seeders\Translations\EquineUiFrontendTranslations;
use Database\Seeders\Translations\EsterometroFrontendTranslations;
use Database\Seeders\Translations\ExecutiveDssFrontendTranslations;
use Database\Seeders\Translations\ExpenseManagementFrontendTranslations;
use Database\Seeders\Translations\EyewearFrontendTranslations;
use Database\Seeders\Translations\F24FrontendTranslations;
use Database\Seeders\Translations\FiduciaryPortalFrontendTranslations;
use Database\Seeders\Translations\FieldServiceManagementFrontendTranslations;
use Database\Seeders\Translations\FiscalEngineFrontendTranslations;
use Database\Seeders\Translations\FiscalPrintersUiFrontendTranslations;
use Database\Seeders\Translations\FiscalProtectionRules;
use Database\Seeders\Translations\FixedAssetsFrontendTranslations;
use Database\Seeders\Translations\FleetFiscalFrontendTranslations;
use Database\Seeders\Translations\ForeignVatRefundFrontendTranslations;
use Database\Seeders\Translations\FranchiseNetworkFrontendTranslations;
use Database\Seeders\Translations\FreightAuditFrontendTranslations;
use Database\Seeders\Translations\FrenchFrontendTranslations;
use Database\Seeders\Translations\FrontierCrossBorderFrontendTranslations;
use Database\Seeders\Translations\FxHedgingTreasuryFrontendTranslations;
use Database\Seeders\Translations\GapViewsFrontendTranslations;
use Database\Seeders\Translations\GdoTradeTermsFrontendTranslations;
use Database\Seeders\Translations\GeneralLedgerLocalizationFrontendTranslations;
use Database\Seeders\Translations\GeneralLedgerPrimaNotaFrontendTranslations;
use Database\Seeders\Translations\GermanFrontendTranslations;
use Database\Seeders\Translations\GoodsReceivingUiFrontendTranslations;
use Database\Seeders\Translations\GrantsCatalogTranslations;
use Database\Seeders\Translations\GrantsUiFrontendTranslations;
use Database\Seeders\Translations\GreenCareFrontendTranslations;
use Database\Seeders\Translations\GroupConsolidationCatalogTranslations;
use Database\Seeders\Translations\GroupConsolidationUiFrontendTranslations;
use Database\Seeders\Translations\HcmDashboardFrontendTranslations;
use Database\Seeders\Translations\HcmDossierFrontendTranslations;
use Database\Seeders\Translations\HcmEmployee360FrontendTranslations;
use Database\Seeders\Translations\HcmMasterDataFrontendTranslations;
use Database\Seeders\Translations\HcmQualityFrontendTranslations;
use Database\Seeders\Translations\HcmReconciliationFrontendTranslations;
use Database\Seeders\Translations\HelpdeskSlaFrontendTranslations;
use Database\Seeders\Translations\HrAtsFrontendTranslations;
use Database\Seeders\Translations\HseFrontendTranslations;
use Database\Seeders\Translations\I18nCustomizerFrontendTranslations;
use Database\Seeders\Translations\IdentityFrontendTranslations;
use Database\Seeders\Translations\IndustrialCostAccountingFrontendTranslations;
use Database\Seeders\Translations\IndustrialIotFrontendTranslations;
use Database\Seeders\Translations\IndustrialLaundryFrontendTranslations;
use Database\Seeders\Translations\IntellectualPropertyFrontendTranslations;
use Database\Seeders\Translations\IntercompanyFrontendTranslations;
use Database\Seeders\Translations\InventoryCountingFrontendTranslations;
use Database\Seeders\Translations\InventoryPeriodClosingUiFrontendTranslations;
use Database\Seeders\Translations\InvoiceMatchingFrontendTranslations;
use Database\Seeders\Translations\ItalianFrontendTranslations;
use Database\Seeders\Translations\ItalianPayrollFrontendTranslations;
use Database\Seeders\Translations\ItalianVatFrontendTranslations;
use Database\Seeders\Translations\ItalianVatWorkbenchFrontendTranslations;
use Database\Seeders\Translations\JobCostAllocationTranslations;
use Database\Seeders\Translations\KpiDashboardsFrontendTranslations;
use Database\Seeders\Translations\LeadFrontendTranslations;
use Database\Seeders\Translations\LeaveManagementFrontendTranslations;
use Database\Seeders\Translations\LiquidityPlanningFrontendTranslations;
use Database\Seeders\Translations\LiquidityPlanningTranslations;
use Database\Seeders\Translations\LocalizationFrontendTranslations;
use Database\Seeders\Translations\LocalizationStatutoryTranslations;
use Database\Seeders\Translations\LotSerialTraceabilityFrontendTranslations;
use Database\Seeders\Translations\MainFrontendTranslations;
use Database\Seeders\Translations\ManufacturingCommandCenterFrontendTranslations;
use Database\Seeders\Translations\ManufacturingCostingFrontendTranslations;
use Database\Seeders\Translations\ManufacturingProductionFrontendTranslations;
use Database\Seeders\Translations\MarketingAutomationFrontendTranslations;
use Database\Seeders\Translations\MasterDataManagementFrontendTranslations;
use Database\Seeders\Translations\McpServerFrontendTranslations;
use Database\Seeders\Translations\MesOperatorBoardFrontendTranslations;
use Database\Seeders\Translations\MobileFeatureTranslations;
use Database\Seeders\Translations\MobileFrontendTranslations;
use Database\Seeders\Translations\MpsFrontendTranslations;
use Database\Seeders\Translations\MrpPlanningFrontendTranslations;
use Database\Seeders\Translations\MspUiFrontendTranslations;
use Database\Seeders\Translations\MultiBranchTranslations;
use Database\Seeders\Translations\MultiCurrencyPricingCatalogTranslations;
use Database\Seeders\Translations\MultiCurrencyPricingUiFrontendTranslations;
use Database\Seeders\Translations\MultiEchelonInventoryUiFrontendTranslations;
use Database\Seeders\Translations\NonProfitUiFrontendTranslations;
use Database\Seeders\Translations\NotaryCatalogTranslations;
use Database\Seeders\Translations\NotaryUiFrontendTranslations;
use Database\Seeders\Translations\NumberingSeriesFrontendTranslations;
use Database\Seeders\Translations\NutritionCatalogTranslations;
use Database\Seeders\Translations\NutritionUiFrontendTranslations;
use Database\Seeders\Translations\ObservabilityFrontendTranslations;
use Database\Seeders\Translations\ObservabilityOperationsTranslations;
use Database\Seeders\Translations\OcrInboxFrontendTranslations;
use Database\Seeders\Translations\OliveMillFrontendTranslations;
use Database\Seeders\Translations\OmnichannelUiFrontendTranslations;
use Database\Seeders\Translations\OpenApiInvoiceFrontendTranslations;
use Database\Seeders\Translations\PackagingComplianceTranslations;
use Database\Seeders\Translations\PackagingComplianceUiFrontendTranslations;
use Database\Seeders\Translations\PagoPaEbillHubCatalogTranslations;
use Database\Seeders\Translations\PagoPaEbillHubUiFrontendTranslations;
use Database\Seeders\Translations\PassengerTransportFrontendTranslations;
use Database\Seeders\Translations\PayablesFrontendTranslations;
use Database\Seeders\Translations\PlatformScalabilityFrontendTranslations;
use Database\Seeders\Translations\PlmFrontendTranslations;
use Database\Seeders\Translations\PluginMarketplaceFrontendTranslations;
use Database\Seeders\Translations\PoolWellnessCatalogTranslations;
use Database\Seeders\Translations\PoolWellnessUiFrontendTranslations;
use Database\Seeders\Translations\PortalChatbotFrontendTranslations;
use Database\Seeders\Translations\PosTerminalUiFrontendTranslations;
use Database\Seeders\Translations\PreservationFrontendTranslations;
use Database\Seeders\Translations\PrintDesignerCatalogFrontendTranslations;
use Database\Seeders\Translations\PrintDesignerUiFrontendTranslations;
use Database\Seeders\Translations\PrivacyGovernanceFrontendTranslations;
use Database\Seeders\Translations\PrivateSecurityVigilanceTranslations;
use Database\Seeders\Translations\ProcurementClosingReviewFrontendTranslations;
use Database\Seeders\Translations\ProductCatalogFrontendTranslations;
use Database\Seeders\Translations\ProjectBillingFrontendTranslations;
use Database\Seeders\Translations\ProjectControlTowerFrontendTranslations;
use Database\Seeders\Translations\ProjectEvmFrontendTranslations;
use Database\Seeders\Translations\ProjectPortfolioFrontendTranslations;
use Database\Seeders\Translations\ProjectTimesheetsFrontendTranslations;
use Database\Seeders\Translations\ProposalPortalFrontendTranslations;
use Database\Seeders\Translations\PublicAdministrationTranslations;
use Database\Seeders\Translations\PurchaseRequisitionFrontendTranslations;
use Database\Seeders\Translations\PurchasingConsortiumFrontendTranslations;
use Database\Seeders\Translations\QualityInspectionFrontendTranslations;
use Database\Seeders\Translations\QualityInspectionUiFrontendTranslations;
use Database\Seeders\Translations\QualityMaintenanceCatalogTranslations;
use Database\Seeders\Translations\QualityMaintenanceUiFrontendTranslations;
use Database\Seeders\Translations\QualityNcrFrontendTranslations;
use Database\Seeders\Translations\ReceivablesFrontendTranslations;
use Database\Seeders\Translations\ReleaseAuditFrontendTranslations;
use Database\Seeders\Translations\ResourcePlanningFrontendTranslations;
use Database\Seeders\Translations\RfqFrontendTranslations;
use Database\Seeders\Translations\RmaEngineFrontendTranslations;
use Database\Seeders\Translations\RtiTranslations;
use Database\Seeders\Translations\SalesBoundedContextBatch1FrontendTranslations;
use Database\Seeders\Translations\SalesPipelineFrontendTranslations;
use Database\Seeders\Translations\SandboxProvisioningFrontendTranslations;
use Database\Seeders\Translations\ScadenzarioDocumentsFrontendTranslations;
use Database\Seeders\Translations\ScheduledErpReportFrontendTranslations;
use Database\Seeders\Translations\SecurityCenterFrontendTranslations;
use Database\Seeders\Translations\SelfBillingFrontendTranslations;
use Database\Seeders\Translations\ShelfLifeFefoFrontendTranslations;
use Database\Seeders\Translations\ShiftPlanningFrontendTranslations;
use Database\Seeders\Translations\SiemAccessLogsFrontendTranslations;
use Database\Seeders\Translations\SkiSchoolFrontendTranslations;
use Database\Seeders\Translations\SolarOmFrontendTranslations;
use Database\Seeders\Translations\SrmDropshipVatAndNcrFrontendTranslations;
use Database\Seeders\Translations\SrmFrontendTranslations;
use Database\Seeders\Translations\StatisticalSurveysCatalogTranslations;
use Database\Seeders\Translations\StatisticalSurveysUiFrontendTranslations;
use Database\Seeders\Translations\StatutoryFinancialsFrontendTranslations;
use Database\Seeders\Translations\StrategicFinancialPlanningFrontendTranslations;
use Database\Seeders\Translations\SubcontractingFrontendTranslations;
use Database\Seeders\Translations\SupplierAreaFrontendTranslations;
use Database\Seeders\Translations\SupplierCatalogFrontendTranslations;
use Database\Seeders\Translations\SupplierMasterFrontendTranslations;
use Database\Seeders\Translations\SupplierOrderCollaborationFrontendTranslations;
use Database\Seeders\Translations\SupplierPortalSelfServiceFrontendTranslations;
use Database\Seeders\Translations\SupplierQualificationFrontendTranslations;
use Database\Seeders\Translations\SupplierRebatesFrontendTranslations;
use Database\Seeders\Translations\SurgeryClinicCatalogTranslations;
use Database\Seeders\Translations\SurgeryClinicUiFrontendTranslations;
use Database\Seeders\Translations\SustainabilityCockpitFrontendTranslations;
use Database\Seeders\Translations\SwissQrBillSlipFrontendTranslations;
use Database\Seeders\Translations\SwissVatFrontendTranslations;
use Database\Seeders\Translations\TaxEngineUiFrontendTranslations;
use Database\Seeders\Translations\TaxPaymentTranslations;
use Database\Seeders\Translations\TenantSecurityConfiguratorFrontendTranslations;
use Database\Seeders\Translations\TenderManagementFrontendTranslations;
use Database\Seeders\Translations\TimbratureFrontendTranslations;
use Database\Seeders\Translations\TimeTravelFrontendTranslations;
use Database\Seeders\Translations\TransferPricingFrontendTranslations;
use Database\Seeders\Translations\TreasuryBankingFrontendTranslations;
use Database\Seeders\Translations\TreasuryF24CbiSddFrontendTranslations;
use Database\Seeders\Translations\TreasuryIsoReconciliationFrontendTranslations;
use Database\Seeders\Translations\UniversitySisCatalogTranslations;
use Database\Seeders\Translations\UniversitySisUiFrontendTranslations;
use Database\Seeders\Translations\VanSellingFieldSalesFrontendTranslations;
use Database\Seeders\Translations\VendorRatingFrontendTranslations;
use Database\Seeders\Translations\VoiceAssistantUiFrontendTranslations;
use Database\Seeders\Translations\WavePickingUiFrontendTranslations;
use Database\Seeders\Translations\WebhooksUiFrontendTranslations;
use Database\Seeders\Translations\WithholdingRecipientsFrontendTranslations;
use Database\Seeders\Translations\WmsEnterpriseUiFrontendTranslations;
use Database\Seeders\Translations\WmsLogisticsUiFrontendTranslations;
use Database\Seeders\Translations\WmsScanningUiFrontendTranslations;
use Database\Seeders\Translations\WmsVlmFrontendTranslations;
use Database\Seeders\Translations\WorkflowApprovalFrontendTranslations;
use Database\Seeders\Translations\WorkshopTireShopCatalogTranslations;
use Database\Seeders\Translations\WorkshopTireShopUiFrontendTranslations;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;

/**
 * Global UI strings (it, en, de, fr) of the Angular frontend that TranslationSeeder does not hold.
 *
 * The API serves its own dictionary and only falls back to the static files of the frontend when it is empty, so a key
 * that is missing here shows up as the raw key in the interface. The keys of this seeder never overlap the ones of
 * TranslationSeeder.
 *
 * The unique index on (tenant_id, locale, key) does not catch duplicates while tenant_id is NULL, so the global rows of
 * these keys are replaced instead of upserted: running the seeder again leaves one row per key. Rows of a tenant are
 * never touched.
 */
class FrontendTranslationSeeder extends Seeder
{
    /**
     * The strings of one language that TranslationSeeder does not hold.
     *
     * @return array<string, string>
     */
    public static function dictionary(string $locale): array
    {
        $base = match ($locale) {
            'it' => ItalianFrontendTranslations::all(),
            'en' => EnglishFrontendTranslations::all(),
            'de' => GermanFrontendTranslations::all(),
            'fr' => FrenchFrontendTranslations::all(),
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        return $base
            + HrAtsFrontendTranslations::all($locale)
            + LeadFrontendTranslations::all($locale)
            + SalesPipelineFrontendTranslations::all($locale)
            + Customer360FrontendTranslations::all($locale)
            + CopilotFrontendTranslations::all($locale)
            + AiCognitiveFrontendTranslations::all($locale)
            + GapViewsFrontendTranslations::all($locale)
            + MainFrontendTranslations::all($locale)
            + PrivacyGovernanceFrontendTranslations::all($locale)
            + ReleaseAuditFrontendTranslations::all($locale)
            + AuditTrailFrontendTranslations::all($locale)
            + AuditLedgerFrontendTranslations::all($locale)
            + PreservationFrontendTranslations::all($locale)
            + IdentityFrontendTranslations::all($locale)
            + AiForecastingFrontendTranslations::all($locale)
            + OcrInboxFrontendTranslations::all($locale)
            + BomManagementFrontendTranslations::all($locale)
            + GeneralLedgerPrimaNotaFrontendTranslations::all($locale)
            + MesOperatorBoardFrontendTranslations::all($locale)
            + ManufacturingProductionFrontendTranslations::all($locale)
            + ExecutiveDssFrontendTranslations::all($locale)
            + KpiDashboardsFrontendTranslations::all($locale)
            + ItalianPayrollFrontendTranslations::all($locale)
            + ShiftPlanningFrontendTranslations::all($locale)
            + AttendanceFrontendTranslations::all($locale)
            + AnalyticalAccountingFrontendTranslations::all($locale)
            + ArtisanalGelatoFrontendTranslations::all($locale)
            + HseFrontendTranslations::all($locale)
            + HcmMasterDataFrontendTranslations::all($locale)
            + HcmEmployee360FrontendTranslations::all($locale)
            + HcmQualityFrontendTranslations::all($locale)
            + HcmReconciliationFrontendTranslations::all($locale)
            + HcmDashboardFrontendTranslations::all($locale)
            + InventoryCountingFrontendTranslations::all($locale)
            + MrpPlanningFrontendTranslations::all($locale)
            + MpsFrontendTranslations::all($locale)
            + ProposalPortalFrontendTranslations::all($locale)
            + CpqQuotesFrontendTranslations::all($locale)
            + CpqConfiguratorFrontendTranslations::all($locale)
            + DataSovereigntyFrontendTranslations::all($locale)
            + MobileFrontendTranslations::all($locale)
            + MobileFeatureTranslations::all($locale)
            + SecurityCenterFrontendTranslations::all($locale)
            + AdvancedAuthMfaFrontendTranslations::all($locale)
            + AdvancedAuthEnterpriseFrontendTranslations::all($locale)
            + TenantSecurityConfiguratorFrontendTranslations::all($locale)
            + RfqFrontendTranslations::all($locale)
            + PurchaseRequisitionFrontendTranslations::all($locale)
            + ManufacturingCommandCenterFrontendTranslations::all($locale)
            + ProjectEvmFrontendTranslations::all($locale)
            + ProjectTimesheetsFrontendTranslations::all($locale)
            + ProjectPortfolioFrontendTranslations::all($locale)
            + FieldServiceManagementFrontendTranslations::all($locale)
            + HelpdeskSlaFrontendTranslations::all($locale)
            + ResourcePlanningFrontendTranslations::all($locale)
            + ProjectBillingFrontendTranslations::all($locale)
            + ReceivablesFrontendTranslations::all($locale)
            + SupplierRebatesFrontendTranslations::all($locale)
            + SupplierQualificationFrontendTranslations::all($locale)
            + SupplierOrderCollaborationFrontendTranslations::all($locale)
            + VendorRatingFrontendTranslations::all($locale)
            + SelfBillingFrontendTranslations::all($locale)
            + SupplierAreaFrontendTranslations::all($locale)
            + SupplierPortalSelfServiceFrontendTranslations::all($locale)
            + ItalianVatFrontendTranslations::all($locale)
            + ItalianVatWorkbenchFrontendTranslations::all($locale)
            + AccountsPayableFrontendTranslations::all($locale)
            + InvoiceMatchingFrontendTranslations::all($locale)
            + ProcurementClosingReviewFrontendTranslations::all($locale)
            + PayablesFrontendTranslations::all($locale)
            + ProjectPortfolioFrontendTranslations::all($locale)
            + SwissQrBillSlipFrontendTranslations::all($locale)
            + SwissVatFrontendTranslations::all($locale)
            + GeneralLedgerLocalizationFrontendTranslations::all($locale)
            + LeaveManagementFrontendTranslations::all($locale)
            + MarketingAutomationFrontendTranslations::all($locale)
            + AccrualsDeferralsFrontendTranslations::all($locale)
            + FixedAssetsFrontendTranslations::all($locale)
            + AcademyFrontendTranslations::all($locale)
            + ProjectControlTowerFrontendTranslations::all($locale)
            + HcmDossierFrontendTranslations::all($locale)
            + AgentCommissionsFrontendTranslations::all($locale)
            + BillsPortfolioFrontendTranslations::all($locale)
            + IndustrialIotFrontendTranslations::all($locale)
            + FiscalEngineFrontendTranslations::all($locale)
            + Epic140FiscalFrontendTranslations::all($locale)
            + CollectionRemittancesFrontendTranslations::all($locale)
            + CorporateInsuranceFrontendTranslations::all($locale)
            + TransferPricingFrontendTranslations::all($locale)
            + DebtAndLeasingFrontendTranslations::all($locale)
            + StrategicFinancialPlanningFrontendTranslations::all($locale)
            + WithholdingRecipientsFrontendTranslations::all($locale)
            + McpServerFrontendTranslations::all($locale)
            + DeveloperPortalFrontendTranslations::all($locale)
            + WebhooksUiFrontendTranslations::all($locale)
            + NumberingSeriesFrontendTranslations::all($locale)
            + CommunicationTemplatesFrontendTranslations::all($locale)
            + F24FrontendTranslations::all($locale)
            + ScadenzarioDocumentsFrontendTranslations::all($locale)
            + IntellectualPropertyFrontendTranslations::all($locale)
            + CertifiedMailFrontendTranslations::all($locale)
            + PortalChatbotFrontendTranslations::all($locale)
            + AdventureParksFrontendTranslations::all($locale)
            + DairyCheeseFrontendTranslations::all($locale)
            + BeekeepingFrontendTranslations::all($locale)
            + DebtCollectionFrontendTranslations::all($locale)
            + ExpenseManagementFrontendTranslations::all($locale)
            + IntercompanyFrontendTranslations::all($locale)
            + GdoTradeTermsFrontendTranslations::all($locale)
            + IndustrialLaundryFrontendTranslations::all($locale)
            + StatutoryFinancialsFrontendTranslations::all($locale)
            + PassengerTransportFrontendTranslations::all($locale)
            + FreightAuditFrontendTranslations::all($locale)
            + QualityNcrFrontendTranslations::all($locale)
            + CustomerSatisfactionFrontendTranslations::all($locale)
            + EbillFrontendTranslations::all($locale)
            + BondedWarehousesFrontendTranslations::all($locale)
            + ShelfLifeFefoFrontendTranslations::all($locale)
            + OliveMillFrontendTranslations::all($locale)
            + ForeignVatRefundFrontendTranslations::all($locale)
            + GreenCareFrontendTranslations::all($locale)
            + SubcontractingFrontendTranslations::all($locale)
            + DownPaymentsFrontendTranslations::all($locale)
            + FiscalPrintersUiFrontendTranslations::all($locale)
            + FranchiseNetworkFrontendTranslations::all($locale)
            + CorporateConventionsFrontendTranslations::all($locale)
            + CurrencyFxFrontendTranslations::all($locale)
            + ProductCatalogFrontendTranslations::all($locale)
            + ElectronicSignatureFrontendTranslations::all($locale)
            + DmsDossierFrontendTranslations::all($locale)
            + ElectronicSignatureNotificationTranslations::all($locale)
            + SrmFrontendTranslations::all($locale)
            + SupplierMasterFrontendTranslations::all($locale)
            + TreasuryBankingFrontendTranslations::all($locale)
            + TreasuryF24CbiSddFrontendTranslations::all($locale)
            + TreasuryIsoReconciliationFrontendTranslations::all($locale)
            + LiquidityPlanningFrontendTranslations::all($locale)
            + LiquidityPlanningTranslations::all($locale)
            + CrisisMonitoringFrontendTranslations::all($locale)
            + CrisisMonitoringTranslations::all($locale)
            + SustainabilityCockpitFrontendTranslations::all($locale)
            + CustomerReturnsReverseLogisticsFrontendTranslations::all($locale)
            + RmaEngineFrontendTranslations::all($locale)
            + DistributionFrontendTranslations::all($locale)
            + VanSellingFieldSalesFrontendTranslations::all($locale)
            + SalesBoundedContextBatch1FrontendTranslations::all($locale)
            + ScheduledErpReportFrontendTranslations::all($locale)
            + DataMigrationFrontendTranslations::all($locale)
            + FiduciaryPortalFrontendTranslations::all($locale)
            + WorkflowApprovalFrontendTranslations::all($locale)
            + BudgetingSpendControlFrontendTranslations::all($locale)
            + PlmFrontendTranslations::all($locale)
            + TenderManagementFrontendTranslations::all($locale)
            + EsterometroFrontendTranslations::all($locale)
            + ObservabilityFrontendTranslations::all($locale)
            + ObservabilityOperationsTranslations::all($locale)
            + OpenApiInvoiceFrontendTranslations::all($locale)
            + SkiSchoolFrontendTranslations::all($locale)
            + EyewearFrontendTranslations::all($locale)
            + ElectronicsRepairFrontendTranslations::all($locale)
            + CuttingOptimizerTranslations::all($locale)
            + MspUiFrontendTranslations::all($locale)
            + EquineCatalogTranslations::all($locale)
            + EquineUiFrontendTranslations::all($locale)
            + PoolWellnessCatalogTranslations::all($locale)
            + PlatformScalabilityFrontendTranslations::all($locale)
            + OmnichannelUiFrontendTranslations::all($locale)
            + VoiceAssistantUiFrontendTranslations::all($locale)
            + PoolWellnessUiFrontendTranslations::all($locale)
            + NotaryCatalogTranslations::all($locale)
            + NotaryUiFrontendTranslations::all($locale)
            + NonProfitUiFrontendTranslations::all($locale)
            + MultiCurrencyPricingCatalogTranslations::all($locale)
            + MultiCurrencyPricingUiFrontendTranslations::all($locale)
            + NutritionCatalogTranslations::all($locale)
            + GoodsReceivingUiFrontendTranslations::all($locale)
            + SrmDropshipVatAndNcrFrontendTranslations::all($locale)
            + NutritionUiFrontendTranslations::all($locale)
            + AiGovernanceFrontendTranslations::all($locale)
            + FrontierCrossBorderFrontendTranslations::all($locale)
            + QualityInspectionFrontendTranslations::all($locale)
            + QualityInspectionUiFrontendTranslations::all($locale)
            + Area10DashboardFrontendTranslations::all($locale)
            + BankStatementImportCatalogTranslations::all($locale)
            + BankStatementImportUiFrontendTranslations::all($locale)
            + PublicAdministrationTranslations::all($locale)
            + TaxEngineUiFrontendTranslations::all($locale)
            + PrivateSecurityVigilanceTranslations::all($locale)
            + SurgeryClinicCatalogTranslations::all($locale)
            + SurgeryClinicUiFrontendTranslations::all($locale)
            + SiemAccessLogsFrontendTranslations::all($locale)
            + PagoPaEbillHubCatalogTranslations::all($locale)
            + PagoPaEbillHubUiFrontendTranslations::all($locale)
            + UniversitySisCatalogTranslations::all($locale)
            + UniversitySisUiFrontendTranslations::all($locale)
            + AdrReachSdsTranslations::all($locale)
            + PackagingComplianceTranslations::all($locale)
            + PackagingComplianceUiFrontendTranslations::all($locale)
            + ConsignmentStockTranslations::all($locale)
            + RtiTranslations::all($locale)
            + DockSchedulingTranslations::all($locale)
            + CollaborationWorkspaceTranslations::all($locale)
            + CollaborationWorkspaceUiFrontendTranslations::all($locale)
            + CmmsTranslations::all($locale)
            + EamTranslations::all($locale)
            + MultiBranchTranslations::all($locale)
            + JobCostAllocationTranslations::all($locale)
            + TaxPaymentTranslations::all($locale)
            + FxHedgingTreasuryFrontendTranslations::all($locale)
            + GrantsCatalogTranslations::all($locale)
            + GrantsUiFrontendTranslations::all($locale)
            + PluginMarketplaceFrontendTranslations::all($locale)
            + CustomFieldsCatalogTranslations::all($locale)
            + CustomFieldsUiFrontendTranslations::all($locale)
            + ArubaUiFrontendTranslations::all($locale)
            + StatisticalSurveysCatalogTranslations::all($locale)
            + StatisticalSurveysUiFrontendTranslations::all($locale)
            + QualityMaintenanceCatalogTranslations::all($locale)
            + QualityMaintenanceUiFrontendTranslations::all($locale)
            + SupplierCatalogFrontendTranslations::all($locale)
            + MasterDataManagementFrontendTranslations::all($locale)
            + WavePickingUiFrontendTranslations::all($locale)
            + PosTerminalUiFrontendTranslations::all($locale)
            + SandboxProvisioningFrontendTranslations::all($locale)
            + WmsEnterpriseUiFrontendTranslations::all($locale)
            + WmsLogisticsUiFrontendTranslations::all($locale)
            + MultiEchelonInventoryUiFrontendTranslations::all($locale)
            + InventoryPeriodClosingUiFrontendTranslations::all($locale)
            + CarrierConnectionsFrontendTranslations::all($locale)
            + PurchasingConsortiumFrontendTranslations::all($locale)
            + PrintDesignerCatalogFrontendTranslations::all($locale)
            + PrintDesignerUiFrontendTranslations::all($locale)
            + WmsScanningUiFrontendTranslations::all($locale)
            + AdrLoadFrontendTranslations::all($locale)
            + BulkOperationsCatalogTranslations::all($locale)
            + BulkOperationsUiFrontendTranslations::all($locale)
            + AiOrchestratorUiFrontendTranslations::all($locale)
            + SolarOmFrontendTranslations::all($locale)
            + TimeTravelFrontendTranslations::all($locale)
            + TimbratureFrontendTranslations::all($locale)
            + LocalizationFrontendTranslations::all($locale)
            + LocalizationStatutoryTranslations::all($locale)
            + LotSerialTraceabilityFrontendTranslations::all($locale)
            + IndustrialCostAccountingFrontendTranslations::all($locale)
            + ManufacturingCostingFrontendTranslations::all($locale)
            + GroupConsolidationCatalogTranslations::all($locale)
            + GroupConsolidationUiFrontendTranslations::all($locale)
            + ClmContractsFrontendTranslations::all($locale)
            + FleetFiscalFrontendTranslations::all($locale)
            + WmsVlmFrontendTranslations::all($locale)
            + CustomsOriginCertificatesFrontendTranslations::all($locale)
            + I18nCustomizerFrontendTranslations::all($locale)
            + WorkshopTireShopCatalogTranslations::all($locale)
            + WorkshopTireShopUiFrontendTranslations::all($locale);
    }

    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        $locales = [];

        foreach (TranslationSeeder::LOCALES as $locale) {
            $locales[$locale] = self::dictionary($locale);
        }

        DB::transaction(function () use ($locales): void {
            $now = now();
            $locked = array_fill_keys(LocalizationStatutoryTranslations::keys(), true);

            foreach ($locales as $locale => $translations) {
                foreach (array_chunk(array_keys($translations), 1000) as $keys) {
                    DB::table('translations')
                        ->whereNull('tenant_id')
                        ->where('locale', $locale)
                        ->whereIn('key', $keys)
                        ->delete();
                }

                $rows = [];

                foreach ($translations as $key => $value) {
                    $rows[] = [
                        'tenant_id' => null,
                        'locale' => $locale,
                        'group' => explode('.', (string) $key, 2)[0],
                        'key' => $key,
                        'value' => $value,
                        'is_locked' => isset($locked[$key]),
                        'created_at' => $now,
                        'updated_at' => $now,
                    ];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            }
        });

        // The rows above were replaced: the fiscal protection of the statutory texts is stamped on them again (i18n customizer)
        FiscalProtectionRules::apply();

        foreach (array_keys($locales) as $locale) {
            Cache::forget("translations_global_{$locale}");
        }

        // The versioned dictionaries of the i18n API (all tenants) are rebuilt from the freshly seeded texts
        app(DictionaryCache::class)->flushSystem();
    }
}
