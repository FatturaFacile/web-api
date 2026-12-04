<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Wms\Http\Controllers\Scanning\ScanCountController;
use Modules\Wms\Http\Controllers\Scanning\ScanEventController;
use Modules\Wms\Http\Controllers\Scanning\ScanLookupController;
use Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController;
use Modules\Wms\Http\Controllers\Scanning\ScannerProfileController;
use Modules\Wms\Http\Controllers\Scanning\ScanSyncController;
use Modules\Wms\Http\Controllers\Scanning\ScanSyncSettingController;
use Modules\Wms\Http\Controllers\Scanning\ScanWorkflowController;
use Modules\Wms\Scanning\Enums\ScanWorkflow;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Mobile and handheld scanning (Mod 055, issue 342): GS1 / EPC decoding and resolution, guided receiving, putaway, picking, packing
| and count flows with feedback directives, burst counting, the offline sync engine (snapshot pull, idempotent push, conflicts),
| the scanner device registry with provisioning profiles for Zebra DataWedge, Honeywell, Datalogic, UHF RFID and camera terminals,
| and the scan activity log. Same access rules as the rest of the WMS (module.access:wms).
*/
Route::prefix('api/v1/wms')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:wms'])
    ->name('api.v1.wms.scanning.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::post('/scanning/decode', [ScanLookupController::class, 'decode'])->name('decode');
        Route::post('/scanning/resolve', [ScanLookupController::class, 'resolve'])->name('resolve');
        Route::get('/scanning/reference', [ScanLookupController::class, 'reference'])->name('reference');
        Route::get('/scanning/events', [ScanEventController::class, 'index'])->name('events.index');
        Route::get('/scanning/overview', [ScanEventController::class, 'overview'])->name('overview');
        Route::post('/scanning/workflows/{workflow}/verify', [ScanWorkflowController::class, 'verify'])->whereIn('workflow', ScanWorkflow::guided())->name('workflows.verify');
        Route::post('/scanning/workflows/{workflow}/commit', [ScanWorkflowController::class, 'commit'])->whereIn('workflow', ScanWorkflow::guided())->name('workflows.commit');

        Route::post('/inventory-counts/{id}/scan-burst', [ScanCountController::class, 'burst'])->name('counts.burst');
        Route::get('/inventory-counts/{id}/summary', [ScanCountController::class, 'summary'])->name('counts.summary');
        Route::post('/inventory-counts/{id}/reconcile', [ScanCountController::class, 'reconcile'])->name('counts.reconcile');

        Route::post('/sync/pull', [ScanSyncController::class, 'pull'])->name('sync.pull');
        Route::post('/sync/push', [ScanSyncController::class, 'push'])->name('sync.push');
        Route::get('/sync/logs', [ScanSyncController::class, 'index'])->name('sync.logs');
        Route::get('/sync/conflicts', [ScanSyncController::class, 'conflicts'])->name('sync.conflicts');
        Route::post('/sync/conflicts/{id}/resolve', [ScanSyncController::class, 'resolve'])->name('sync.conflicts.resolve');
        Route::get('/sync/settings', [ScanSyncSettingController::class, 'show'])->name('sync.settings.show');
        Route::put('/sync/settings', [ScanSyncSettingController::class, 'update'])->name('sync.settings.update');

        Route::get('/devices', [ScannerDeviceController::class, 'index'])->name('devices.index');
        Route::post('/devices/register', [ScannerDeviceController::class, 'register'])->name('devices.register');
        Route::get('/devices/{id}', [ScannerDeviceController::class, 'show'])->name('devices.show');
        Route::put('/devices/{id}', [ScannerDeviceController::class, 'update'])->name('devices.update');
        Route::delete('/devices/{id}', [ScannerDeviceController::class, 'destroy'])->name('devices.destroy');
        Route::post('/devices/{id}/heartbeat', [ScannerDeviceController::class, 'heartbeat'])->name('devices.heartbeat');
        Route::get('/devices/{id}/provisioning', [ScannerDeviceController::class, 'provisioning'])->name('devices.provisioning');

        Route::get('/scanner-profiles', [ScannerProfileController::class, 'index'])->name('profiles.index');
        Route::post('/scanner-profiles', [ScannerProfileController::class, 'store'])->name('profiles.store');
        Route::get('/scanner-profiles/{id}', [ScannerProfileController::class, 'show'])->name('profiles.show');
        Route::put('/scanner-profiles/{id}', [ScannerProfileController::class, 'update'])->name('profiles.update');
        Route::delete('/scanner-profiles/{id}', [ScannerProfileController::class, 'destroy'])->name('profiles.destroy');
    });
