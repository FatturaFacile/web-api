<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController;
use Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController;
use Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController;

/*
|--------------------------------------------------------------------------
| Tenant sandbox and demo provisioning (Mod 105 / Issue #351)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1')->group(function (): void {
    // Public demo launcher on the login page: anonymous, throttled per IP address. The access token returned by the launch is the credential of the environment.
    Route::prefix('demo')->middleware(['api', 'locale'])->group(function (): void {
        Route::get('catalog', [DemoLaunchController::class, 'catalog'])->middleware('throttle:sandbox-demo-public')->name('sandbox.demo.catalog');
        Route::post('environments', [DemoLaunchController::class, 'create'])->middleware('throttle:sandbox-demo-launch')->name('sandbox.demo.launch');
        Route::get('environments/{id}', [DemoLaunchController::class, 'show'])->whereUuid('id')->middleware('throttle:sandbox-demo-public')->name('sandbox.demo.status');
        Route::post('environments/{id}/session', [DemoLaunchController::class, 'session'])->whereUuid('id')->middleware('throttle:sandbox-demo-public')->name('sandbox.demo.session');
    });

    Route::middleware(['api', 'auth:sanctum', 'tenant', 'locale'])->group(function (): void {
        // Inside a sandbox: every member (a persona must be able to switch back, whatever its role), refused by the handlers for a tenant that is not a sandbox.
        Route::prefix('sandbox/current')->middleware('module.access:sandbox_demo')->group(function (): void {
            Route::get('/', [SandboxSessionController::class, 'current'])->name('sandbox.current');
            Route::post('persona', [SandboxSessionController::class, 'persona'])->name('sandbox.current.persona');
            Route::post('reset', [SandboxSessionController::class, 'resetCurrent'])->name('sandbox.current.reset');
            Route::get('sinkhole-logs', [SandboxSessionController::class, 'sinkholeLogs'])->name('sandbox.current.sinkhole');
        });

        // Tenant administration of the staging sandboxes: owners and administrators of the production tenant.
        Route::prefix('sandbox/environments')->middleware('module.access:sandbox_admin')->group(function (): void {
            Route::get('/', [SandboxAdminController::class, 'index'])->name('sandbox.environments.index');
            Route::post('clone', [SandboxAdminController::class, 'clone'])->name('sandbox.environments.clone');
            Route::get('{id}', [SandboxAdminController::class, 'show'])->whereUuid('id')->name('sandbox.environments.show');
            Route::post('{id}/reset', [SandboxAdminController::class, 'reset'])->whereUuid('id')->name('sandbox.environments.reset');
            Route::delete('{id}', [SandboxAdminController::class, 'destroy'])->whereUuid('id')->name('sandbox.environments.destroy');
            Route::get('{id}/sinkhole-logs', [SandboxAdminController::class, 'sinkholeLogs'])->whereUuid('id')->name('sandbox.environments.sinkhole');
        });
    });
});
