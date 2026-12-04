<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Models\PickingCartSlot;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingTaskLineAllocation;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Picking\Contracts\PickingStockGateway;
use Modules\Wms\Picking\Enums\ShortReason;
use Modules\Wms\Vlm\Services\VlmPickDispatcher;

/**
 * Pick execution on the floor: scan validation (bin, item or lot, cart compartment), confirmation of a stop, and the
 * short pick. A confirmation frees the hold and moves the goods to the staging bin. A short pick does the same for what
 * was found and, in the same transaction, corrects the book stock of the bin by what was not found (an inventory
 * adjustment, so the variance is audited and reaches the ledger), flags the order lines short and reports what other
 * bins could cover, without blocking the rest of the wave.
 */
final class PickExecutionService
{
    private const array PickableWaveStatuses = ['released', 'in_progress', 'partially_picked'];

    public function __construct(
        private readonly PickingStockGateway $stock,
        private readonly WaveProgressService $progress,
        private readonly VlmPickDispatcher $vlm,
    ) {}

    /**
     * Takes the task for the operator (or confirms it is theirs) and starts the wave on its first pick task.
     */
    public function start(PickingTask $task, string $userId): PickingTask
    {
        $started = $this->claimAndStart($task, $userId);

        // The stops in a vertical lift zone are sent to the lift once the transaction is closed (no HTTP call inside it).
        $this->vlm->dispatchTask($started, $userId);

        return $started;
    }

    private function claimAndStart(PickingTask $task, string $userId): PickingTask
    {
        return DB::transaction(function () use ($task, $userId): PickingTask {
            /** @var PickingTask $locked */
            $locked = PickingTask::query()->whereKey($task->id)->lockForUpdate()->firstOrFail();
            $this->assertWavePickable($locked);
            $this->claim($locked, $userId);

            if ($locked->status === PickingTask::Pending) {
                $locked->update(['status' => PickingTask::InProgress, 'started_at' => Carbon::now()]);
            }

            $this->progress->refresh((string) $locked->picking_wave_id);

            return $locked->refresh();
        });
    }

    /**
     * Checks one scan of the guided sequence against what the stop expects: the bin barcode, then the item (or lot)
     * barcode, then the cart compartment barcode. A wrong scan is an answer, not an error, so the screen can sound it.
     *
     * @return array{valid: bool, step: string, next_step: string|null, reason: string|null}
     */
    public function scan(PickingTaskLine $line, string $step, string $barcode): array
    {
        $code = mb_strtolower(trim($barcode));
        $needsSlot = $line->target_cart_slot_id !== null || $line->allocations()->whereNotNull('target_cart_slot_id')->exists();

        $matches = match ($step) {
            'location' => $this->locationCodes($line),
            'item' => $this->itemCodes($line),
            'slot' => $this->slotCodes($line),
            default => [],
        };
        $valid = $code !== '' && in_array($code, $matches, true);
        $next = match ($step) {
            'location' => 'item',
            'item' => $needsSlot ? 'slot' : null,
            default => null,
        };

        return [
            'valid' => $valid,
            'step' => $step,
            'next_step' => $valid ? $next : $step,
            'reason' => $valid ? null : match ($step) {
                'location' => 'wrong_location',
                'item' => 'wrong_item',
                'slot' => $needsSlot ? 'wrong_slot' : 'slot_not_required',
                default => 'unknown_step',
            },
        ];
    }

    /**
     * Confirms the whole requested quantity of a stop.
     */
    public function confirm(PickingTaskLine $line, string $userId, ?string $quantity = null): PickingTaskLine
    {
        return DB::transaction(function () use ($line, $userId, $quantity): PickingTaskLine {
            $locked = $this->lockOpenLine($line, $userId);
            $requested = Quantity::of((string) $locked->quantity_requested);
            $picked = $quantity !== null ? Quantity::of($quantity) : $requested;

            if (Quantity::compare($picked, $requested) > 0) {
                throw new BusinessRuleException(__('wms_picking.errors.over_picked', ['requested' => $requested]));
            }

            if (Quantity::compare($picked, $requested) < 0) {
                throw new BusinessRuleException(__('wms_picking.errors.use_short', ['requested' => $requested]));
            }

            $this->post($locked, $picked, null, null, $userId);

            return $locked->refresh();
        });
    }

    /**
     * Confirms several stops in one go.
     *
     * @param  list<string>  $lineIds
     * @return list<PickingTaskLine>
     */
    public function confirmBatch(PickingTask $task, array $lineIds, string $userId): array
    {
        return DB::transaction(function () use ($task, $lineIds, $userId): array {
            $lines = PickingTaskLine::query()->where('picking_task_id', $task->id)->whereIn('id', $lineIds)->orderBy('route_sequence')->get();

            if ($lines->count() !== count(array_unique($lineIds))) {
                throw new BusinessRuleException(__('wms_picking.errors.line_not_in_task'));
            }

            return $lines->map(fn (PickingTaskLine $line): PickingTaskLine => $this->confirm($line, $userId))->all();
        });
    }

