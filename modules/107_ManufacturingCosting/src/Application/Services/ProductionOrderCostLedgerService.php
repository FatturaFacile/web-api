<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Services;

use Illuminate\Database\QueryException;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;
use Modules\ManufacturingCosting\Domain\Enums\LedgerStatus;
use Modules\ManufacturingCosting\Domain\Enums\RollupStatus;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Models\ProductionCostLedgerEntry;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;
use Modules\ManufacturingCosting\Models\StandardCostItemBreakdown;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;

/**
 * Keeps the cost ledger of a production order (1:1): opens it with the planned cost of the order (from the frozen standard cost version in force, else
 * from the standard unit costs frozen on the order), appends the immutable WIP entries and reconciles the actual figures with the order.
 */
final class ProductionOrderCostLedgerService
{
    /** Entry type => [ledger column that grows by the amount, sign of the WIP change]. */
    private const array Buckets = [
        'material_issue' => ['actual_material_cost', 1],
        'material_return' => ['actual_material_cost', -1],
        'labor_time' => ['actual_labor_cost', 1],
        'machine_time' => ['actual_machine_cost', 1],
        'subcontracting_receipt' => ['actual_subcontracting_cost', 1],
        'overhead_absorption' => ['applied_overhead_cost', 1],
        'by_product_recovery' => ['by_product_scrap_credit', -1],
    ];

    /**
     * The ledger of the order, opened on first use. Call inside a transaction: the row is locked.
     */
    public function ensure(MfgProductionOrder $order): ProductionOrderCostLedger
    {
        $existing = ProductionOrderCostLedger::query()->where('production_order_id', $order->id)->lockForUpdate()->first();
        if ($existing !== null) {
            return $existing;
        }

        try {
            return $this->open($order)->refresh();
        } catch (QueryException) {
            // Another request opened it between the read and the insert.
            return ProductionOrderCostLedger::query()->where('production_order_id', $order->id)->lockForUpdate()->firstOrFail();
        }
    }

    /**
     * Sets the valuation method (and, when given, the General Ledger posting flag) of the ledger of an order that is not settled yet.
     */
    public function updateSettings(string $orderId, CostValuationMethod $method, ?bool $postToGl): ProductionOrderCostLedger
    {
        return DB::transaction(function () use ($orderId, $method, $postToGl): ProductionOrderCostLedger {
            $order = MfgProductionOrder::query()->whereKey($orderId)->lockForUpdate()->first() ?? throw ManufacturingCostingException::notFound('order_not_found');
            $ledger = $this->ensure($order);
            if ($ledger->isSettled()) {
                throw ManufacturingCostingException::conflict('ledger_settled');
            }
            $ledger->fill(['valuation_method' => $method, 'post_to_gl' => $postToGl ?? $ledger->post_to_gl])->save();

            return $ledger->load('productionOrder.mfgItem');
        });
    }

    /**
     * The frozen standard cost version in force at the planned start of the order for its item, with the item breakdown.
     *
     * @return array{0: StandardCostRollupVersion, 1: StandardCostItemBreakdown}|null
     */
    public function activeStandard(MfgProductionOrder $order): ?array
    {
        $date = $order->planned_start_date->toDateString();
        $versions = StandardCostRollupVersion::query()
            ->where('status', RollupStatus::FrozenActive->value)
            ->where('effective_from', '<=', $date)
            ->where(static fn ($query) => $query->whereNull('effective_to')->orWhere('effective_to', '>=', $date))
            ->orderByDesc('effective_from')
            ->get();

        foreach ($versions as $version) {
            $breakdown = StandardCostItemBreakdown::query()->where('rollup_version_id', $version->id)->where('mfg_item_id', $order->mfg_item_id)->first();
            if ($breakdown !== null) {
                return [$version, $breakdown];
            }
        }

        return null;
    }

