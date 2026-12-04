<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\DockScheduling\Http\Controllers\AppointmentController;
use Modules\DockScheduling\Http\Controllers\DockController;
use Modules\DockScheduling\Http\Controllers\DwellController;
use Modules\DockScheduling\Http\Controllers\LookupController;
use Modules\DockScheduling\Http\Controllers\PublicDockController;
use Modules\DockScheduling\Http\Controllers\YardController;

/*
|--------------------------------------------------------------------------
| Dock scheduling and yard management (Mod 237 / Issue #483)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/dock-scheduling')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:dock_scheduling'])
    ->group(function (): void {
        Route::get('lookups', [LookupController::class, 'index'])->name('dock-scheduling.lookups');
        Route::get('settings', [LookupController::class, 'showSettings'])->name('dock-scheduling.settings.show');
        Route::put('settings', [LookupController::class, 'updateSettings'])->name('dock-scheduling.settings.update');

        Route::get('docks', [DockController::class, 'index'])->name('dock-scheduling.docks.index');
        Route::post('docks', [DockController::class, 'store'])->name('dock-scheduling.docks.store');
        Route::get('docks/{id}', [DockController::class, 'show'])->whereUuid('id')->name('dock-scheduling.docks.show');
        Route::put('docks/{id}', [DockController::class, 'update'])->whereUuid('id')->name('dock-scheduling.docks.update');
        Route::delete('docks/{id}', [DockController::class, 'destroy'])->whereUuid('id')->name('dock-scheduling.docks.destroy');
        Route::get('slot-estimate', [DockController::class, 'estimate'])->name('dock-scheduling.slot-estimate');
        Route::get('availability', [DockController::class, 'availability'])->name('dock-scheduling.availability');

        Route::get('appointments', [AppointmentController::class, 'index'])->name('dock-scheduling.appointments.index');
        Route::post('appointments', [AppointmentController::class, 'store'])->name('dock-scheduling.appointments.store');
        Route::post('purchase-orders/{id}/appointment', [AppointmentController::class, 'fromPurchaseOrder'])->whereUuid('id')->name('dock-scheduling.purchase-orders.appointment');
        Route::get('appointments/{id}', [AppointmentController::class, 'show'])->whereUuid('id')->name('dock-scheduling.appointments.show');
        Route::put('appointments/{id}', [AppointmentController::class, 'update'])->whereUuid('id')->name('dock-scheduling.appointments.update');
        Route::post('appointments/{id}/reschedule', [AppointmentController::class, 'reschedule'])->whereUuid('id')->name('dock-scheduling.appointments.reschedule');
        Route::post('appointments/{id}/cancel', [AppointmentController::class, 'cancel'])->whereUuid('id')->name('dock-scheduling.appointments.cancel');
        Route::post('appointments/{id}/booking-link', [AppointmentController::class, 'bookingLink'])->whereUuid('id')->name('dock-scheduling.appointments.booking-link');

        Route::get('yard/board', [YardController::class, 'board'])->name('dock-scheduling.yard.board');
        Route::get('yard-display', [YardController::class, 'display'])->name('dock-scheduling.yard.display');
        Route::post('yard/{appointmentId}/call-to-dock', [YardController::class, 'callToDock'])->whereUuid('appointmentId')->name('dock-scheduling.yard.call-to-dock');
        Route::post('yard/{appointmentId}/start-operations', [YardController::class, 'startOperations'])->whereUuid('appointmentId')->name('dock-scheduling.yard.start-operations');
        Route::post('yard/{appointmentId}/complete-operations', [YardController::class, 'completeOperations'])->whereUuid('appointmentId')->name('dock-scheduling.yard.complete-operations');
        Route::post('yard/{appointmentId}/gate-exit', [YardController::class, 'gateExit'])->whereUuid('appointmentId')->name('dock-scheduling.yard.gate-exit');
        Route::post('yard/{appointmentId}/force-majeure', [YardController::class, 'forceMajeure'])->whereUuid('appointmentId')->name('dock-scheduling.yard.force-majeure');

        Route::get('dwell-records', [DwellController::class, 'index'])->name('dock-scheduling.dwell.index');
        Route::get('dwell-records/kpis', [DwellController::class, 'kpis'])->name('dock-scheduling.dwell.kpis');
        Route::get('dwell-records/{appointmentId}/certificate', [DwellController::class, 'certificate'])->whereUuid('appointmentId')->name('dock-scheduling.dwell.certificate');
    });

// Carrier self-booking portal and gate kiosk: the unguessable token of the link (stored hashed), the signed QR code or reference + plate is the credential and
// selects the tenant; throttled by IP. No sign-in.
Route::prefix('api/v1/public')
    ->middleware(['api', 'locale', 'throttle:'.(int) config('dock_scheduling.public_throttle', 30).',1'])
    ->group(function (): void {
        Route::get('dock-scheduling/dictionary', [PublicDockController::class, 'dictionary'])->name('dock-scheduling.public.dictionary');
        Route::get('dock-booking/{token}', [PublicDockController::class, 'show'])->name('dock-scheduling.public.booking.show');
        Route::post('dock-booking/{token}/confirm', [PublicDockController::class, 'confirm'])->name('dock-scheduling.public.booking.confirm');
        Route::get('dock-booking/{token}/pass', [PublicDockController::class, 'pass'])->name('dock-scheduling.public.booking.pass');
        Route::post('dock-kiosk/lookup', [PublicDockController::class, 'lookup'])->name('dock-scheduling.public.kiosk.lookup');
        Route::post('dock-kiosk/check-in', [PublicDockController::class, 'checkIn'])->name('dock-scheduling.public.kiosk.check-in');
    });
