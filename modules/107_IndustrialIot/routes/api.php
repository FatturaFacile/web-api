<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\IndustrialIot\Http\Controllers\AnalyticsController;
use Modules\IndustrialIot\Http\Controllers\CollectorController;
use Modules\IndustrialIot\Http\Controllers\ComplianceController;
use Modules\IndustrialIot\Http\Controllers\GatewayController;
use Modules\IndustrialIot\Http\Controllers\StopEventController;
use Modules\IndustrialIot\Http\Controllers\TelemetryController;

/*
|--------------------------------------------------------------------------
| Industrial IoT connector, CNC / PLC machines and OEE telemetry (Mod 163 / Issue #409)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/iot')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:industrial_iot'])
    ->group(function (): void {
        Route::get('dictionary', [ComplianceController::class, 'dictionary'])->name('iot.dictionary');
        Route::get('lookups', [ComplianceController::class, 'lookups'])->name('iot.lookups');

        Route::post('gateways/validate-mappings', [GatewayController::class, 'validateMappings'])->name('iot.gateways.validate-mappings');
        Route::get('gateways', [GatewayController::class, 'index'])->name('iot.gateways.index');
        Route::post('gateways', [GatewayController::class, 'store'])->name('iot.gateways.store');
        Route::get('gateways/{id}', [GatewayController::class, 'show'])->whereUuid('id')->name('iot.gateways.show');
        Route::put('gateways/{id}', [GatewayController::class, 'update'])->whereUuid('id')->name('iot.gateways.update');
        Route::delete('gateways/{id}', [GatewayController::class, 'destroy'])->whereUuid('id')->name('iot.gateways.destroy');
        Route::post('gateways/{id}/test-connection', [GatewayController::class, 'testConnection'])->whereUuid('id')->name('iot.gateways.test-connection');
        Route::get('gateways/{id}/logs', [GatewayController::class, 'logs'])->whereUuid('id')->name('iot.gateways.logs');
        Route::get('gateways/{id}/dispatches', [GatewayController::class, 'dispatches'])->whereUuid('id')->name('iot.gateways.dispatches');
        Route::post('gateways/{gateway}/dispatch-recipe', [GatewayController::class, 'dispatchRecipe'])->whereUuid('gateway')->name('iot.gateways.dispatch-recipe');

        Route::post('telemetry/ingest', [TelemetryController::class, 'ingest'])->name('iot.telemetry.ingest');
        Route::post('telemetry/ingest-batch', [TelemetryController::class, 'ingestBatch'])->name('iot.telemetry.ingest-batch');

        Route::post('collector/heartbeat', [CollectorController::class, 'heartbeat'])->name('iot.collector.heartbeat');
        Route::get('collector/pending-downlinks', [CollectorController::class, 'pending'])->name('iot.collector.pending');
        Route::post('collector/downlinks/{id}/ack', [CollectorController::class, 'acknowledge'])->whereUuid('id')->name('iot.collector.ack');

        Route::get('stop-events', [StopEventController::class, 'index'])->name('iot.stop-events.index');
        Route::patch('stop-events/{stopEvent}/reason', [StopEventController::class, 'reason'])->whereUuid('stopEvent')->name('iot.stop-events.reason');

        Route::get('andon-board', [AnalyticsController::class, 'andonBoard'])->name('iot.andon-board');
        Route::get('analytics/downtime-pareto', [AnalyticsController::class, 'downtimePareto'])->name('iot.analytics.downtime-pareto');
        Route::get('analytics/energy-consumption', [AnalyticsController::class, 'energyConsumption'])->name('iot.analytics.energy-consumption');
        Route::get('compliance/report', [ComplianceController::class, 'report'])->name('iot.compliance.report');
    });
