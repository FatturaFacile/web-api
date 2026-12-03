<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Handlers;

use Enterprise\EventBus\Services\EventDispatcher;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Manufacturing\Contracts\ProductionExecutionServiceInterface;
use Modules\Manufacturing\Events\ProductionOrderClosedEvent;
use Modules\Manufacturing\Events\ProductionVarianceReadyEvent;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgProductionCost;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Services\ManufacturingAccountingService;
use Modules\Manufacturing\Services\ManufacturingStockService;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Application\Commands\SettleAndCloseProductionOrderCostingCommand;
use Modules\ManufacturingCosting\Application\Services\FinishedGoodsActualCostRevaluator;
use Modules\ManufacturingCosting\Application\Services\ProductionOrderCostLedgerService;
use Modules\ManufacturingCosting\Application\Services\ProductionOrderSettlementPlanner;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;
use Modules\ManufacturingCosting\Domain\Enums\LedgerStatus;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Models\ProductionCostLedgerEntry;
use Modules\ManufacturingCosting\Models\ProductionCostVarianceBreakdown;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;

/**
 * Settles the cost of a completed production order and closes it.
 *
 * 1. The WIP is allocated: by-products already left it at their net realizable value, the co-products receive their share of the actual joint cost into
 *    stock, the main product keeps the rest. 2. Under standard cost valuation the finished goods stay at the standard unit cost and the Mod 064 close
 *    posts the decomposed variance to the production variance accounts; under actual cost valuation the WIP left is capitalised into the finished goods
 *    (FIFO layers and weighted average cost are uplifted, the share of the units already issued goes to the variance accounts). 3. The ledger goes to
 *    settled_closed with a zero WIP balance, the actual unit cost, the finished goods value and the variance decomposition.
 */
