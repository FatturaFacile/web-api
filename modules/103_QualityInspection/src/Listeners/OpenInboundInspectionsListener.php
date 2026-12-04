<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Listeners;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Modules\Inventory\Services\PurchaseOrderLineStockItemResolver;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\QualityInspection\Application\Commands\TriggerQualityInspectionCheckCommand;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Services\InspectionService;
use Throwable;

/**
 * Mod 047 → quality: every posted goods receipt line opens the mandatory inbound inspections of the control plans of its product. A fault
 * here never undoes the receipt: it is logged and the inspection can be opened by hand.
 */
final readonly class OpenInboundInspectionsListener
{
    public function __construct(private InspectionService $inspections, private PurchaseOrderLineStockItemResolver $stockItems) {}

    public function handle(GoodsReceivedEvent $event): void
    {
        $supplierId = DB::table('purchase_orders')->where('id', $event->purchaseOrderId)->value('supplier_id');

        foreach ($event->receivedLines as $line) {
            $quantity = (float) $line['quantity_accepted'];

            if ($quantity <= 0) {
                continue;
            }

            try {
                $item = $this->stockItems->resolve($line['purchase_order_line_id'], $event->tenantId);

                $this->inspections->trigger(new TriggerQualityInspectionCheckCommand(
                    stage: TriggerStage::INBOUND_GOODS_RECEIPT,
                    productId: $item?->product_id === null ? null : (string) $item->product_id,
                    quantity: $quantity,
                    sourceType: 'purchase_receipt',
                    sourceId: $event->receiptId,
                    sourceReference: $event->receiptNumber,
                    lotCode: empty($line['lot_number']) ? null : (string) $line['lot_number'],
                    supplierId: $supplierId === null ? null : (string) $supplierId,
                ));
            } catch (Throwable $exception) {
                Log::warning('Inbound quality inspection not opened.', ['receipt_id' => $event->receiptId, 'error' => $exception->getMessage()]);
            }
        }
    }
}