    /**
     * Puts a stop aside; it stays open and blocks the completion of the task until it is picked or closed short.
     */
    public function skip(PickingTaskLine $line, string $userId): PickingTaskLine
    {
        return DB::transaction(function () use ($line, $userId): PickingTaskLine {
            $locked = $this->lockOpenLine($line, $userId);
            $locked->update(['status' => 'skipped']);
            $this->progress->refresh((string) $locked->picking_wave_id);

            return $locked->refresh();
        });
    }

    /**
     * What a short pick would post to the inventory ledger, for the confirmation modal.
     *
     * @return array<string, mixed>
     */
    public function previewShort(PickingTaskLine $line, string $quantity): array
    {
        $picked = Quantity::of($quantity);
        $requested = Quantity::of((string) $line->quantity_requested);
        $this->assertShortQuantity($picked, $requested);
        $short = Quantity::sub($requested, $picked);
        $bin = WarehouseBin::query()->find($line->source_location_id);
        $stockItem = StockItem::query()->find($line->stock_item_id);
        $preview = $this->stock->previewShortfall((string) $line->source_location_id, (string) $line->stock_item_id, $line->lot_id !== null ? (string) $line->lot_id : null, $short);

        return [
            'bin_id' => $line->source_location_id,
            'bin_code' => $bin?->code,
            'stock_item_id' => $line->stock_item_id,
            'sku' => $stockItem?->sku,
            'quantity_requested' => $requested,
            'quantity_picked' => $picked,
            'quantity_short' => $short,
            'book_on_hand' => $preview['on_hand'],
            'book_reserved' => $preview['reserved'],
            'adjustment_quantity' => Quantity::sub('0', $preview['adjustment']),
            'book_after' => Quantity::sub(Quantity::sub($preview['on_hand'], $picked), $preview['adjustment']),
        ];
    }

    /**
     * Closes a stop with less than requested and reconciles the bin.
     *
     * @return array{line: PickingTaskLine, reconciliation: array{reference: string|null, adjusted: string, reallocatable: string}}
     */
    public function short(PickingTaskLine $line, string $quantity, string $reason, string $userId): array
    {
        if (ShortReason::tryFrom($reason) === null) {
            throw new BusinessRuleException(__('wms_picking.errors.short_reason_invalid'));
        }

        return DB::transaction(function () use ($line, $quantity, $reason, $userId): array {
            $locked = $this->lockOpenLine($line, $userId);
            $picked = Quantity::of($quantity);
            $requested = Quantity::of((string) $locked->quantity_requested);
            $this->assertShortQuantity($picked, $requested);

            $reconciliation = $this->post($locked, $picked, $reason, Quantity::sub($requested, $picked), $userId);

            return ['line' => $locked->refresh(), 'reconciliation' => $reconciliation];
        });
    }

    /**
     * Frees the holds, moves what was found to staging, reconciles what was not, and closes the line and its shares.
     *
     * @return array{reference: string|null, adjusted: string, reallocatable: string}
     */
    private function post(PickingTaskLine $line, string $picked, ?string $reason, ?string $short, string $userId): array
    {
        $warehouseId = (string) PickingWave::query()->whereKey($line->picking_wave_id)->value('warehouse_id');
        $stagingBinId = (string) PickingWave::query()->whereKey($line->picking_wave_id)->value('staging_bin_id');
        $lotId = $line->lot_id !== null ? (string) $line->lot_id : null;
        $movementId = null;
        $itemForCheck = (string) $line->sales_order_item_id;

        if ($line->sales_order_item_id !== null) {
            $movementId = $this->stock->pick((string) $line->id, (string) $line->sales_order_item_id, (string) $line->stock_item_id, (string) $line->source_location_id, $stagingBinId, $lotId, Quantity::of((string) $line->quantity_requested), $picked, $userId);
        } else {
            $left = $picked;

            foreach (PickingTaskLineAllocation::query()->where('picking_task_line_id', $line->id)->orderBy('id')->lockForUpdate()->get() as $allocation) {
                $share = Quantity::min($left, (string) $allocation->quantity);
                $left = Quantity::sub($left, $share);
                $move = $this->stock->pick((string) $line->id, (string) $allocation->sales_order_line_id, (string) $line->stock_item_id, (string) $line->source_location_id, $stagingBinId, $lotId, Quantity::of((string) $allocation->quantity), $share, $userId);
                $movementId ??= $move;
                $allocation->update(['quantity_picked' => $share]);

                if (Quantity::compare($share, (string) $allocation->quantity) < 0) {
                    $itemForCheck = (string) $allocation->sales_order_line_id;
                }
            }
        }

        $reconciliation = ['reference' => null, 'adjusted' => '0.0000', 'reallocatable' => '0.0000'];

        if ($short !== null && Quantity::isPositive($short)) {
            $reconciliation = $this->stock->reconcileShortfall($warehouseId, $itemForCheck, (string) $line->source_location_id, (string) $line->stock_item_id, $lotId, $short, (string) $reason, $userId);
        }

        $line->update([
            'quantity_picked' => $picked,
            'quantity_short' => $short ?? '0',
            'short_reason' => $short !== null && Quantity::isPositive($short) ? $reason : null,
            'status' => $short !== null && Quantity::isPositive($short) ? 'short_picked' : 'picked',
            'picked_by_user_id' => $userId,
            'picked_at' => Carbon::now(),
            'adjustment_reference' => $reconciliation['reference'],
            'stock_movement_id' => $movementId,
        ]);

        $this->progress->refresh((string) $line->picking_wave_id);

        return $reconciliation;
    }

