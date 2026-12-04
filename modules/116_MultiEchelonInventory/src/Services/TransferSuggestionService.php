<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Enums\TransferStatus;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\TransferOrder;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Services\TransferOrderService;
use Modules\MultiEchelonInventory\Domain\Enums\SuggestedAction;
use Modules\MultiEchelonInventory\Domain\Enums\TransferSuggestionStatus;
use Modules\MultiEchelonInventory\Exceptions\OptimizationException;
use Modules\MultiEchelonInventory\Models\InterBranchTransferSuggestion;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

/**
 * Decisions on the inter-branch transfer suggestions. Approving creates (and approves) a real transfer order of the inventory module, one per pair
 * of source and destination warehouse, which the warehouses then ship and receive with the usual transfer flow; the suggestion is executed when that
 * order is received. Rejecting hands the quantity back to the purchase order suggestion of the destination.
 */
final readonly class TransferSuggestionService
{
    public function __construct(
        private TransferOrderService $transfers,
        private InventoryDataGateway $data,
    ) {}

    /**
     * Approves one pending suggestion: its transfer order is created and approved.
     */
    public function approve(InterBranchTransferSuggestion $suggestion, ?string $userId): InterBranchTransferSuggestion
    {
        $this->approveGroup([$suggestion], $userId);

        return $suggestion->refresh();
    }

    /**
     * Approves several pending suggestions; the ones of the same source and destination share one transfer order. A group that cannot be approved is
     * retried suggestion by suggestion, so one impossible transfer does not hold back the others.
     *
     * @param  list<string>  $ids
     * @return array{approved: int, failed: list<array{id: string, reason: string}>}
     */
    public function approveMany(array $ids, ?string $userId): array
    {
        $suggestions = InterBranchTransferSuggestion::query()->whereIn('id', $ids)->get();
        $approved = 0;
        $failed = [];

        $known = $suggestions->pluck('id')->map(static fn ($id): string => (string) $id)->all();
        foreach (array_diff($ids, $known) as $missing) {
            $failed[] = ['id' => (string) $missing, 'reason' => 'transfer_suggestion_unknown'];
        }

        foreach ($suggestions->groupBy(static fn (InterBranchTransferSuggestion $suggestion): string => $suggestion->source_warehouse_id.'|'.$suggestion->destination_warehouse_id) as $group) {
            try {
                $this->approveGroup($group->all(), $userId);
                $approved += $group->count();
            } catch (OptimizationException|StockRuleViolation) {
                foreach ($group as $suggestion) {
                    try {
                        $this->approveGroup([$suggestion], $userId);
                        $approved++;
                    } catch (OptimizationException $exception) {
                        $failed[] = ['id' => (string) $suggestion->id, 'reason' => $exception->errorCode()];
                    } catch (StockRuleViolation $exception) {
                        $failed[] = ['id' => (string) $suggestion->id, 'reason' => 'transfer_order_refused'];
                    }
                }
            }
        }

        return ['approved' => $approved, 'failed' => $failed];
    }

    /**
     * @param  list<InterBranchTransferSuggestion>  $group  suggestions of one source and destination warehouse
     */
    private function approveGroup(array $group, ?string $userId): void
    {
        DB::transaction(function () use ($group, $userId): void {
            $locked = [];
            foreach ($group as $suggestion) {
                $fresh = InterBranchTransferSuggestion::query()->whereKey($suggestion->id)->lockForUpdate()->firstOrFail();
                if ($fresh->status !== TransferSuggestionStatus::Pending->value) {
                    throw OptimizationException::refuse('transfer_not_pending', ['status' => $fresh->status], 409);
                }
                $locked[] = $fresh;
            }

            $first = $locked[0];
            $source = Warehouse::query()->find($first->source_warehouse_id);
            $destination = Warehouse::query()->find($first->destination_warehouse_id);
            if ($source === null || $destination === null) {
                throw OptimizationException::refuse('warehouse_unknown');
            }

            // The excess was measured at the last recalculation: the stock may have moved since.
            $perItem = [];
            foreach ($locked as $suggestion) {
                $perItem[(string) $suggestion->stock_item_id] = ($perItem[(string) $suggestion->stock_item_id] ?? 0.0) + $suggestion->suggested_qty;
            }
            foreach ($perItem as $itemId => $quantity) {
                $available = $this->data->availableInWarehouse($itemId, (string) $source->id);
                if ($available + 1e-9 < $quantity) {
                    throw OptimizationException::refuse('source_stock_insufficient', ['available' => $this->format($available), 'requested' => $this->format($quantity)], 409);
                }
            }

            $lines = [];
            foreach ($perItem as $itemId => $quantity) {
                $lines[] = ['stock_item_id' => $itemId, 'quantity' => $this->format($quantity)];
            }

            $order = $this->transfers->create($source, $destination, $lines, $userId, null, 'Mod 235 inventory optimization', 'inter_warehouse');
            $order = $this->transfers->approve($order, $userId);

            foreach ($locked as $suggestion) {
                $suggestion->forceFill([
                    'status' => TransferSuggestionStatus::Approved->value,
                    'generated_transfer_order_id' => $order->id,
                    'approved_by' => $userId,
                    'approved_at' => Carbon::now(),
                ])->save();
            }
        });
    }

    /**
     * Rejects a pending suggestion: the quantity goes back to the purchase order suggestion of the destination.
     */
    public function reject(InterBranchTransferSuggestion $suggestion, ?string $reason, ?string $userId): InterBranchTransferSuggestion
    {
        return DB::transaction(function () use ($suggestion, $reason, $userId): InterBranchTransferSuggestion {
            $fresh = InterBranchTransferSuggestion::query()->whereKey($suggestion->id)->lockForUpdate()->firstOrFail();
            if ($fresh->status !== TransferSuggestionStatus::Pending->value) {
                throw OptimizationException::refuse('transfer_not_pending', ['status' => $fresh->status], 409);
            }

            $fresh->forceFill([
                'status' => TransferSuggestionStatus::Rejected->value,
                'rejected_by' => $userId,
                'rejected_at' => Carbon::now(),
                'rejection_reason' => $reason,
            ])->save();

            $calculation = SafetyStockCalculation::query()
                ->where('stock_item_id', $fresh->stock_item_id)
                ->where('warehouse_id', $fresh->destination_warehouse_id)
                ->orderByDesc('calculation_date')
                ->first();

            if ($calculation !== null) {
                $stillOpen = InterBranchTransferSuggestion::query()
                    ->where('stock_item_id', $fresh->stock_item_id)
                    ->where('destination_warehouse_id', $fresh->destination_warehouse_id)
                    ->whereIn('status', [TransferSuggestionStatus::Pending->value, TransferSuggestionStatus::Approved->value])
                    ->exists();

                $calculation->forceFill([
                    'suggested_po_qty' => round($calculation->suggested_po_qty + $fresh->suggested_qty, 4),
                    'suggested_action' => $stillOpen ? SuggestedAction::InternalTransfer->value : SuggestedAction::ExternalPo->value,
                ])->save();
            }

            return $fresh->refresh();
        });
    }

    /**
     * Marks the approved suggestions whose transfer order was received as executed.
     */
    public function syncExecuted(): int
    {
        $approved = InterBranchTransferSuggestion::query()->where('status', TransferSuggestionStatus::Approved->value)->whereNotNull('generated_transfer_order_id')->get();
        if ($approved->isEmpty()) {
            return 0;
        }

        $done = TransferOrder::query()
            ->whereIn('id', $approved->pluck('generated_transfer_order_id')->unique()->all())
            ->whereIn('status', [TransferStatus::Received->value, TransferStatus::Closed->value])
            ->pluck('id')
            ->map(static fn ($id): string => (string) $id)
            ->all();

        $count = 0;
        foreach ($approved as $suggestion) {
            if (in_array((string) $suggestion->generated_transfer_order_id, $done, true)) {
                $suggestion->forceFill(['status' => TransferSuggestionStatus::Executed->value])->save();
                $count++;
            }
        }

        return $count;
    }

    private function format(float $quantity): string
    {
        return rtrim(rtrim(number_format($quantity, 4, '.', ''), '0'), '.') ?: '0';
    }
}
