<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PluginMarketplace\Http\Controllers\CatalogController;
use Modules\PluginMarketplace\Http\Controllers\ExecutionLogController;
use Modules\PluginMarketplace\Http\Controllers\InstalledPluginController;
use Modules\PluginMarketplace\Http\Controllers\SlotController;

/*
|--------------------------------------------------------------------------
| Plugin framework and extension marketplace (Mod 106 / Issue #256)
|--------------------------------------------------------------------------
| Management (catalog, installation, settings, circuit breaker, audit) is limited to owners and administrators (module "plugins"): an installed plugin
| holds secrets of external systems and runs code next to company data. The slots are read by every member (module "plugin_slots").
*/

$pluginId = '[a-z][a-z0-9]*(?:\.[a-z0-9][a-z0-9-]*){2,}';

Route::prefix('api/v1/plugins')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->group(function () use ($pluginId): void {
        Route::middleware('module.access:plugins')->group(function () use ($pluginId): void {
            Route::get('catalog', [CatalogController::class, 'index'])->name('plugins.catalog.index');
            Route::get('catalog/{pluginId}', [CatalogController::class, 'show'])->where('pluginId', $pluginId)->name('plugins.catalog.show');

            Route::get('installed', [InstalledPluginController::class, 'index'])->name('plugins.installed.index');
            Route::post('installed', [InstalledPluginController::class, 'store'])->name('plugins.installed.store');
            Route::get('installed/{id}', [InstalledPluginController::class, 'show'])->whereUuid('id')->name('plugins.installed.show');
            Route::post('installed/{id}/upgrade', [InstalledPluginController::class, 'upgrade'])->whereUuid('id')->name('plugins.installed.upgrade');
            Route::put('installed/{id}/settings', [InstalledPluginController::class, 'configure'])->whereUuid('id')->name('plugins.installed.settings');
            Route::patch('installed/{id}/status', [InstalledPluginController::class, 'status'])->whereUuid('id')->name('plugins.installed.status');
            Route::post('installed/{id}/circuit-breaker/reset', [InstalledPluginController::class, 'resetCircuitBreaker'])->whereUuid('id')->name('plugins.installed.circuit-reset');

            Route::get('executions', [ExecutionLogController::class, 'index'])->name('plugins.executions.index');
        });

        Route::middleware('module.access:plugin_slots')->group(function (): void {
            Route::get('slots/{slot}', [SlotController::class, 'show'])->where('slot', '[a-z]+(?:\.[a-z]+)+')->name('plugins.slots.show');
        });
    });
