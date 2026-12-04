<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\Manufacturing\Models\MfgItem;
use Modules\MasterProductionSchedule\Application\Commands\SaveMpsItemScheduleCommand;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsRecalculator;
use Modules\MasterProductionSchedule\Domain\Contracts\StockPositionPort;
use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\Enums\MpsScheduleStatus;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsNotFoundException;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;

/**
 * Adds a finished or critical semi-finished item to a horizon or changes its lot sizing and stock parameters, then recalculates
 * the plan so the matrix shows the new rows at once.
 */
final class SaveMpsItemScheduleHandler
{
    public function __construct(
        private readonly MpsLookup $lookup,
        private readonly StockPositionPort $stock,
        private readonly MpsRecalculator $recalculator,
    ) {}

    public function handle(SaveMpsItemScheduleCommand $command): MpsItemSchedule
    {
        $existing = $command->id === null ? null : $this->lookup->schedule($command->tenantId, $command->id);
        $horizon = $this->lookup->horizon($command->tenantId, $existing instanceof MpsItemSchedule ? $existing->mps_planning_horizon_id : (string) $command->horizonId);
        $item = MfgItem::query()->where('tenant_id', $command->tenantId)->find($command->mfgItemId)
            ?? throw new MpsNotFoundException('The manufacturing item was not found.');

        if (($command->policy === LotSizingPolicy::FixedOrderQty && $command->fixedOrderQty <= 0.0) || ($command->policy === LotSizingPolicy::EconomicOrderQty && $command->eoqQty <= 0.0)) {
            throw new MpsException('The chosen lot sizing policy needs a quantity greater than zero.');
        }

        $duplicate = MpsItemSchedule::query()->where('mps_planning_horizon_id', $horizon->id)->where('mfg_item_id', $item->id)
            ->when($command->warehouseId === null, static fn ($query) => $query->whereNull('warehouse_id'), static fn ($query) => $query->where('warehouse_id', $command->warehouseId))
            ->when($command->id !== null, static fn ($query) => $query->where('id', '!=', $command->id))->exists();
        if ($duplicate) {
            throw new MpsException('The item is already planned in this horizon and warehouse.');
        }

        return DB::transaction(function () use ($command, $horizon, $item, $existing): MpsItemSchedule {
            $schedule = $existing ?? new MpsItemSchedule(['tenant_id' => $command->tenantId, 'mps_planning_horizon_id' => $horizon->id]);

            $schedule->fill([
                'mfg_item_id' => $item->id,
                'product_id' => $item->product_id,
                'warehouse_id' => $command->warehouseId,
                'lot_sizing_policy' => $command->policy,
                'fixed_order_qty' => $command->fixedOrderQty,
                'eoq_qty' => $command->eoqQty,
                'period_order_buckets' => max(1, $command->periodOrderBuckets),
                'minimum_order_qty' => $command->minimumOrderQty,
                'order_multiple_qty' => $command->orderMultipleQty,
                'lead_time_days' => $command->leadTimeDays,
                'safety_stock_qty' => $command->safetyStockQty,
                'initial_on_hand_qty' => $command->initialOnHandQty ?? $this->stock->onHand($command->tenantId, (string) $item->id, $command->warehouseId),
                'net_demand_consumption_rule' => $command->rule,
                'sales_quota_share_pct' => $command->salesQuotaSharePct,
            ]);
            if (! $schedule->exists) {
                $schedule->status = MpsScheduleStatus::Draft;
            } elseif ($schedule->status === MpsScheduleStatus::Validated) {
                $schedule->status = MpsScheduleStatus::Draft;
            }
            $schedule->save();

            $this->recalculator->recalculate($horizon);

            return $schedule->refresh();
        });
    }
}
