<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use App\Models\User;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Modules\Fleet\Models\FleetDeadline;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Notifications\FleetAlertNotification;

/**
 * Evaluates the compliance deadlines and the lease mileage caps of a company and alerts the people who keep the fleet. An open
 * deadline is alerted once when it comes within 60 days, again within 30 days, within 7 days and when it is overdue (the stage only
 * moves forward: a deadline is never alerted twice for the same stage, and a renewed deadline starts again with its successor). A
 * lease cap is alerted once when the projection exceeds the limit and once more when the limit is exceeded; the alert is
 * cleared when the vehicle is back inside the cap.
 */
final readonly class DeadlineAlertService
{
    /** Roles of the company that receive the fleet alerts. */
    public const array Recipients = ['owner', 'admin', 'technician', 'procurement_manager'];

    private const array LeaseStages = ['projected' => 1, 'exceeded' => 2];

    public function __construct(private LeaseCapService $leaseCaps) {}

    /**
     * @return array{deadline_alerts: int, lease_cap_alerts: int}
     */
    public function evaluate(string $tenantId, ?Carbon $today = null): array
    {
        $today = ($today ?? Carbon::today())->copy()->startOfDay();
        $recipients = $this->recipients($tenantId);

        return [
            'deadline_alerts' => $this->evaluateDeadlines($tenantId, $today, $recipients),
            'lease_cap_alerts' => $this->evaluateLeaseCaps($tenantId, $today, $recipients),
        ];
    }

    /**
     * Alert stage of a number of days to the expiry: null when the deadline is more than 60 days away.
     */
    public static function stageFor(int $daysToExpiry): ?string
    {
        return match (true) {
            $daysToExpiry < 0 => 'overdue',
            $daysToExpiry <= 7 => '7',
            $daysToExpiry <= 30 => '30',
            $daysToExpiry <= 60 => '60',
            default => null,
        };
    }

    /**
     * @param  list<string>  $recipients
     */
    private function evaluateDeadlines(string $tenantId, Carbon $today, array $recipients): int
    {
        $alerts = 0;
        $deadlines = FleetDeadline::query()->with('vehicle')->where('tenant_id', $tenantId)->where('status', FleetDeadline::Open)->get();

        foreach ($deadlines as $deadline) {
            $stage = self::stageFor((int) $today->diffInDays($deadline->expires_on->copy()->startOfDay(), false));

            if ($stage === null || $this->rank($stage) <= $this->rank($deadline->alert_stage)) {
                continue;
            }

            $this->notify($recipients, 'FLEET_FISCAL.ALERT_DEADLINE', [
                'vehicle_id' => $deadline->vehicle_id,
                'license_plate' => $deadline->vehicle?->license_plate,
                'deadline_id' => $deadline->id,
                'deadline_type' => $deadline->deadline_type,
                'expires_on' => $deadline->expires_on->toDateString(),
                'stage' => $stage,
            ]);
            $deadline->forceFill(['alert_stage' => $stage, 'last_alerted_at' => now()])->save();
            $alerts++;
        }

        return $alerts;
    }

    /**
     * @param  list<string>  $recipients
     */
    private function evaluateLeaseCaps(string $tenantId, Carbon $today, array $recipients): int
    {
        $alerts = 0;
        $vehicles = FleetVehicle::query()->where('tenant_id', $tenantId)->whereNotNull('contract_mileage_limit_km')->whereNotIn('status', [FleetVehicle::Sold, FleetVehicle::Disposed])->get();

        foreach ($vehicles as $vehicle) {
            $projection = $this->leaseCaps->projection($vehicle, $today);
            $stage = match ($projection['status'] ?? null) {
                LeaseCapService::Exceeded => 'exceeded',
                LeaseCapService::ProjectedOverrun => 'projected',
                default => null,
            };

            if ($projection === null || $stage === null) {
                if ($vehicle->lease_cap_alert_stage !== null) {
                    $vehicle->forceFill(['lease_cap_alert_stage' => null])->save();
                }

                continue;
            }

            if (self::LeaseStages[$stage] <= (self::LeaseStages[$vehicle->lease_cap_alert_stage ?? ''] ?? 0)) {
                continue;
            }

            $this->notify($recipients, 'FLEET_FISCAL.ALERT_LEASE_CAP', [
                'vehicle_id' => $vehicle->id,
                'license_plate' => $vehicle->license_plate,
                'stage' => $stage,
                'limit_km' => $projection['limit_km'],
                'driven_km' => $projection['driven_km'],
                'projected_end_mileage_km' => $projection['projected_end_mileage_km'],
                'overrun_km' => $projection['overrun_km'],
            ]);
            $vehicle->forceFill(['lease_cap_alert_stage' => $stage])->save();
            $alerts++;
        }

        return $alerts;
    }

    private function rank(?string $stage): int
    {
        $index = $stage === null ? false : array_search($stage, FleetDeadline::AlertStages, true);

        return $index === false ? 0 : $index + 1;
    }

    /**
     * @param  list<string>  $recipients
     * @param  array<string, mixed>  $payload
     */
    private function notify(array $recipients, string $activity, array $payload): void
    {
        if ($recipients === []) {
            return;
        }

        Notification::send(User::query()->whereIn('id', $recipients)->get(), new FleetAlertNotification($activity, $payload));
    }

    /**
     * @return list<string>
     */
    private function recipients(string $tenantId): array
    {
        $relation = (new User)->tenants();

        return array_values(array_unique(array_map('strval', DB::table($relation->getTable())
            ->where($relation->getRelatedPivotKeyName(), $tenantId)
            ->whereIn('role', self::Recipients)
            ->pluck($relation->getForeignPivotKeyName())
            ->all())));
    }
}
