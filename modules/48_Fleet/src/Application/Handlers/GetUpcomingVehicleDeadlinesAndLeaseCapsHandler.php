<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Handlers;

use Illuminate\Support\Carbon;
use Modules\Fleet\Application\Queries\GetUpcomingVehicleDeadlinesAndLeaseCapsQuery;
use Modules\Fleet\Models\FleetDeadline;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Services\DeadlineAlertService;
use Modules\Fleet\Services\LeaseCapService;

/**
 * The open deadlines that expire within 60 days or are overdue, bucketed at 60 / 30 / 7 days, and the vehicles whose lease mileage cap
 * is approached, projected to be exceeded or exceeded. A deadline counts in the nearest bucket only (a deadline in 5 days is a 7-day
 * deadline, not also a 30-day one).
 */
final readonly class GetUpcomingVehicleDeadlinesAndLeaseCapsHandler
{
    public function __construct(private LeaseCapService $leaseCaps) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetUpcomingVehicleDeadlinesAndLeaseCapsQuery $query): array
    {
        $today = Carbon::today();
        $summary = ['days_60' => 0, 'days_30' => 0, 'days_7' => 0, 'overdue' => 0, 'lease_cap_warnings' => 0];
        $items = [];

        $deadlines = FleetDeadline::query()
            ->with('vehicle:id,license_plate,make,model')
            ->where('tenant_id', $query->tenantId)
            ->where('status', FleetDeadline::Open)
            ->when($query->vehicleId !== null, static fn ($builder) => $builder->where('vehicle_id', $query->vehicleId))
            ->whereDate('expires_on', '<=', $today->copy()->addDays(60)->toDateString())
            ->orderBy('expires_on')
            ->get();

        foreach ($deadlines as $deadline) {
            $days = (int) $today->diffInDays($deadline->expires_on->copy()->startOfDay(), false);
            $stage = DeadlineAlertService::stageFor($days);

            if ($stage === null) {
                continue;
            }

            $summary[$stage === 'overdue' ? 'overdue' : 'days_'.$stage]++;
            $items[] = [
                'id' => $deadline->id,
                'vehicle_id' => $deadline->vehicle_id,
                'license_plate' => $deadline->vehicle?->license_plate,
                'deadline_type' => $deadline->deadline_type,
                'expires_on' => $deadline->expires_on->toDateString(),
                'days_to_expiry' => $days,
                'stage' => $stage,
                'alert_stage' => $deadline->alert_stage,
                'cost' => $deadline->cost,
                'currency' => $deadline->currency,
            ];
        }

        $caps = [];
        $vehicles = FleetVehicle::query()
            ->where('tenant_id', $query->tenantId)
            ->whereNotNull('contract_mileage_limit_km')
            ->whereNotIn('status', [FleetVehicle::Sold, FleetVehicle::Disposed])
            ->when($query->vehicleId !== null, static fn ($builder) => $builder->whereKey($query->vehicleId))
            ->orderBy('license_plate')
            ->get();

        foreach ($vehicles as $vehicle) {
            $projection = $this->leaseCaps->projection($vehicle, $today);

            if ($projection === null || $projection['status'] === LeaseCapService::Ok) {
                continue;
            }

            $summary['lease_cap_warnings']++;
            $caps[] = ['vehicle_id' => $vehicle->id, 'license_plate' => $vehicle->license_plate, 'make' => $vehicle->make, 'model' => $vehicle->model, 'contract_ends_on' => $vehicle->contract_ends_on?->toDateString(), ...$projection];
        }

        return ['summary' => $summary, 'deadlines' => $items, 'lease_caps' => $caps];
    }
}
