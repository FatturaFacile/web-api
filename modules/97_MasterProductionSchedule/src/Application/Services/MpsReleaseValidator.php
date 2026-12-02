<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Services;

use Modules\Manufacturing\Models\MfgItem;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsRccpLoad;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * The pre-release check of a plan. Blocking: the plan was never calculated, or no bucket carries a confirmed receipt. Findings
 * that the planner must acknowledge: a negative projected balance and a work centre loaded above 100 % in a bucket that
 * receives the plan. Informational: a balance below the safety stock.
 */
final class MpsReleaseValidator
{
    /**
     * @param  list<string>  $scheduleIds  all schedules of the horizon when empty
     * @return array{
     *     can_release: bool,
     *     requires_acknowledgement: bool,
     *     blocking: list<string>,
     *     receipts: array{buckets: int, quantity: float, items: int},
     *     negative_pab: list<array{schedule_id: string, item_code: string, period_start: string, pab: float}>,
     *     below_safety_stock: list<array{schedule_id: string, item_code: string, period_start: string, pab: float, safety_stock: float}>,
     *     rccp_overloads: list<array{work_center_id: string, work_center_name: string, period_start: string, load_pct: float}>
     * }
     */
    public function validate(MpsPlanningHorizon $horizon, array $scheduleIds = []): array
    {
        $schedules = MpsItemSchedule::query()->where('mps_planning_horizon_id', $horizon->id)
            ->when($scheduleIds !== [], static fn ($query) => $query->whereIn('id', $scheduleIds))->get();
        $codes = MfgItem::query()->whereIn('id', $schedules->pluck('mfg_item_id')->all())->pluck('item_code', 'id');

        $blocking = [];
        if ($horizon->last_recalculated_at === null) {
            $blocking[] = 'plan_not_calculated';
        }

        $negative = [];
        $belowSafety = [];
        $releaseBuckets = [];
        $quantity = 0.0;
        $receiptDates = [];
        foreach ($schedules as $schedule) {
            $code = (string) ($codes[$schedule->mfg_item_id] ?? $schedule->mfg_item_id);
            foreach (MpsTimeBucket::query()->where('mps_item_schedule_id', $schedule->id)->orderBy('bucket_index')->get() as $bucket) {
                $pab = (float) $bucket->projected_available_balance_pab;
                if ($pab < 0.0) {
                    $negative[] = ['schedule_id' => $schedule->id, 'item_code' => $code, 'period_start' => $bucket->period_start->toDateString(), 'pab' => $pab];
                } elseif ($pab < (float) $schedule->safety_stock_qty) {
                    $belowSafety[] = ['schedule_id' => $schedule->id, 'item_code' => $code, 'period_start' => $bucket->period_start->toDateString(), 'pab' => $pab, 'safety_stock' => (float) $schedule->safety_stock_qty];
                }
                if ((float) $bucket->confirmed_mps_receipt_qty > 0.0) {
                    $releaseBuckets[] = $bucket->id;
                    $quantity += (float) $bucket->confirmed_mps_receipt_qty;
                    $receiptDates[$bucket->period_start->toDateString()] = true;
                }
            }
        }
        if ($releaseBuckets === []) {
            $blocking[] = 'nothing_to_release';
        }

        $overloads = MpsRccpLoad::query()->where('mps_planning_horizon_id', $horizon->id)->where('is_overloaded', true)
            ->orderBy('period_start')->get()
            ->filter(static fn (MpsRccpLoad $load): bool => isset($receiptDates[$load->period_start->toDateString()]))
            ->map(static fn (MpsRccpLoad $load): array => [
                'work_center_id' => $load->work_center_id,
                'work_center_name' => $load->work_center_name,
                'period_start' => $load->period_start->toDateString(),
                'load_pct' => (float) $load->load_pct,
            ])->values()->all();

        $acknowledge = $negative !== [] || $overloads !== [];

        return [
            'can_release' => $blocking === [],
            'requires_acknowledgement' => $acknowledge,
            'blocking' => $blocking,
            'receipts' => ['buckets' => count($releaseBuckets), 'quantity' => round($quantity, 4), 'items' => $schedules->count()],
            'negative_pab' => $negative,
            'below_safety_stock' => $belowSafety,
            'rccp_overloads' => $overloads,
        ];
    }
}
