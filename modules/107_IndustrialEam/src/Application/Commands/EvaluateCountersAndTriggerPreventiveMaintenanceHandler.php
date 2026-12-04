<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Commands;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Modules\IndustrialEam\Application\Services\WorkOrderService;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Services\PreventiveDueCalculator;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamPreventivePlan;
use Modules\IndustrialEam\Models\EamWorkOrder;

/**
 * Handler of the preventive evaluation. Plans of decommissioned assets are skipped; a plan with an open order does not generate a second one.
 */
final class EvaluateCountersAndTriggerPreventiveMaintenanceHandler
{
    public function __construct(private readonly PreventiveDueCalculator $calculator, private readonly WorkOrderService $workOrders) {}

    /**
     * @return array{evaluated: int, generated: list<EamWorkOrder>, skipped: int}
     */
    public function handle(EvaluateCountersAndTriggerPreventiveMaintenanceCommand $command): array
    {
        $now = $command->at ?? CarbonImmutable::now();
        $generated = [];
        $skipped = 0;

        $plans = EamPreventivePlan::query()
            ->with('asset')
            ->where('is_active', true)
            ->when($command->assetId !== null, static fn (Builder $query) => $query->where('asset_id', $command->assetId))
            ->when($command->planId !== null, static fn (Builder $query) => $query->whereKey($command->planId))
            ->orderBy('plan_code')
            ->get();

        foreach ($plans as $plan) {
            $asset = $plan->asset;

            if (! $asset instanceof EamAsset || $asset->status === AssetStatus::Decommissioned) {
                $skipped++;

                continue;
            }

            $metric = $plan->iot_metric_key !== null ? ($asset->iot_metrics_json[$plan->iot_metric_key] ?? null) : null;

            $due = $this->calculator->isDue(
                $plan->trigger_type,
                $plan->next_due_date !== null ? CarbonImmutable::parse($plan->next_due_date)->toDateTimeImmutable() : null,
                $plan->next_due_hours,
                $plan->next_due_strokes,
                $now->toDateTimeImmutable(),
                $asset->running_hours_counter,
                $asset->cycles_stroke_counter,
                $metric !== null ? (float) $metric : null,
                $plan->iot_threshold_value,
            );

            if (! $due) {
                continue;
            }

            $workOrder = $this->workOrders->openFromPlan($plan, $asset, $now);

            if ($workOrder instanceof EamWorkOrder) {
                $generated[] = $workOrder;
            } else {
                $skipped++;
            }
        }

        return ['evaluated' => $plans->count(), 'generated' => $generated, 'skipped' => $skipped];
    }
}
