<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Observability\Http\Controllers\AlertRuleController;
use Modules\Observability\Http\Controllers\ConnectorController;
use Modules\Observability\Http\Controllers\IncidentController;
use Modules\Observability\Http\Controllers\MaintenanceController;
use Modules\Observability\Http\Controllers\MetricsController;
use Modules\Observability\Http\Controllers\ProfilerController;
use Modules\Observability\Http\Controllers\RunbookController;
use Modules\Observability\Http\Controllers\SignalsController;
use Modules\Observability\Http\Controllers\StatusPageController;
use Modules\Observability\Http\Middleware\AuthenticateMetricsScrape;

/*
|--------------------------------------------------------------------------
| Enterprise observability (Mod 202 / Issue #448)
|--------------------------------------------------------------------------
*/

// Prometheus scrape endpoint: bearer token and/or allowed addresses, never a user session.
Route::get('metrics', MetricsController::class)
    ->middleware(['throttle:120,1', AuthenticateMetricsScrape::class])
    ->name('observability.metrics');

// Performance profiler, slow query inspector and connector administration: platform administrators only (no tenant context).
Route::prefix('api/v1/admin/observability')
    ->middleware(['api', 'auth:sanctum', 'platform.admin', 'locale'])
    ->name('admin.observability.')
    ->group(function (): void {
        Route::get('profiler/slow-queries', [ProfilerController::class, 'slowQueries'])->name('profiler.slow-queries');
        Route::get('profiler/slow-endpoints', [ProfilerController::class, 'slowEndpoints'])->name('profiler.slow-endpoints');
        Route::get('profiler/statements', [ProfilerController::class, 'statements'])->name('profiler.statements');
        Route::get('profiler/noisy-neighbors', [ProfilerController::class, 'noisyNeighbors'])->name('profiler.noisy-neighbors');
        Route::get('profiler/settings', [ProfilerController::class, 'showSettings'])->name('profiler.settings.show');
        Route::put('profiler/settings', [ProfilerController::class, 'updateSettings'])->name('profiler.settings.update');

        Route::get('connectors', [ConnectorController::class, 'index'])->name('connectors.index');
        Route::post('connectors/probe', [ConnectorController::class, 'probe'])->name('connectors.probe');
        Route::get('connectors/{key}/history', [ConnectorController::class, 'history'])->where('key', '[a-z_]+')->name('connectors.history');
        Route::put('connectors/{key}/maintenance', [ConnectorController::class, 'maintenance'])->where('key', '[a-z_]+')->name('connectors.maintenance');

        // Issue #261: golden signals, trace / log explorer, SLOs, alert rules, incidents, runbooks and maintenance windows.
        Route::get('golden-signals', [SignalsController::class, 'goldenSignals'])->name('golden-signals');
        Route::get('explorer', [SignalsController::class, 'explorer'])->name('explorer');
        Route::get('slo', [SignalsController::class, 'slo'])->name('slo.index');
        Route::put('slo/{component}', [SignalsController::class, 'updateSlo'])->where('component', '[a-z_]+')->name('slo.update');

        Route::get('alert-rules', [AlertRuleController::class, 'index'])->name('alert-rules.index');
        Route::post('alert-rules', [AlertRuleController::class, 'store'])->name('alert-rules.store');
        Route::get('alert-rules/{id}', [AlertRuleController::class, 'show'])->whereUuid('id')->name('alert-rules.show');
        Route::put('alert-rules/{id}', [AlertRuleController::class, 'update'])->whereUuid('id')->name('alert-rules.update');
        Route::delete('alert-rules/{id}', [AlertRuleController::class, 'destroy'])->whereUuid('id')->name('alert-rules.destroy');

        Route::get('incidents', [IncidentController::class, 'index'])->name('incidents.index');
        Route::post('incidents/{id}/acknowledge', [IncidentController::class, 'acknowledge'])->whereUuid('id')->name('incidents.acknowledge');
        Route::post('incidents/{id}/resolve', [IncidentController::class, 'resolve'])->whereUuid('id')->name('incidents.resolve');
        Route::put('incidents/{id}/publication', [IncidentController::class, 'publish'])->whereUuid('id')->name('incidents.publish');

        Route::get('runbooks', [RunbookController::class, 'index'])->name('runbooks.index');
        Route::post('runbooks', [RunbookController::class, 'store'])->name('runbooks.store');
        Route::get('runbooks/{id}', [RunbookController::class, 'show'])->whereUuid('id')->name('runbooks.show');
        Route::put('runbooks/{id}', [RunbookController::class, 'update'])->whereUuid('id')->name('runbooks.update');
        Route::delete('runbooks/{id}', [RunbookController::class, 'destroy'])->whereUuid('id')->name('runbooks.destroy');

        Route::get('maintenance-windows', [MaintenanceController::class, 'index'])->name('maintenance.index');
        Route::post('maintenance-windows', [MaintenanceController::class, 'store'])->name('maintenance.store');
        Route::put('maintenance-windows/{id}', [MaintenanceController::class, 'update'])->whereUuid('id')->name('maintenance.update');
        Route::delete('maintenance-windows/{id}', [MaintenanceController::class, 'destroy'])->whereUuid('id')->name('maintenance.destroy');
    });

// Tenant-facing status of the institutional connectors (banner and status page): any member of the active company.
Route::prefix('api/v1/system')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->group(function (): void {
        Route::get('connector-status', [ConnectorController::class, 'summary'])->name('system.connector-status');
    });

// Public status page (Issue #261): no authentication, no tenant, rate limited per address, cached.
Route::prefix('api/v1/public')
    ->middleware(['api', 'throttle:60,1', 'locale'])
    ->group(function (): void {
        Route::get('status', [StatusPageController::class, 'show'])->name('public.status');
    });
