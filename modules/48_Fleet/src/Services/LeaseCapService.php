<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Illuminate\Support\Carbon;
use Modules\Fleet\Models\FleetVehicle;

/**
 * The mileage cap of a lease or rental contract against the kilometres driven. The projection spreads the kilometres driven so far
 * over the whole term of the contract (from its start to its end): `projected_end_mileage_km` is the distance the vehicle will
 * have driven at the end of the contract at the current pace, to compare with the limit of the contract.
 */
final class LeaseCapService
{
    public const string Ok = 'ok';

    public const string Warning = 'warning';

    public const string ProjectedOverrun = 'projected_overrun';

    public const string Exceeded = 'exceeded';

    /** Share of the limit (%) from which the projection raises a warning. */
    private const int WarningPercent = 90;

    /**
     * @return array{limit_km: int, driven_km: int, projected_end_mileage_km: int, overrun_km: int, remaining_km: int, usage_percent: string, projected_percent: string, status: string, contract_days_left: int|null}|null null when the vehicle has no mileage cap
     */
    public function projection(FleetVehicle $vehicle, ?Carbon $today = null): ?array
    {
        $limit = (int) $vehicle->contract_mileage_limit_km;

        if ($limit <= 0) {
            return null;
        }

        $today = ($today ?? Carbon::today())->copy()->startOfDay();
        $baseline = (int) ($vehicle->contract_start_odometer_km ?? $vehicle->initial_odometer_km);
        $driven = max(0, (int) $vehicle->odometer_km - $baseline);
        $start = ($vehicle->contract_start_date ?? $vehicle->acquired_on)?->copy()->startOfDay();
        $end = $vehicle->contract_ends_on?->copy()->startOfDay();
        $projected = $driven;
        $daysLeft = null;

        if ($start !== null && $end !== null && $end->gt($start)) {
            $total = max(1, (int) $start->diffInDays($end));
            $elapsed = min($total, max(1, (int) $start->diffInDays($today)));
            $projected = $today->gte($end) ? $driven : (int) round($driven / $elapsed * $total);
            $daysLeft = max(0, (int) $today->diffInDays($end, false));
        }

        $status = match (true) {
            $driven > $limit => self::Exceeded,
            $projected > $limit => self::ProjectedOverrun,
            $projected * 100 >= $limit * self::WarningPercent => self::Warning,
            default => self::Ok,
        };

        return [
            'limit_km' => $limit,
            'driven_km' => $driven,
            'projected_end_mileage_km' => $projected,
            'overrun_km' => max(0, $projected - $limit),
            'remaining_km' => max(0, $limit - $driven),
            'usage_percent' => number_format($driven / $limit * 100, 1, '.', ''),
            'projected_percent' => number_format($projected / $limit * 100, 1, '.', ''),
            'status' => $status,
            'contract_days_left' => $daysLeft,
        ];
    }
}
