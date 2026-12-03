<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Services\ManufacturingAccountingService;
use Modules\Manufacturing\Services\ManufacturingStockService;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Application\Commands\PostWipMaterialAndTimeConsumptionCommand;
use Modules\ManufacturingCosting\Application\Services\ProductionOrderCostLedgerService;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Models\ProductionCostLedgerEntry;

/**
 * Posts a movement into the WIP of a production order in real time: appends the ledger entry, moves the cost buckets and the WIP balance, applies the
 * posting to the order (so that the Mod 064 close settles it) and, when the posting originates here, to the General Ledger. Movements that Mod 064
 * posts itself (material issues, labor and overhead of a confirmation, subcontracted phases) are mirrored with `postToGl` false.
 */
final readonly class PostWipMaterialAndTimeConsumptionHandler
{
    public function __construct(
        private ProductionOrderCostLedgerService $ledgers,
        private ManufacturingAccountingService $accounting,
        private ManufacturingStockService $stock,
    ) {}

    public function handle(PostWipMaterialAndTimeConsumptionCommand $command): ?ProductionCostLedgerEntry
    {
        return DB::transaction(function () use ($command): ?ProductionCostLedgerEntry {
            /** @var MfgProductionOrder $order */
            $order = MfgProductionOrder::query()->whereKey($command->productionOrderId)->lockForUpdate()->first()
                ?? throw ManufacturingCostingException::notFound('order_not_found');
            $amount = Money::round(Money::abs($command->amount), 4);

            if (Money::isNegative($command->amount)) {
                throw ManufacturingCostingException::unprocessable('amount_must_be_positive');
            }
            if (Money::isZero($amount)) {
                return null;
            }
            if ($command->postToGl && ! $order->isOpen()) {
                throw ManufacturingCostingException::unprocessable('order_not_open', ['status' => $order->status]);
            }

            $ledger = $this->ledgers->ensure($order);
            $date = Carbon::parse($command->postingDate ?? now())->toDateString();
            $journalEntryId = $command->journalEntryId;
            $description = $command->description ?? $command->entryType->value.": {$order->order_number}";
            $sourceId = $command->sourceId ?? (string) $order->id;

            if ($command->postToGl && $ledger->post_to_gl) {
                $journalEntryId = $this->postToGeneralLedger($command, $order, $amount, $date, $sourceId, $description);
                $this->applyToOrder($command->entryType, $order, $amount);
            }

            return $this->ledgers->post($ledger, [
                'type' => $command->entryType,
                'amount' => $amount,
                'quantity' => $command->quantity,
                'minutes' => $command->minutes,
                'posting_date' => $date,
                'source_type' => $command->sourceType,
                'source_id' => $command->sourceId,
                'mfg_item_id' => $command->mfgItemId,
                'work_center_id' => $command->workCenterId,
                'standard_rate' => $command->standardRate,
                'description' => $description,
                'journal_entry_id' => $journalEntryId,
                'actor' => $command->actorUserId,
            ], $command->postToGl ? null : $order);
        });
    }

    /**
     * Posts the movement to the General Ledger through the manufacturing accounting service and returns the journal entry id.
     */
    private function postToGeneralLedger(PostWipMaterialAndTimeConsumptionCommand $command, MfgProductionOrder $order, string $amount, string $date, string $sourceId, string $description): ?string
    {
        $actor = $command->actorUserId;
        $entry = match ($command->entryType) {
            LedgerEntryType::MaterialIssue => $this->accounting->postMaterialIssue($order, $amount, $date, $command->sourceType ?? 'mfg_production_order', $sourceId, $description, $actor),
            LedgerEntryType::MaterialReturn => $this->accounting->postByProductRecovery($order, $amount, $date, $sourceId, $description, $actor),
            LedgerEntryType::LaborTime => $this->accounting->postConversion($order, $amount, '0', $date, $sourceId, $description, $actor),
            LedgerEntryType::OverheadAbsorption => $this->accounting->postConversion($order, '0', $amount, $date, $sourceId, $description, $actor),
            LedgerEntryType::MachineTime => $this->accounting->postMachineTime($order, $amount, $date, $sourceId, $description, $actor),
            LedgerEntryType::SubcontractingReceipt => $this->accounting->postSubcontractService($order, $amount, $date, $sourceId, $description, $actor),
            LedgerEntryType::ByProductRecovery => $this->recoverByProduct($command, $order, $amount, $date, $sourceId, $description),
            default => throw ManufacturingCostingException::unprocessable('entry_type_not_postable', ['type' => $command->entryType->value]),
        };

        return $entry?->id !== null ? (string) $entry->id : null;
    }

    /**
     * Receives the by-product (or recoverable scrap) into stock at its net realizable value and takes it out of WIP.
     */
    private function recoverByProduct(PostWipMaterialAndTimeConsumptionCommand $command, MfgProductionOrder $order, string $amount, string $date, string $sourceId, string $description): mixed
    {
        if ($command->mfgItemId === null || ! Money::isPositive($command->quantity)) {
            throw ManufacturingCostingException::unprocessable('by_product_item_required');
        }

        $item = MfgItem::query()->findOrFail($command->mfgItemId);
        $warehouse = $this->stock->warehouseFor((string) $order->tenant_id, $order->receipt_warehouse_id, $item);
        $this->stock->receive($item, $warehouse, Money::qty($command->quantity), Money::round(Money::div($amount, $command->quantity), 6), null, [], [
            'reference_id' => (string) $order->id,
            'movement_type' => 'production_receipt',
            'notes' => "By-product of production order {$order->order_number}",
            'executed_at' => $date,
            'user_id' => $command->actorUserId,
        ]);

        return $this->accounting->postByProductRecovery($order, $amount, $date, $sourceId, $description, $command->actorUserId);
    }

    /**
     * Keeps the cost columns of the order (the base of the Mod 064 close) in line with a posting that originates in this module.
     */
    private function applyToOrder(LedgerEntryType $type, MfgProductionOrder $order, string $amount): void
    {
        match ($type) {
            LedgerEntryType::MaterialIssue => $order->actual_material_cost = Money::round(Money::add($order->actual_material_cost, $amount), 4),
            LedgerEntryType::MaterialReturn => $order->actual_material_cost = Money::round(Money::sub($order->actual_material_cost, $amount), 4),
            LedgerEntryType::LaborTime => $order->actual_labor_cost = Money::round(Money::add($order->actual_labor_cost, $amount), 4),
            LedgerEntryType::OverheadAbsorption, LedgerEntryType::MachineTime => $order->actual_overhead_cost = Money::round(Money::add($order->actual_overhead_cost, $amount), 4),
            LedgerEntryType::SubcontractingReceipt => $order->actual_subcontract_cost = Money::round(Money::add($order->actual_subcontract_cost, $amount), 4),
            LedgerEntryType::ByProductRecovery => $order->received_value = Money::round(Money::add($order->received_value, $amount), 4),
            default => null,
        };

        $order->save();
    }
}
