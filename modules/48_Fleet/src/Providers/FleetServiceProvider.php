<?php

declare(strict_types=1);

namespace Modules\Fleet\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Fleet\Console\EvaluateFleetDeadlinesCommand;
use Modules\Fleet\Models\FleetAciTariff;
use Modules\Fleet\Models\FleetDeadline;
use Modules\Fleet\Models\FleetExpenseLog;
use Modules\Fleet\Models\FleetFringeBenefitResult;
use Modules\Fleet\Models\FleetFuelEntry;
use Modules\Fleet\Models\FleetImportBatch;
use Modules\Fleet\Models\FleetIncident;
use Modules\Fleet\Models\FleetPoolBooking;
use Modules\Fleet\Models\FleetScheduledService;
use Modules\Fleet\Models\FleetServiceRecord;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Models\FleetVehicleAssignment;
use Modules\Fleet\Policies\FleetPolicy;

/**
 * Registers the routes and the policy of the Fleet (company vehicles) module.
 */
final class FleetServiceProvider extends ServiceProvider
{
    /**
     * Bootstrap the module.
     */
    public function boot(): void
    {
        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        });

        if ($this->app->runningInConsole()) {
            $this->commands([EvaluateFleetDeadlinesCommand::class]);
        }

        foreach ([
            FleetVehicle::class,
            FleetVehicleAssignment::class,
            FleetAciTariff::class,
            FleetExpenseLog::class,
            FleetFringeBenefitResult::class,
            FleetImportBatch::class,
            FleetPoolBooking::class,
            FleetFuelEntry::class,
            FleetServiceRecord::class,
            FleetScheduledService::class,
            FleetDeadline::class,
            FleetIncident::class,
        ] as $model) {
            Gate::policy($model, FleetPolicy::class);
        }
    }
}
