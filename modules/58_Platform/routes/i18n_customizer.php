<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Platform\Localization\Customizer\Http\Controllers\BundleController;
use Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController;
use Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController;
use Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale;

/*
|--------------------------------------------------------------------------
| i18n customizer (Mod 131, issue #377)
|--------------------------------------------------------------------------
|
| The merged bundle is public (the sign-in page needs it) and cached by ETag; a tenant is honoured only for a signed-in member of it.
| The terminology management (/admin/*) and the aliases of the issue (/overrides/export, /overrides/import) belong to the
| administrators of the company: TranslationPolicy (owners, administrators, ERP consultants), checked by the form requests.
*/
Route::get('api/v1/i18n/bundles/{locale}', [BundleController::class, 'show'])
    ->middleware(['api', 'throttle:240,1'])
    ->where('locale', '[A-Za-z_\-]+')
    ->name('api.v1.i18n.bundles.show');

Route::prefix('api/v1/i18n')
    ->middleware(['api', 'auth:sanctum', 'tenant', ResolveRequestLocale::class])
    ->name('api.v1.i18n.')
    ->group(function (): void {
        Route::get('realtime', [CustomizerAdminController::class, 'realtime'])->name('realtime');

        Route::prefix('admin')->name('admin.')->group(function (): void {
            Route::get('entries', [CustomizerAdminController::class, 'entries'])->name('entries');
            Route::put('overrides', [CustomizerAdminController::class, 'upsert'])->name('overrides.upsert');
            Route::delete('overrides', [CustomizerAdminController::class, 'destroy'])->name('overrides.destroy');

            Route::get('presets', [CustomizerPresetController::class, 'index'])->name('presets.index');
            Route::get('presets/{presetCode}/preview', [CustomizerPresetController::class, 'preview'])->where('presetCode', '[A-Za-z0-9_\-]+')->name('presets.preview');
            Route::post('presets/{presetCode}/apply', [CustomizerPresetController::class, 'apply'])->where('presetCode', '[A-Za-z0-9_\-]+')->name('presets.apply');
            Route::post('presets/{presetCode}/rollback', [CustomizerPresetController::class, 'rollback'])->where('presetCode', '[A-Za-z0-9_\-]+')->name('presets.rollback');

            Route::get('export', [CustomizerAdminController::class, 'export'])->name('export');
            Route::post('import', [CustomizerAdminController::class, 'import'])->middleware('throttle:20,1')->name('import');
        });

        Route::get('overrides/export', [CustomizerAdminController::class, 'export'])->name('overrides.export');
        Route::post('overrides/import', [CustomizerAdminController::class, 'import'])->middleware('throttle:20,1')->name('overrides.import');
    });
