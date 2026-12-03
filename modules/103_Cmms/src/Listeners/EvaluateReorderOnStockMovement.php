<?php

declare(strict_types=1);

namespace Modules\Cmms\Listeners;

use App\Events\Inventory\StockMovementRecorded;
use Illuminate\Support\Facades\Log;
use Modules\Cmms\Application\Services\ReorderService;
use Modules\Cmms\Models\CmmsSparePart;
use Modules\Cmms\Models\CmmsWorkOrderPart;
use Throwable;

/**
 * An outbound stock movement (a sale, a transfer, a consumption of another module) may take a spare part under its reorder point: the reorder check of the
 * product runs. The consumption of a work order does its own check, so that the request is linked to the order.
 */
final class EvaluateReorderOnStockMovement
{
    public function __construct(private readonly ReorderService $reorders) {}

    public function handle(StockMovementRecorded $event): void
    {
        $movement = $event->movement;

        if (! $event->isOutbound() || $movement->reference_type === CmmsWorkOrderPart::class || $movement->product_id === null) {
            return;
        }

        try {
            if (CmmsSparePart::query()->where('product_id', $movement->product_id)->exists()) {
                $this->reorders->evaluate((string) $movement->product_id);
            }
        } catch (Throwable $exception) {
            Log::warning('CMMS reorder check failed.', ['product_id' => (string) $movement->product_id, 'reason' => $exception->getMessage()]);
        }
    }
}