final readonly class SettleAndCloseProductionOrderCostingHandler
{
    public function __construct(
        private ProductionOrderSettlementPlanner $planner,
        private ProductionOrderCostLedgerService $ledgers,
        private ProductionExecutionServiceInterface $execution,
        private ManufacturingAccountingService $accounting,
        private ManufacturingStockService $stock,
        private FinishedGoodsActualCostRevaluator $revaluator,
        private EventDispatcher $dispatcher,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(SettleAndCloseProductionOrderCostingCommand $command): array
    {
        if ($command->preview) {
            return $this->preview($command);
        }

        return DB::transaction(function () use ($command): array {
            /** @var MfgProductionOrder $order */
            $order = MfgProductionOrder::query()->whereKey($command->productionOrderId)->lockForUpdate()->first()
                ?? throw ManufacturingCostingException::notFound('order_not_found');
            if ($order->status === 'closed') {
                throw ManufacturingCostingException::conflict('order_already_settled', ['order' => $order->order_number]);
            }
            if ($order->status !== 'completed') {
                throw ManufacturingCostingException::unprocessable('order_not_completed', ['order' => $order->order_number, 'status' => $order->status]);
            }

            $ledger = $this->ledgers->ensure($order);
            if ($ledger->isSettled()) {
                throw ManufacturingCostingException::conflict('order_already_settled', ['order' => $order->order_number]);
            }
            $ledger = $this->ledgers->reconcile($ledger, $order);
            $method = $command->valuationMethod ?? $ledger->valuation_method;
            $plan = $this->planner->plan($order, $ledger, $method);
            $date = Carbon::parse($command->postingDate ?? now())->toDateString();
            $actor = $command->actorUserId;

            $this->receiveCoProducts($ledger, $order, $plan, $date, $actor);
            $order->refresh();

            $residual = Money::round($order->wipBalance(), 4);
            $journalEntryId = $plan['valuation_method'] === CostValuationMethod::ActualCost->value
                ? $this->settleAtActualCost($ledger, $order, $plan, $residual, $date, $actor)
                : $this->settleAtStandardCost($ledger, $order, $residual, $date, $actor);

            $this->finalize($ledger, $order, $plan, $journalEntryId, $actor);

            return $plan + ['ledger_id' => (string) $ledger->id, 'journal_entry_id' => $journalEntryId, 'preview' => false];
        });
    }

    /**
     * @return array<string, mixed>
     */
    private function preview(SettleAndCloseProductionOrderCostingCommand $command): array
    {
        /** @var MfgProductionOrder $order */
        $order = MfgProductionOrder::query()->whereKey($command->productionOrderId)->first()
            ?? throw ManufacturingCostingException::notFound('order_not_found');
        if (in_array($order->status, ['planned', 'cancelled'], true)) {
            throw ManufacturingCostingException::unprocessable('order_not_completed', ['order' => $order->order_number, 'status' => $order->status]);
        }

        $ledger = ProductionOrderCostLedger::query()->where('production_order_id', $order->id)->first();
        $method = $command->valuationMethod ?? $ledger?->valuation_method ?? (CostValuationMethod::tryFrom((string) config('manufacturing_costing.default_valuation_method')) ?? CostValuationMethod::StandardCost);

        return $this->planner->plan($order, $ledger, $method) + ['ledger_id' => $ledger?->id, 'journal_entry_id' => null, 'preview' => true];
    }

    /**
     * Receives each co-product into stock at its allocated actual cost and takes that cost out of the WIP of the order.
     *
     * @param  array<string, mixed>  $plan
     */
    private function receiveCoProducts(ProductionOrderCostLedger $ledger, MfgProductionOrder $order, array $plan, string $date, ?string $actor): void
    {
        foreach ($plan['co_products'] as $row) {
            if (! Money::isPositive($row['allocated_cost']) || ! Money::isPositive($row['quantity'])) {
                continue;
            }

            $item = MfgItem::query()->findOrFail($row['item_id']);
            $warehouse = $this->stock->warehouseFor((string) $order->tenant_id, $order->receipt_warehouse_id, $item);
            $this->stock->receive($item, $warehouse, $row['quantity'], $row['unit_cost'], null, [], [
                'reference_id' => (string) $order->id,
                'movement_type' => 'production_receipt',
                'notes' => "Co-product of production order {$order->order_number}",
                'executed_at' => $date,
                'user_id' => $actor,
            ]);
            $entry = $this->accounting->postByProductRecovery($order, $row['allocated_cost'], $date, (string) $order->id, "Co-product {$item->item_code} of {$order->order_number}", $actor);
            $order->received_value = Money::round(Money::add($order->received_value, $row['allocated_cost']), 4);
            $order->save();

            $this->entry($ledger, LedgerEntryType::WipSettlement, "co-product:{$item->id}", $date, $row['allocated_cost'], Money::sub('0', $row['allocated_cost']), $entry?->id, "Co-product {$item->item_code} received at allocated cost", $actor, (string) $item->id, $row['quantity']);
        }
    }

    /**
     * The finished goods stay at standard cost; the close of Mod 064 posts the decomposed variance. Returns the variance journal entry id.
     */
    private function settleAtStandardCost(ProductionOrderCostLedger $ledger, MfgProductionOrder $order, string $residual, string $date, ?string $actor): ?string
    {
        $closed = $this->execution->closeOrder($order, $date, $actor);
        $entryId = $closed->variance_journal_entry_id !== null ? (string) $closed->variance_journal_entry_id : null;

        $this->entry($ledger, LedgerEntryType::VariancePosting, 'main:variance', $date, Money::abs($residual), Money::sub('0', $residual), $entryId, 'Production variances posted to the variance accounts', $actor);

        return $entryId;
    }

    /**
     * The WIP left is capitalised into the finished goods at actual cost (inventory layers and WAC uplifted), the share of the units already issued from
     * stock goes to the variance accounts, and the order is closed.
     *
     * @param  array<string, mixed>  $plan
     */
    private function settleAtActualCost(ProductionOrderCostLedger $ledger, MfgProductionOrder $order, array $plan, string $residual, string $date, ?string $actor): ?string
    {
        $revaluation = $this->revaluator->revalue($order, $residual);
        $capitalized = $revaluation['capitalized'];
        $remainder = $revaluation['remainder'];

        $capitalizedEntry = Money::isZero($capitalized) ? null : $this->accounting->postActualCostCapitalization($order, $capitalized, $date, (string) $order->id, "Finished goods at actual cost: {$order->order_number}", $actor);
        $this->entry($ledger, LedgerEntryType::WipSettlement, 'main:capitalized', $date, Money::abs($capitalized), Money::sub('0', $capitalized), $capitalizedEntry?->id, 'Finished goods capitalised at actual cost', $actor);

        $varianceEntry = null;
        if (! Money::isZero($remainder)) {
            $varianceEntry = $this->accounting->postVariances($order, ['material' => $remainder], $date, $actor);
            $this->entry($ledger, LedgerEntryType::VariancePosting, 'main:remainder', $date, Money::abs($remainder), Money::sub('0', $remainder), $varianceEntry?->id, 'Cost of the units already issued posted to the variance accounts', $actor);
        }

        $order->received_value = Money::round(Money::add($order->received_value, $residual), 4);
        $this->closeAtActualCost($order, $plan, $varianceEntry?->id ?? $capitalizedEntry?->id, $actor);

        return ($varianceEntry?->id ?? $capitalizedEntry?->id) !== null ? (string) ($varianceEntry?->id ?? $capitalizedEntry?->id) : null;
    }

    /**
     * Closes the order the way the Mod 064 close does, without posting variances: the element variances are kept for the reports only.
     *
     * @param  array<string, mixed>  $plan
     */
    private function closeAtActualCost(MfgProductionOrder $order, array $plan, mixed $journalEntryId, ?string $actor): void
    {
        $output = Money::of($order->completed_quantity);
        $elements = [
            'material' => [$order->std_unit_material_cost, $order->actual_material_cost],
            'labor' => [$order->std_unit_labor_cost, $order->actual_labor_cost],
            'overhead' => [$order->std_unit_overhead_cost, $order->actual_overhead_cost],
            'subcontract' => [$order->std_unit_subcontract_cost, $order->actual_subcontract_cost],
        ];

        $standards = [];
        $variances = [];
        foreach ($elements as $element => [$unit, $actual]) {
            $standards[$element] = Money::round(Money::mul($unit, $output));
            $variances[$element] = Money::round(Money::sub($actual, $standards[$element]));
        }

        foreach ($elements as $element => [, $actual]) {
            MfgProductionCost::updateOrCreate(
                ['tenant_id' => $order->tenant_id, 'production_order_id' => $order->id, 'cost_type' => $element],
                ['standard_cost' => $standards[$element], 'actual_cost' => Money::round($actual), 'variance' => $variances[$element], 'is_posted_to_gl' => false, 'gl_journal_id' => $journalEntryId],
            );
        }

        $standardOfOutput = array_reduce($standards, static fn (string $sum, string $value): string => Money::add($sum, $value), '0');
        $actualTotal = Money::round($order->actualCost());
        $order->transitionTo('closed');
        $order->fill([
            'material_variance' => $variances['material'], 'labor_variance' => $variances['labor'], 'overhead_variance' => $variances['overhead'], 'subcontract_variance' => $variances['subcontract'],
            'standard_cost_total' => Money::round($standardOfOutput, 4), 'actual_cost_total' => $actualTotal, 'variance_total' => $plan['total_variance'],
            'variance_journal_entry_id' => $journalEntryId, 'closed_at' => now(), 'closed_by' => $this->uuidOrNull($actor),
        ])->save();

        $this->dispatcher->publishAndDispatch(new ProductionVarianceReadyEvent(
            productionOrderId: (string) $order->id,
            standardCost: Money::toFloat($standardOfOutput),
            actualCost: Money::toFloat($actualTotal),
            variance: Money::toFloat($plan['total_variance']),
            varianceType: Money::isPositive($plan['total_variance']) ? 'unfavorable' : 'favorable',
            tenantId: (string) $order->tenant_id,
        ));
        $this->dispatcher->publishAndDispatch(new ProductionOrderClosedEvent(
            productionOrderId: (string) $order->id,
            orderNumber: $order->order_number,
            receivedQuantity: Money::qty($output),
            standardCostOfOutput: Money::round($standardOfOutput),
            actualCost: $actualTotal,
            variances: $variances,
            journalEntryId: $journalEntryId !== null ? (string) $journalEntryId : null,
            tenantId: (string) $order->tenant_id,
        ));
    }

    /**
     * Writes the settled figures into the ledger and the variance decomposition of the order and of its lines.
     *
     * @param  array<string, mixed>  $plan
     */
    private function finalize(ProductionOrderCostLedger $ledger, MfgProductionOrder $order, array $plan, ?string $journalEntryId, ?string $actor): void
    {
        $ledger->fill([
            'valuation_method' => CostValuationMethod::from($plan['valuation_method']),
            'status' => LedgerStatus::SettledClosed,
            'current_wip_balance' => '0.0000',
            'settled_finished_goods_value' => $plan['finished_goods_value'],
            'total_variance_amount' => $plan['total_variance'],
            'actual_unit_cost' => $plan['actual_unit_cost'],
            'standard_unit_cost' => $plan['standard_unit_cost'],
            'co_product_allocated_cost' => $plan['actual']['co_product_allocated'],
            'completed_quantity' => Money::qty($order->completed_quantity),
            'scrapped_quantity' => Money::qty($order->scrapped_quantity),
            'settled_at' => now(),
            'settled_by' => $this->uuidOrNull($actor),
            'settlement_journal_entry_id' => $journalEntryId,
        ])->save();

        $now = now();
        $settledOn = $now->toDateString();
        $department = $this->departmentOf($plan);
        $rows = [$this->varianceRow($ledger, $order, 'order', null, $order->order_number, $plan['variance_totals'], $plan['standard_for_output'], $plan['actual']['main_product'], null, null, $department, $settledOn)];

        foreach ($plan['variance_lines'] as $line) {
            $rows[] = $this->varianceRow($ledger, $order, 'line', (string) $line['key'], $line['label'], $line, $line['standard_cost'], $line['actual_cost'], $line['item_id'], $line['work_center_id'], $line['department_code'], $settledOn);
        }

        foreach ($rows as $row) {
            $row['id'] = (string) Str::uuid7();
            $row['created_at'] = $now;
            $row['updated_at'] = $now;
            ProductionCostVarianceBreakdown::query()->insert($row);
        }
    }

    /**
     * @param  array<string, mixed>  $source
     * @return array<string, mixed>
     */
    private function varianceRow(ProductionOrderCostLedger $ledger, MfgProductionOrder $order, string $scope, ?string $reference, ?string $label, array $source, string $standard, string $actual, ?string $itemId, ?string $workCenterId, ?string $department, string $settledOn): array
    {
        $row = [
            'tenant_id' => (string) $order->tenant_id, 'cost_ledger_id' => (string) $ledger->id, 'production_order_id' => (string) $order->id,
            'mfg_item_id' => $itemId ?? ($scope === 'order' ? (string) $order->mfg_item_id : null), 'work_center_id' => $workCenterId, 'scope' => $scope,
            'line_reference' => $reference !== null ? Str::limit($reference, 60, '') : null, 'label' => $label !== null ? Str::limit($label, 190, '') : null,
            'department_code' => $department, 'settled_on' => $settledOn, 'standard_cost_for_output' => Money::round($standard, 4), 'actual_cost' => Money::round($actual, 4),
        ];
        foreach (['material_usage_variance', 'material_price_variance', 'scrap_yield_variance', 'labor_efficiency_variance', 'labor_rate_variance', 'machine_efficiency_variance', 'machine_rate_variance', 'subcontracting_variance', 'overhead_absorption_variance', 'total_variance'] as $column) {
            $row[$column] = Money::round((string) ($source[$column] ?? '0'), 4);
        }

        return $row;
    }

    /**
     * The department of the first work center of the order, for the order level row.
     *
     * @param  array<string, mixed>  $plan
     */
    private function departmentOf(array $plan): ?string
    {
        foreach ($plan['variance_lines'] as $line) {
            if (($line['department_code'] ?? null) !== null) {
                return (string) $line['department_code'];
            }
        }

        return null;
    }

    private function entry(ProductionOrderCostLedger $ledger, LedgerEntryType $type, string $sourceId, string $date, string $amount, string $wipDelta, mixed $journalEntryId, string $description, ?string $actor, ?string $itemId = null, string $quantity = '0'): void
    {
        $balance = Money::round(Money::add($ledger->current_wip_balance, $wipDelta), 4);
        ProductionCostLedgerEntry::create([
            'cost_ledger_id' => $ledger->id, 'production_order_id' => $ledger->production_order_id, 'entry_type' => $type, 'posting_date' => $date,
            'source_type' => 'mfg_production_order_settlement', 'source_id' => $sourceId, 'mfg_item_id' => $itemId, 'quantity' => Money::qty($quantity),
            'actual_amount' => Money::round($amount, 4), 'wip_delta' => Money::round($wipDelta, 4), 'wip_balance_after' => $balance,
            'journal_entry_id' => $journalEntryId !== null ? (string) $journalEntryId : null, 'description' => $description, 'created_by' => $this->uuidOrNull($actor),
        ]);

        $ledger->current_wip_balance = $balance;
        $ledger->save();
    }

    private function uuidOrNull(?string $id): ?string
    {
        return $id !== null && Str::isUuid($id) ? $id : null;
    }
}
