<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Fleet\Http\Controllers\AssignmentController;
use Modules\Fleet\Http\Controllers\DashboardController;
use Modules\Fleet\Http\Controllers\DeadlineController;
use Modules\Fleet\Http\Controllers\ExpenseController;
use Modules\Fleet\Http\Controllers\FiscalController;
use Modules\Fleet\Http\Controllers\FleetAnalyticsController;
use Modules\Fleet\Http\Controllers\FringeBenefitController;
use Modules\Fleet\Http\Controllers\FuelEntryController;
use Modules\Fleet\Http\Controllers\IncidentController;
use Modules\Fleet\Http\Controllers\PoolBookingController;
use Modules\Fleet\Http\Controllers\ScheduledServiceController;
use Modules\Fleet\Http\Controllers\ServiceRecordController;
use Modules\Fleet\Http\Controllers\VehicleAssignCommandController;
use Modules\Fleet\Http\Controllers\VehicleController;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Company vehicles. module.access:fleet lets every member read (GET) and only the roles with write access of
| config/permissions.php change anything; the policy keeps the records inside the company.
*/
Route::prefix('api/v1/fleet')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:fleet'])
    ->name('api.v1.fleet.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::get('/dashboard', [DashboardController::class, 'summary'])->name('dashboard');

        Route::get('/vehicles', [VehicleController::class, 'index'])->name('vehicles.index');
        Route::post('/vehicles', [VehicleController::class, 'store'])->name('vehicles.store');
        Route::get('/vehicles/{id}', [VehicleController::class, 'show'])->name('vehicles.show');
        Route::put('/vehicles/{id}', [VehicleController::class, 'update'])->name('vehicles.update');
        Route::delete('/vehicles/{id}', [VehicleController::class, 'destroy'])->name('vehicles.destroy');
        Route::get('/vehicles/{id}/costs', [VehicleController::class, 'costs'])->name('vehicles.costs');

        Route::post('/vehicles/{id}/assign', [VehicleAssignCommandController::class, 'assign'])->name('vehicles.assign');

        Route::post('/fiscal/preview', [FiscalController::class, 'preview'])->name('fiscal.preview');
        Route::get('/aci-tariffs', [FiscalController::class, 'tariffs'])->name('aci-tariffs.index');
        Route::post('/aci-tariffs', [FiscalController::class, 'storeTariff'])->name('aci-tariffs.store');
        Route::delete('/aci-tariffs/{id}', [FiscalController::class, 'destroyTariff'])->name('aci-tariffs.destroy');

        Route::get('/analytics/cost-per-km', [FleetAnalyticsController::class, 'costPerKm'])->name('analytics.cost-per-km');
        Route::get('/compliance/upcoming', [FleetAnalyticsController::class, 'upcoming'])->name('compliance.upcoming');

        Route::get('/expenses', [ExpenseController::class, 'index'])->name('expenses.index');
        Route::post('/expenses', [ExpenseController::class, 'store'])->name('expenses.store');
        Route::post('/expenses/import', [ExpenseController::class, 'import'])->name('expenses.import');
        Route::get('/expenses/{id}', [ExpenseController::class, 'show'])->name('expenses.show');
        Route::put('/expenses/{id}', [ExpenseController::class, 'update'])->name('expenses.update');
        Route::post('/expenses/{id}/link-invoice', [ExpenseController::class, 'linkInvoice'])->name('expenses.link-invoice');
        Route::delete('/expenses/{id}', [ExpenseController::class, 'destroy'])->name('expenses.destroy');
        Route::get('/import-batches', [ExpenseController::class, 'batches'])->name('import-batches.index');

        Route::get('/fringe-benefits', [FringeBenefitController::class, 'index'])->name('fringe-benefits.index');
        Route::post('/fringe-benefits/calculate', [FringeBenefitController::class, 'calculate'])->name('fringe-benefits.calculate');
        Route::post('/fringe-benefits/swiss-vat', [FringeBenefitController::class, 'registerSwissVat'])->name('fringe-benefits.swiss-vat');

        Route::get('/pool-bookings', [PoolBookingController::class, 'index'])->name('pool-bookings.index');
        Route::get('/pool-bookings/availability', [PoolBookingController::class, 'availability'])->name('pool-bookings.availability');
        Route::post('/pool-bookings', [PoolBookingController::class, 'store'])->name('pool-bookings.store');
        Route::post('/pool-bookings/{id}/start', [PoolBookingController::class, 'start'])->name('pool-bookings.start');
        Route::post('/pool-bookings/{id}/complete', [PoolBookingController::class, 'complete'])->name('pool-bookings.complete');
        Route::post('/pool-bookings/{id}/cancel', [PoolBookingController::class, 'cancel'])->name('pool-bookings.cancel');

        Route::get('/assignments', [AssignmentController::class, 'index'])->name('assignments.index');
        Route::post('/assignments', [AssignmentController::class, 'store'])->name('assignments.store');
        Route::get('/assignments/{id}', [AssignmentController::class, 'show'])->name('assignments.show');
        Route::put('/assignments/{id}', [AssignmentController::class, 'update'])->name('assignments.update');
        Route::post('/assignments/{id}/end', [AssignmentController::class, 'end'])->name('assignments.end');
        Route::delete('/assignments/{id}', [AssignmentController::class, 'destroy'])->name('assignments.destroy');

        Route::get('/fuel-entries', [FuelEntryController::class, 'index'])->name('fuel-entries.index');
        Route::post('/fuel-entries', [FuelEntryController::class, 'store'])->name('fuel-entries.store');
        Route::get('/fuel-entries/{id}', [FuelEntryController::class, 'show'])->name('fuel-entries.show');
        Route::put('/fuel-entries/{id}', [FuelEntryController::class, 'update'])->name('fuel-entries.update');
        Route::delete('/fuel-entries/{id}', [FuelEntryController::class, 'destroy'])->name('fuel-entries.destroy');

        Route::get('/services', [ServiceRecordController::class, 'index'])->name('services.index');
        Route::post('/services', [ServiceRecordController::class, 'store'])->name('services.store');
        Route::get('/services/{id}', [ServiceRecordController::class, 'show'])->name('services.show');
        Route::put('/services/{id}', [ServiceRecordController::class, 'update'])->name('services.update');
        Route::delete('/services/{id}', [ServiceRecordController::class, 'destroy'])->name('services.destroy');

        Route::get('/scheduled-services', [ScheduledServiceController::class, 'index'])->name('scheduled-services.index');
        Route::post('/scheduled-services', [ScheduledServiceController::class, 'store'])->name('scheduled-services.store');
        Route::get('/scheduled-services/{id}', [ScheduledServiceController::class, 'show'])->name('scheduled-services.show');
        Route::put('/scheduled-services/{id}', [ScheduledServiceController::class, 'update'])->name('scheduled-services.update');
        Route::delete('/scheduled-services/{id}', [ScheduledServiceController::class, 'destroy'])->name('scheduled-services.destroy');

        Route::get('/deadlines', [DeadlineController::class, 'index'])->name('deadlines.index');
        Route::post('/deadlines', [DeadlineController::class, 'store'])->name('deadlines.store');
        Route::get('/deadlines/{id}', [DeadlineController::class, 'show'])->name('deadlines.show');
        Route::put('/deadlines/{id}', [DeadlineController::class, 'update'])->name('deadlines.update');
        Route::post('/deadlines/{id}/renew', [DeadlineController::class, 'renew'])->name('deadlines.renew');
        Route::post('/deadlines/{id}/complete', [DeadlineController::class, 'complete'])->name('deadlines.complete');
        Route::delete('/deadlines/{id}', [DeadlineController::class, 'destroy'])->name('deadlines.destroy');

        Route::get('/incidents', [IncidentController::class, 'index'])->name('incidents.index');
        Route::post('/incidents', [IncidentController::class, 'store'])->name('incidents.store');
        Route::get('/incidents/{id}', [IncidentController::class, 'show'])->name('incidents.show');
        Route::put('/incidents/{id}', [IncidentController::class, 'update'])->name('incidents.update');
        Route::post('/incidents/{id}/pay', [IncidentController::class, 'pay'])->name('incidents.pay');
        Route::delete('/incidents/{id}', [IncidentController::class, 'destroy'])->name('incidents.destroy');
    });
