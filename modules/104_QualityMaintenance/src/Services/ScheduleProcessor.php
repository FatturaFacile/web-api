<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Support\Collection;
use Modules\AssetManagement\Exceptions\AssetOperationException;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Services\MaintenanceManagementService;
use Modules\Quality\Models\QmsInstrument;
use Modules\QualityMaintenance\Models\PlantAssetProfile;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;

/**
 * Daily processing of the maintenance schedules of the active company: opens the work order of every active plan that is due by date or by meter (the
 * time plans through the duePlans engine of the asset module, the meter plans also from the running hours and cycles of the plant profile) unless the plan
 * already has an open work order (so it can run any number of times a day), and reports the instruments whose calibration is overdue. No notification is
 * sent: the counts and codes are returned for the command output and the overview alerts.
 */
final readonly class ScheduleProcessor
{
    use ScopedToTenant;

    public function __construct(private MaintenanceManagementService $maintenance, private WorkOrderService $workOrders) {}

    /**
     * @return array{dry_run: bool, plans_due: int, meter_triggered: int, work_orders_created: int, skipped_open_work_order: int, failed: int, calibrations_overdue: int, work_order_ids: list<string>, overdue_instruments: list<string>}
     */
    public function process(bool $dryRun = false): array
    {
        $tenantId = $this->tenantId();
        $due = $this->maintenance->duePlans($tenantId)->keyBy('id');

        foreach ($this->dueByProfileMeter($due) as $plan) {
            $due->put((string) $plan->id, $plan);
        }

        $summary = ['dry_run' => $dryRun, 'plans_due' => $due->count(), 'meter_triggered' => 0, 'work_orders_created' => 0, 'skipped_open_work_order' => 0, 'failed' => 0, 'work_order_ids' => []];

        foreach ($due as $plan) {
            if (MaintenanceWorkOrder::query()->where('plan_id', $plan->id)->whereIn('status', MaintenanceManagementService::OpenStatuses)->exists()) {
                $summary['skipped_open_work_order']++;

                continue;
            }

            if (! $this->isTimeDue($plan)) {
                $summary['meter_triggered']++;
            }

            if ($dryRun) {
                $summary['work_orders_created']++;

                continue;
            }

            try {
                $summary['work_order_ids'][] = (string) $this->workOrders->generateFromPlan($plan, null, null)->id;
                $summary['work_orders_created']++;
            } catch (AssetOperationException) {
                $summary['failed']++;
            }
        }

        $overdue = QmsInstrument::query()->get()->filter(static fn (QmsInstrument $instrument): bool => $instrument->calibrationStatus() === 'overdue');

        return $summary + ['calibrations_overdue' => $overdue->count(), 'overdue_instruments' => $overdue->pluck('code')->values()->all()];
    }

    private function isTimeDue(MaintenancePlan $plan): bool
    {
        return in_array($plan->trigger_type, ['time', 'time_or_meter'], true)
            && $plan->next_due_date !== null
            && $plan->next_due_date->copy()->subDays((int) $plan->lead_time_days)->lte(now()->startOfDay());
    }

    /**
     * Meter plans whose meter is the running hours or the cycles of the plant profile and whose profile value reached the next due meter.
     *
     * @param  Collection<string, MaintenancePlan>  $already
     * @return Collection<int, MaintenancePlan>
     */
    private function dueByProfileMeter(Collection $already): Collection
    {
        $profiles = PlantAssetProfile::query()->get()->keyBy('asset_id');

        return MaintenancePlan::query()
            ->where('is_active', true)->whereNotNull('asset_id')->whereNotNull('next_due_meter')->whereNotNull('meter_code')
            ->whereIn('trigger_type', ['meter', 'time_or_meter'])
            ->get()
            ->reject(static fn (MaintenancePlan $plan): bool => $already->has((string) $plan->id))
            ->filter(static function (MaintenancePlan $plan) use ($profiles): bool {
                $profile = $profiles->get($plan->asset_id);

                if ($profile === null) {
                    return false;
                }

                $value = match ($plan->meter_code) {
                    $profile->hours_meter_code => (float) $profile->operating_hours,
                    PlantAssetProfile::CyclesMeterCode => (float) $profile->cycle_count,
                    default => null,
                };

                return $value !== null && $value >= (float) $plan->next_due_meter;
            })
            ->values();
    }
}