    private function lockOpenLine(PickingTaskLine $line, string $userId): PickingTaskLine
    {
        /** @var PickingTaskLine $locked */
        $locked = PickingTaskLine::query()->whereKey($line->id)->lockForUpdate()->firstOrFail();

        if (! in_array($locked->status, ['pending', 'skipped'], true)) {
            throw new BusinessRuleException(__('wms_picking.errors.line_closed'));
        }

        /** @var PickingTask $task */
        $task = PickingTask::query()->whereKey($locked->picking_task_id)->lockForUpdate()->firstOrFail();
        $this->assertWavePickable($task);
        $this->claim($task, $userId);

        if ($task->status === PickingTask::Pending) {
            $task->update(['status' => PickingTask::InProgress, 'started_at' => Carbon::now()]);
        }

        return $locked;
    }

    private function assertWavePickable(PickingTask $task): void
    {
        $status = (string) PickingWave::query()->whereKey($task->picking_wave_id)->value('status');

        if (! in_array($status, self::PickableWaveStatuses, true)) {
            throw new BusinessRuleException(__('wms_picking.errors.wave_not_pickable', ['status' => $status]));
        }

        if ($task->status === PickingTask::Cancelled || $task->status === PickingTask::Completed) {
            throw new BusinessRuleException(__('wms_picking.errors.task_closed'));
        }
    }

    private function claim(PickingTask $task, string $userId): void
    {
        if ($task->assigned_user_id !== null && (string) $task->assigned_user_id !== $userId) {
            throw new BusinessRuleException(__('wms_picking.errors.task_assigned_to_other'));
        }

        if ($task->assigned_user_id === null) {
            $task->update(['assigned_user_id' => $userId]);
        }
    }

    private function assertShortQuantity(string $picked, string $requested): void
    {
        if (Quantity::isNegative($picked) || Quantity::compare($picked, $requested) >= 0) {
            throw new BusinessRuleException(__('wms_picking.errors.short_below_requested', ['requested' => $requested]));
        }
    }

    /**
     * @return list<string>
     */
    private function locationCodes(PickingTaskLine $line): array
    {
        $bin = WarehouseBin::query()->find($line->source_location_id);

        return $bin === null ? [] : [mb_strtolower((string) $bin->barcode), mb_strtolower((string) $bin->code)];
    }

    /**
     * @return list<string>
     */
    private function itemCodes(PickingTaskLine $line): array
    {
        $item = StockItem::query()->find($line->stock_item_id);

        if ($item === null) {
            return [];
        }

        $codes = array_filter([$item->barcode_ean13, $item->barcode_custom, $item->sku], static fn (mixed $code): bool => $code !== null && $code !== '');

        if ($line->lot_id !== null) {
            $lot = StockLot::query()->find($line->lot_id);

            if ($lot !== null) {
                $codes[] = $lot->lot_number;
            }
        }

        return array_values(array_map(static fn (mixed $code): string => mb_strtolower((string) $code), $codes));
    }

    /**
     * @return list<string>
     */
    private function slotCodes(PickingTaskLine $line): array
    {
        $slotIds = $line->target_cart_slot_id !== null
            ? [(string) $line->target_cart_slot_id]
            : $line->allocations()->whereNotNull('target_cart_slot_id')->pluck('target_cart_slot_id')->map(static fn (mixed $id): string => (string) $id)->all();

        $codes = [];

        foreach (PickingCartSlot::query()->whereIn('id', $slotIds)->get() as $slot) {
            $codes[] = mb_strtolower((string) $slot->barcode);
            $codes[] = mb_strtolower((string) $slot->slot_code);
        }

        return $codes;
    }
}
