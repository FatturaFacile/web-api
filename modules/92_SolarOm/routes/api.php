<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SolarOm\Http\Controllers\BillingController;
use Modules\SolarOm\Http\Controllers\CampaignController;
use Modules\SolarOm\Http\Controllers\ComplianceController;
use Modules\SolarOm\Http\Controllers\MetricsController;
use Modules\SolarOm\Http\Controllers\PlantController;
use Modules\SolarOm\Http\Controllers\PortfolioController;
use Modules\SolarOm\Http\Controllers\ThermographyController;
use Modules\SolarOm\Http\Controllers\TwinController;
use Modules\SolarOm\Http\Controllers\WorkOrderController;

/*
|--------------------------------------------------------------------------
| Solar PV and BESS operations and maintenance (Mod 397 / Issue #643)
|--------------------------------------------------------------------------
| Plant digital twin, IEC 61724-1 performance and SLA availability, CEI EN 62446-3 drone thermography with RMA dossiers, module
| washing and mowing, the SPI / ADM / GSE / OIBT / Pronovo regulatory calendar and the billing of the O&M services.
*/
Route::prefix('api/v1/solar-om')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:solar_om'])
    ->group(function (): void {
        Route::get('lookups', [PortfolioController::class, 'lookups'])->name('solar-om.lookups');
        Route::get('portfolio', [PortfolioController::class, 'index'])->name('solar-om.portfolio');

        Route::get('plants', [PlantController::class, 'index'])->name('solar-om.plants.index');
        Route::post('plants', [PlantController::class, 'store'])->name('solar-om.plants.store');
        Route::get('plants/{id}', [PlantController::class, 'show'])->whereUuid('id')->name('solar-om.plants.show');
        Route::put('plants/{id}', [PlantController::class, 'update'])->whereUuid('id')->name('solar-om.plants.update');
        Route::delete('plants/{id}', [PlantController::class, 'destroy'])->whereUuid('id')->name('solar-om.plants.destroy');

        Route::get('plants/{id}/twin', [TwinController::class, 'show'])->whereUuid('id')->name('solar-om.twin.show');
        Route::post('plants/{id}/nodes', [TwinController::class, 'storeNode'])->whereUuid('id')->name('solar-om.nodes.store');
        Route::post('plants/{id}/elements', [TwinController::class, 'storeElement'])->whereUuid('id')->name('solar-om.elements.store');
        Route::post('elements/{elementId}/status', [TwinController::class, 'elementStatus'])->whereUuid('elementId')->name('solar-om.elements.status');
        Route::get('strings/{stringId}/modules', [TwinController::class, 'modules'])->whereUuid('stringId')->name('solar-om.modules.index');
        Route::post('strings/{stringId}/modules', [TwinController::class, 'storeModules'])->whereUuid('stringId')->name('solar-om.modules.store');

        Route::get('plants/{id}/series', [MetricsController::class, 'series'])->whereUuid('id')->name('solar-om.series');
        Route::get('plants/{id}/live-loss', [MetricsController::class, 'liveLoss'])->whereUuid('id')->name('solar-om.live-loss');
        Route::get('plants/{id}/sla', [MetricsController::class, 'sla'])->whereUuid('id')->name('solar-om.sla');
        Route::post('plants/{id}/telemetry', [MetricsController::class, 'telemetry'])->whereUuid('id')->name('solar-om.telemetry');
        Route::post('plants/{id}/compute', [MetricsController::class, 'compute'])->whereUuid('id')->name('solar-om.compute');

        Route::get('plants/{id}/inspections', [ThermographyController::class, 'inspections'])->whereUuid('id')->name('solar-om.inspections.index');
        Route::post('plants/{id}/inspections/import', [ThermographyController::class, 'import'])->whereUuid('id')->name('solar-om.inspections.import');
        Route::get('plants/{id}/thermography-map', [ThermographyController::class, 'map'])->whereUuid('id')->name('solar-om.thermography-map');
        Route::get('defects/{defectId}', [ThermographyController::class, 'defect'])->whereUuid('defectId')->name('solar-om.defects.show');
        Route::post('defects/{defectId}/work-order', [ThermographyController::class, 'workOrder'])->whereUuid('defectId')->name('solar-om.defects.work-order');
        Route::post('defects/{defectId}/rma-dossier', [ThermographyController::class, 'rma'])->whereUuid('defectId')->name('solar-om.defects.rma');
        Route::get('work-orders', [WorkOrderController::class, 'index'])->name('solar-om.work-orders.index');
        Route::post('work-orders/{workOrderId}/status', [WorkOrderController::class, 'status'])->whereUuid('workOrderId')->name('solar-om.work-orders.status');

        Route::get('plants/{id}/soiling', [CampaignController::class, 'soiling'])->whereUuid('id')->name('solar-om.soiling');
        Route::get('campaigns', [CampaignController::class, 'index'])->name('solar-om.campaigns.index');
        Route::post('plants/{id}/campaigns', [CampaignController::class, 'store'])->whereUuid('id')->name('solar-om.campaigns.store');
        Route::post('campaigns/{campaignId}/plan', [CampaignController::class, 'plan'])->whereUuid('campaignId')->name('solar-om.campaigns.plan');
        Route::post('campaigns/{campaignId}/execute', [CampaignController::class, 'execute'])->whereUuid('campaignId')->name('solar-om.campaigns.execute');
        Route::post('campaigns/{campaignId}/certify', [CampaignController::class, 'certify'])->whereUuid('campaignId')->name('solar-om.campaigns.certify');

        Route::get('compliance', [ComplianceController::class, 'index'])->name('solar-om.compliance.index');
        Route::post('plants/{id}/compliance/generate', [ComplianceController::class, 'generate'])->whereUuid('id')->name('solar-om.compliance.generate');
        Route::post('compliance/{scheduleId}/complete', [ComplianceController::class, 'complete'])->whereUuid('scheduleId')->name('solar-om.compliance.complete');
        Route::post('compliance/{scheduleId}/submit', [ComplianceController::class, 'submit'])->whereUuid('scheduleId')->name('solar-om.compliance.submit');
        Route::get('plants/{id}/compliance/adm-declaration', [ComplianceController::class, 'admDeclaration'])->whereUuid('id')->name('solar-om.compliance.adm');
        Route::get('plants/{id}/compliance/adm-declaration/csv', [ComplianceController::class, 'admDeclarationCsv'])->whereUuid('id')->name('solar-om.compliance.adm-csv');

        Route::get('plants/{id}/invoices', [BillingController::class, 'index'])->whereUuid('id')->name('solar-om.invoices.index');
        Route::post('plants/{id}/invoices', [BillingController::class, 'store'])->whereUuid('id')->name('solar-om.invoices.store');
    });
