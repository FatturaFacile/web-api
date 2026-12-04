<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PlatformScalability\Http\Controllers\DataController;
use Modules\PlatformScalability\Http\Controllers\HealthController;
use Modules\PlatformScalability\Http\Controllers\LimitsController;
use Modules\PlatformScalability\Http\Controllers\TaskController;

/*
|--------------------------------------------------------------------------
| Performance, caching, queues and scalability (Mod 264 / Issue #264)
|--------------------------------------------------------------------------
*/

// Probes for the load balancer: unauthenticated, no tenant, rate limited per address.
Route::middleware(['api', 'throttle:health'])->group(function (): void {
    Route::get('api/health', [HealthController::class, 'health'])->name('platform.health');
    Route::get('api/readiness', [HealthController::class, 'readiness'])->name('platform.readiness');
});

// Task center, paged datasets, streaming, limits and cached aggregations: every member of the tenant (module "platform_scale"); the dataset's own module decides what a user can read or import.
Route::prefix('api/v1/platform')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:platform_scale'])
    ->name('platform.')
    ->group(function (): void {
        Route::get('tasks', [TaskController::class, 'index'])->name('tasks.index');
        Route::get('tasks/{task}', [TaskController::class, 'show'])->name('tasks.show');
        Route::post('tasks/{task}/cancel', [TaskController::class, 'cancel'])->name('tasks.cancel');
        Route::get('tasks/{task}/download', [TaskController::class, 'download'])->name('tasks.download');
        Route::get('tasks/{task}/errors', [TaskController::class, 'errors'])->name('tasks.errors');

        Route::post('exports', [TaskController::class, 'export'])->name('exports.start');
        Route::post('imports', [TaskController::class, 'import'])->name('imports.start');

        Route::get('data-sources', [DataController::class, 'sources'])->name('data.sources');
        Route::get('data/{resource}', [DataController::class, 'index'])->name('data.index');
        Route::get('data/{resource}/stream', [DataController::class, 'stream'])->name('data.stream')->defaults('perf_class', 'report');

        Route::get('limits', [LimitsController::class, 'limits'])->name('limits')->defaults('perf_class', 'cached');
        Route::get('dashboard-kpis', [LimitsController::class, 'kpis'])->name('kpis')->defaults('perf_class', 'cached');
    });
