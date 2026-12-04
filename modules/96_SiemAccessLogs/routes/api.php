<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SiemAccessLogs\Http\Controllers\AccessLogController;
use Modules\SiemAccessLogs\Http\Controllers\ComplianceExportController;
use Modules\SiemAccessLogs\Http\Controllers\SessionController;
use Modules\SiemAccessLogs\Http\Controllers\TechnicalLogController;
use Modules\SiemAccessLogs\Http\Controllers\TelemetryController;

/*
|--------------------------------------------------------------------------
| Technical logs, errors and access management — SIEM (Mod 113 / Issue #359)
|--------------------------------------------------------------------------
*/

// Self service: every signed-in member lists and ends the sessions of the own devices.
Route::prefix('api/v1/security/me')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->name('siem.me.')
    ->group(function (): void {
        Route::get('sessions', [SessionController::class, 'mine'])->name('sessions.index');
        Route::post('sessions/revoke-all', [SessionController::class, 'revokeAllMine'])->name('sessions.revoke-all');
        Route::delete('sessions/{id}', [SessionController::class, 'revokeMine'])->whereUuid('id')->name('sessions.revoke');
    });

// Tenant administrators, CISO and DPO (module "siem"): the whole SIEM console.
Route::prefix('api/v1/security')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:siem'])
    ->name('siem.')
    ->group(function (): void {
        Route::get('dashboard', [AccessLogController::class, 'dashboard'])->name('dashboard');

        Route::get('sessions', [SessionController::class, 'index'])->name('sessions.index');
        Route::post('sessions/revoke-all', [SessionController::class, 'revokeAll'])->name('sessions.revoke-all');
        Route::delete('sessions/{id}', [SessionController::class, 'revoke'])->whereUuid('id')->name('sessions.revoke');

        Route::get('access-logs', [AccessLogController::class, 'index'])->name('access-logs.index');
        Route::get('access-logs/verify-chain', [AccessLogController::class, 'verifyChain'])->name('access-logs.verify-chain');
        Route::get('personal-data-journal', [AccessLogController::class, 'journal'])->name('personal-data-journal.index');

        Route::get('technical-errors', [TechnicalLogController::class, 'index'])->name('technical-errors.index');
        Route::get('technical-errors/trace/{traceId}', [TechnicalLogController::class, 'trace'])->where('traceId', '[0-9a-fA-F]{32}')->name('technical-errors.trace');

        Route::post('compliance-exports', [ComplianceExportController::class, 'store'])->name('compliance-exports.store');
    });

// Error reports of the signed-in clients and services (Angular, WPF, Flutter, .NET microservices, workers).
Route::prefix('api/v1/telemetry')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'throttle:240,1'])
    ->name('siem.telemetry.')
    ->group(function (): void {
        Route::post('errors', [TelemetryController::class, 'store'])->name('errors.store');
    });

// Before sign-in there is no session: strict throttle, client components only, no tenant.
Route::prefix('api/v1/telemetry')
    ->middleware(['api', 'locale', 'throttle:'.(string) config('siem.telemetry.public_throttle', '30,1')])
    ->name('siem.telemetry.')
    ->group(function (): void {
        Route::post('errors/public', [TelemetryController::class, 'storePublic'])->name('errors.public');
    });
