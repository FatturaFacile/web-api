<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Wms\Http\Controllers\Vlm\VlmCallbackController;
use Modules\Wms\Http\Controllers\Vlm\VlmDeviceController;
use Modules\Wms\Http\Controllers\Vlm\VlmRequestController;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Vertical lift modules (Modula, Kardex, Haenel): the registered lifts, the tray requests sent to them (pick, put-away, inventory),
| the status poll, and the dispatch of the stops of a pick task that sit in a lift zone. Same access rules as the rest of the WMS
| (module.access:wms). The gateway callback is public: it is authenticated by the HMAC signature of the device.
*/
Route::prefix('api/v1/wms/vlm')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:wms'])
    ->name('api.v1.wms.vlm.')
    ->where(['id' => $uuid, 'taskId' => $uuid])
    ->group(function (): void {
        Route::get('/devices', [VlmDeviceController::class, 'index'])->name('devices.index');
        Route::post('/devices', [VlmDeviceController::class, 'store'])->name('devices.store');
        Route::get('/devices/{id}', [VlmDeviceController::class, 'show'])->name('devices.show');
        Route::put('/devices/{id}', [VlmDeviceController::class, 'update'])->name('devices.update');
        Route::delete('/devices/{id}', [VlmDeviceController::class, 'destroy'])->name('devices.destroy');
        Route::post('/devices/{id}/rotate-secret', [VlmDeviceController::class, 'rotateSecret'])->name('devices.rotate-secret');
        Route::post('/devices/{id}/ping', [VlmDeviceController::class, 'ping'])->name('devices.ping');
        Route::post('/devices/{id}/requests', [VlmRequestController::class, 'store'])->name('devices.requests.store');

        Route::get('/requests', [VlmRequestController::class, 'index'])->name('requests.index');
        Route::get('/requests/{id}', [VlmRequestController::class, 'show'])->name('requests.show');
        Route::post('/requests/{id}/poll', [VlmRequestController::class, 'poll'])->name('requests.poll');
        Route::post('/requests/{id}/cancel', [VlmRequestController::class, 'cancel'])->name('requests.cancel');
        Route::post('/requests/{id}/retry', [VlmRequestController::class, 'retry'])->name('requests.retry');

        Route::post('/picking-tasks/{taskId}/dispatch', [VlmRequestController::class, 'dispatchTask'])->name('picking-tasks.dispatch');
    });

Route::prefix('api/v1/wms/vlm')
    ->middleware(['api', 'throttle:600,1'])
    ->where(['deviceId' => $uuid])
    ->group(function (): void {
        Route::post('/callbacks/{deviceId}', [VlmCallbackController::class, 'receive'])->name('api.v1.wms.vlm.callback');
    });
