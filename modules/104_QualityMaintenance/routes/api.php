<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController;
use Modules\QualityMaintenance\Http\Controllers\EightDController;
use Modules\QualityMaintenance\Http\Controllers\InspectionController;
use Modules\QualityMaintenance\Http\Controllers\InspectionPlanController;
use Modules\QualityMaintenance\Http\Controllers\InstrumentStatusController;
use Modules\QualityMaintenance\Http\Controllers\KpiController;
use Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController;
use Modules\QualityMaintenance\Http\Controllers\NcrController;
use Modules\QualityMaintenance\Http\Controllers\PlantAssetController;
use Modules\QualityMaintenance\Http\Controllers\WorkOrderController;

$uuid = '[0-9a-fA-F-]{36}';

/*
|--------------------------------------------------------------------------
| Integrated QMS + CMMS (Mod 066 / Issue #199)
|--------------------------------------------------------------------------
| module.access:quality_maintenance lets every member read (GET) and only the roles with write access of config/permissions.php change anything; the policy
| keeps the records inside the company and reserves the 8D sign-off and the inspection disposition override to quality_maintenance.approve.
*/

Route::prefix('api/v1/qmc')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:quality_maintenance'])
    ->where(['id' => $uuid, 'assetId' => $uuid, 'aid' => $uuid, 'tid' => $uuid])
    ->group(function (): void {
        // QMS: inspection plans, inspections, non-conformities, 8D, instruments
        Route::get('inspection-plans', [InspectionPlanController::class, 'index']);
        Route::post('inspection-plans', [InspectionPlanController::class, 'store']);
        Route::get('inspection-plans/{id}', [InspectionPlanController::class, 'show']);
        Route::put('inspection-plans/{id}', [InspectionPlanController::class, 'update']);
        Route::delete('inspection-plans/{id}', [InspectionPlanController::class, 'destroy']);
        Route::post('inspection-plans/{id}/activate', [InspectionPlanController::class, 'activate']);
        Route::post('inspection-plans/{id}/revisions', [InspectionPlanController::class, 'revise']);

        Route::get('inspections', [InspectionController::class, 'index']);
        Route::post('inspections', [InspectionController::class, 'store']);
        Route::get('inspections/{id}', [InspectionController::class, 'show']);
        Route::put('inspections/{id}/results', [InspectionController::class, 'recordResults']);
        Route::post('inspections/{id}/complete', [InspectionController::class, 'complete']);
        Route::post('inspections/{id}/ncr', [InspectionController::class, 'raiseNcr']);

        Route::get('ncrs', [NcrController::class, 'index']);
        Route::post('ncrs', [NcrController::class, 'store']);
        Route::get('ncrs/{id}', [NcrController::class, 'show']);
        Route::put('ncrs/{id}/details', [NcrController::class, 'updateDetails']);
        Route::post('ncrs/{id}/containment', [NcrController::class, 'containment']);
        Route::post('ncrs/{id}/escalate-to-8d', [NcrController::class, 'escalate']);

        Route::get('eight-d', [EightDController::class, 'index']);
        Route::post('eight-d', [EightDController::class, 'store']);
        Route::get('eight-d/{id}', [EightDController::class, 'show']);
        Route::put('eight-d/{id}', [EightDController::class, 'update']);
        Route::put('eight-d/{id}/disciplines/{n}', [EightDController::class, 'saveDiscipline'])->where('n', '[1-8]');
        Route::post('eight-d/{id}/advance', [EightDController::class, 'advance']);
        Route::post('eight-d/{id}/actions', [EightDController::class, 'addAction']);
        Route::put('eight-d/{id}/actions/{aid}', [EightDController::class, 'updateAction']);
        Route::post('eight-d/{id}/actions/{aid}/complete', [EightDController::class, 'completeAction']);
        Route::post('eight-d/{id}/verify-effectiveness', [EightDController::class, 'verifyEffectiveness']);
        Route::post('eight-d/{id}/close', [EightDController::class, 'close']);
        Route::post('eight-d/{id}/cancel', [EightDController::class, 'cancel']);

        Route::get('instruments/calibration-status', [InstrumentStatusController::class, 'index']);

        // CMMS: plant assets, plans, condition monitoring, work orders
        Route::get('assets', [PlantAssetController::class, 'index']);
        Route::get('assets/{assetId}/profile', [PlantAssetController::class, 'showProfile']);
        Route::put('assets/{assetId}/profile', [PlantAssetController::class, 'saveProfile']);
        Route::post('assets/{assetId}/meter', [PlantAssetController::class, 'recordMeter']);
        Route::get('assets/{assetId}/history', [PlantAssetController::class, 'history']);
        Route::get('assets/{assetId}/readings', [PlantAssetController::class, 'readings']);

        Route::get('plans', [MaintenancePlanController::class, 'index']);
        Route::post('plans', [MaintenancePlanController::class, 'store']);
        Route::get('plans/{id}', [MaintenancePlanController::class, 'show']);
        Route::put('plans/{id}', [MaintenancePlanController::class, 'update']);
        Route::post('plans/{id}/generate-work-order', [MaintenancePlanController::class, 'generateWorkOrder']);

        Route::get('condition-rules', [ConditionMonitoringController::class, 'indexRules']);
        Route::post('condition-rules', [ConditionMonitoringController::class, 'storeRule']);
        Route::get('condition-rules/{id}', [ConditionMonitoringController::class, 'showRule']);
        Route::put('condition-rules/{id}', [ConditionMonitoringController::class, 'updateRule']);
        Route::delete('condition-rules/{id}', [ConditionMonitoringController::class, 'destroyRule']);
        Route::get('readings', [ConditionMonitoringController::class, 'indexReadings']);
        Route::post('readings', [ConditionMonitoringController::class, 'storeReadings']);

        Route::get('work-orders', [WorkOrderController::class, 'index']);
        Route::post('work-orders', [WorkOrderController::class, 'store']);
        Route::get('work-orders/{id}', [WorkOrderController::class, 'show']);
        Route::put('work-orders/{id}/details', [WorkOrderController::class, 'updateDetails']);
        Route::post('work-orders/{id}/start', [WorkOrderController::class, 'start']);
        Route::post('work-orders/{id}/tasks/{tid}/toggle', [WorkOrderController::class, 'toggleTask']);
        Route::post('work-orders/{id}/parts', [WorkOrderController::class, 'consumePart']);
        Route::post('work-orders/{id}/downtime', [WorkOrderController::class, 'logDowntime']);
        Route::post('work-orders/{id}/wait-parts', [WorkOrderController::class, 'waitParts']);
        Route::post('work-orders/{id}/complete', [WorkOrderController::class, 'complete']);
        Route::post('work-orders/{id}/verify', [WorkOrderController::class, 'verify']);
        Route::post('work-orders/{id}/cancel', [WorkOrderController::class, 'cancel']);

        Route::get('kpis/qms', [KpiController::class, 'qms']);
        Route::get('kpis/cmms', [KpiController::class, 'cmms']);
        Route::get('kpis/overview', [KpiController::class, 'overview']);
    });
