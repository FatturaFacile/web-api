<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Listeners;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Modules\Manufacturing\Events\OperationConfirmedEvent;
use Modules\Manufacturing\Events\ProductionOrderCompletedEvent;
use Modules\QualityInspection\Application\Commands\TriggerQualityInspectionCheckCommand;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Services\InspectionService;
use Throwable;

/**
 * Mod 064 → quality: a confirmed routing operation opens the in-process inspections of the product, a completed production order the
 * final-output inspections. A fault here never undoes the production booking: it is logged and the inspection can be opened by hand.
 */
final readonly class OpenProductionInspectionsListener
{
    public function __construct(private InspectionService $inspections) {}

    public function onOperationConfirmed(OperationConfirmedEvent $event): void
    {
        $this->open(
            TriggerStage::IN_PROCESS_ROUTING_OPERATION,
            $event->productionOrderId,
            (float) $event->goodQuantity,
            'production_operation',
            $event->productionOrderOperationId,
        );
    }

    public function onOrderCompleted(ProductionOrderCompletedEvent $event): void
    {
        $this->open(TriggerStage::FINAL_PRODUCTION_OUTPUT, $event->productionOrderId, $event->completedQuantity, 'production_order', $event->productionOrderId, $event->orderNumber);
    }

    private function open(TriggerStage $stage, string $orderId, float $quantity, string $sourceType, string $sourceId, ?string $reference = null): void
    {
        if ($quantity <= 0) {
            return;
        }

        try {
            $order = DB::table('mfg_production_orders')->where('id', $orderId)->first(['mfg_item_id', 'order_number']);
            $productId = $order === null ? null : DB::table('mfg_items')->where('id', $order->mfg_item_id)->value('product_id');

            $this->inspections->trigger(new TriggerQualityInspectionCheckCommand(
                stage: $stage,
                productId: $productId === null ? null : (string) $productId,
                quantity: $quantity,
                sourceType: $sourceType,
                sourceId: $sourceId,
                sourceReference: $reference ?? ($order === null ? null : (string) $order->order_number),
            ));
        } catch (Throwable $exception) {
            Log::warning('Production quality inspection not opened.', ['production_order_id' => $orderId, 'stage' => $stage->value, 'error' => $exception->getMessage()]);
        }
    }
}