    /**
     * Appends an immutable entry and moves the buckets and the WIP balance of the ledger. An entry of the same source posted twice is ignored. With
     * `$mirrorOf` the posting was already applied to that order (Mod 064 posted it): the entry only records it and the figures are taken from the order.
     *
     * @param  array{type: LedgerEntryType, amount: string, quantity: string, minutes: string|null, posting_date: string, source_type: string|null, source_id: string|null, mfg_item_id: string|null, work_center_id: string|null, standard_rate: string|null, description: string|null, journal_entry_id: string|null, actor: string|null}  $data
     */
    public function post(ProductionOrderCostLedger $ledger, array $data, ?MfgProductionOrder $mirrorOf = null): ?ProductionCostLedgerEntry
    {
        if ($ledger->isSettled()) {
            throw ManufacturingCostingException::conflict('ledger_settled');
        }
        $amount = Money::round(Money::abs($data['amount']), 4);
        $type = $data['type'];

        if ($data['source_id'] !== null && ProductionCostLedgerEntry::query()
            ->where('cost_ledger_id', $ledger->id)->where('entry_type', $type->value)->where('source_type', $data['source_type'])->where('source_id', $data['source_id'])->exists()) {
            return null;
        }

        [$column, $sign] = self::Buckets[$type->value] ?? [null, 1];
        $delta = $column !== null ? Money::mul($amount, (string) $sign) : '0';

        if ($mirrorOf !== null) {
            $this->reconcile($ledger, $mirrorOf);
        } else {
            if ($column !== null) {
                $ledger->setAttribute($column, Money::round(Money::add($ledger->getAttribute($column), Money::mul($amount, (string) $sign)), 4));
            }
            if ($type === LedgerEntryType::LaborTime && $data['minutes'] !== null) {
                $ledger->actual_labor_minutes = Money::round(Money::add($ledger->actual_labor_minutes, $data['minutes']), 4);
            }
            if ($type === LedgerEntryType::MachineTime && $data['minutes'] !== null) {
                $ledger->actual_machine_minutes = Money::round(Money::add($ledger->actual_machine_minutes, $data['minutes']), 4);
            }
            $ledger->current_wip_balance = Money::round(Money::add($ledger->current_wip_balance, $delta), 4);
            if ($ledger->status === LedgerStatus::Open) {
                $ledger->status = LedgerStatus::WipActive;
            }
            $ledger->save();
        }

        $quantity = Money::qty($data['quantity']);
        // Time entries carry minutes as quantity and are rated per hour.
        $units = in_array($type, [LedgerEntryType::LaborTime, LedgerEntryType::MachineTime], true) ? Money::div($quantity, '60') : $quantity;

        return ProductionCostLedgerEntry::create([
            'cost_ledger_id' => $ledger->id,
            'production_order_id' => $ledger->production_order_id,
            'entry_type' => $type,
            'posting_date' => $data['posting_date'],
            'source_type' => $data['source_type'],
            'source_id' => $data['source_id'],
            'mfg_item_id' => $data['mfg_item_id'],
            'work_center_id' => $data['work_center_id'],
            'quantity' => $quantity,
            'standard_rate' => Money::round($data['standard_rate'] ?? '0', 6),
            'actual_rate' => Money::isPositive($units) ? Money::round(Money::div($amount, $units), 6) : '0.000000',
            'standard_amount' => Money::isPositive($units) && $data['standard_rate'] !== null ? Money::round(Money::mul($units, $data['standard_rate']), 4) : '0.0000',
            'actual_amount' => $amount,
            'wip_delta' => Money::round($delta, 4),
            'wip_balance_after' => $ledger->current_wip_balance,
            'journal_entry_id' => $data['journal_entry_id'],
            'description' => $data['description'] !== null ? mb_substr($data['description'], 0, 240) : null,
            'created_by' => $data['actor'],
        ]);
    }

    /**
     * Aligns the actual figures and the WIP balance of the ledger with the production order, the book of record of what Mod 064 posted to the General
     * Ledger (machine cost is part of the order overhead; by-product recoveries are part of the value received out of WIP).
     */
    public function reconcile(ProductionOrderCostLedger $ledger, MfgProductionOrder $order): ProductionOrderCostLedger
    {
        if ($ledger->isSettled()) {
            return $ledger;
        }

        $machine = Money::min($ledger->actual_machine_cost, $order->actual_overhead_cost);
        $ledger->fill([
            'actual_material_cost' => Money::round($order->actual_material_cost, 4),
            'actual_labor_cost' => Money::round($order->actual_labor_cost, 4),
            'actual_subcontracting_cost' => Money::round($order->actual_subcontract_cost, 4),
            'actual_machine_cost' => Money::round($machine, 4),
            'applied_overhead_cost' => Money::round(Money::sub($order->actual_overhead_cost, $machine), 4),
            'current_wip_balance' => Money::round($order->wipBalance(), 4),
            'completed_quantity' => Money::qty($order->completed_quantity),
            'scrapped_quantity' => Money::qty($order->scrapped_quantity),
            'target_quantity' => Money::qty($order->target_quantity),
            'standard_unit_cost' => Money::round($order->standardUnitCost(), 6),
        ]);
        if ($ledger->status === LedgerStatus::Open && Money::isPositive($order->actualCost())) {
            $ledger->status = LedgerStatus::WipActive;
        }
        $ledger->save();

        return $ledger;
    }

    private function open(MfgProductionOrder $order): ProductionOrderCostLedger
    {
        $target = Money::of($order->target_quantity);
        $standard = $this->activeStandard($order);
        $overheadTotal = Money::mul($order->std_unit_overhead_cost, $target);
        $machine = $standard !== null ? Money::min(Money::mul($standard[1]->machine_run_and_setup_cost, $target), $overheadTotal) : '0';

        $operations = MfgProductionOrderOperation::query()->where('production_order_id', $order->id)->get();
        $laborMinutes = '0';
        $machineMinutes = '0';
        foreach ($operations as $operation) {
            $laborMinutes = Money::add($laborMinutes, $operation->planned_labor_minutes);
            $machineMinutes = Money::add($machineMinutes, Money::add($operation->planned_setup_minutes, $operation->planned_run_minutes));
        }

        $method = CostValuationMethod::tryFrom((string) config('manufacturing_costing.default_valuation_method', 'standard_cost')) ?? CostValuationMethod::StandardCost;

        $ledger = ProductionOrderCostLedger::create([
            'production_order_id' => $order->id,
            'standard_cost_rollup_version_id' => $standard !== null ? $standard[0]->id : null,
            'valuation_method' => $method,
            'status' => LedgerStatus::Open,
            'currency_code' => TenantAccountingCurrency::of((string) $order->tenant_id),
            'planned_material_cost' => Money::round(Money::mul($order->std_unit_material_cost, $target), 4),
            'planned_labor_cost' => Money::round(Money::mul($order->std_unit_labor_cost, $target), 4),
            'planned_machine_cost' => Money::round($machine, 4),
            'planned_subcontracting_cost' => Money::round(Money::mul($order->std_unit_subcontract_cost, $target), 4),
            'planned_overhead_cost' => Money::round(Money::sub($overheadTotal, $machine), 4),
            'planned_labor_minutes' => Money::round($laborMinutes, 4),
            'planned_machine_minutes' => Money::round($machineMinutes, 4),
            'post_to_gl' => true,
        ]);

        return $this->reconcile($ledger, $order);
    }
}
