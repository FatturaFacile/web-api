<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use App\Models\Attachment;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Actions\CreateInventoryAdjustmentAction;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\DTOs\InventoryAdjustmentDTO;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Services\LotRecallService;
use Modules\Inventory\Services\SupplierReceiptStockService;
use Modules\Invoicing\Models\SalesDeliveryNote;
use Modules\Manufacturing\Contracts\ProductionPlanningServiceInterface;
use Modules\Manufacturing\DTOs\CreateProductionOrderDTO;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Procurement\DTOs\ProcessPurchaseReturnDTO;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Services\ProcurementService;
use Modules\QualityInspection\Contracts\ErpGateway;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiNcr;

/**
 * The ERP gateway on top of the real services: lot quarantine (Mod 053), quarantine bin and transfers (Mod 051), inventory adjustments
 * (Mod 058), production orders (Mod 064), purchase returns (Mod 047) and the attachments of the delivery notes (Mod 040).
 */
final readonly class LaravelErpGateway implements ErpGateway
{
    public function __construct(
        private LotRecallService $lots,
        private DoubleEntryMovementServiceInterface $movements,
        private SupplierReceiptStockService $receiptStock,
        private CreateInventoryAdjustmentAction $adjustments,
        private ProductionPlanningServiceInterface $production,
        private ProcurementService $procurement,
    ) {}

    public function holdLot(string $lotId, string $reason, ?string $actorId): bool
    {
        $lot = StockLot::query()->find($lotId);

        if (! $lot instanceof StockLot) {
            return false;
        }

        $this->lots->quarantine($lot, $reason, 'quarantine', false, $actorId);

        return true;
    }

    public function releaseLot(string $lotId, string $reason, ?string $actorId): bool
    {
        $lot = StockLot::query()->find($lotId);

        if (! $lot instanceof StockLot) {
            return false;
        }

        $this->lots->release($lot, $reason, false, $actorId);

        return true;
    }

    public function moveToQuarantine(QiNcr $ncr, ?string $actorId): ?string
    {
        if ($ncr->lot_id === null || $ncr->origin_location_id === null) {
            return null;
        }

        $lot = StockLot::query()->find($ncr->lot_id);
        $warehouse = $this->warehouseOfBin($ncr->origin_location_id);

        if (! $lot instanceof StockLot || ! $warehouse instanceof Warehouse) {
            return null;
        }

        $quarantineBin = $this->receiptStock->quarantineBin($warehouse);

        if ((string) $quarantineBin->id !== $ncr->origin_location_id && (float) $ncr->quantity > 0) {
            $this->movements->executeTransfer(new StockTransferDTO(
                stockItemId: (string) $lot->stock_item_id,
                sourceBinId: $ncr->origin_location_id,
                destinationBinId: (string) $quarantineBin->id,
                quantity: (float) $ncr->quantity,
                movementType: 'INTERNAL_TRANSFER',
                lotId: (string) $lot->id,
                originDocumentType: 'qi_ncr',
                originDocumentId: (string) $ncr->id,
                userId: $actorId,
                notes: $ncr->number,
            ));
        }

        return (string) $quarantineBin->id;
    }

    public function createReworkOrder(QiNcr $ncr, ?string $actorId): string
    {
        if ($ncr->tenant_id === null || $ncr->product_id === null) {
            throw QualityInspectionException::because('rework_product_missing');
        }

        $item = MfgItem::query()->where('tenant_id', $ncr->tenant_id)->where('product_id', $ncr->product_id)->first();

        if (! $item instanceof MfgItem) {
            throw QualityInspectionException::because('rework_item_not_manufactured');
        }

        $order = $this->production->planOrder(new CreateProductionOrderDTO(
            tenantId: (string) $ncr->tenant_id,
            mfgItemId: (string) $item->id,
            targetQuantity: (string) $ncr->quantity,
            plannedStartDate: now()->toDateString(),
            plannedEndDate: now()->addDays(7)->toDateString(),
            notes: 'Rework of '.$ncr->number,
            createdBy: $actorId,
        ));

        return (string) $order->id;
    }

    public function writeOffScrap(QiNcr $ncr, ?string $actorId): string
    {
        $binId = $ncr->quarantine_location_id ?? $ncr->origin_location_id;
        $lot = $ncr->lot_id === null ? null : StockLot::query()->find($ncr->lot_id);

        if ($binId === null || ! $lot instanceof StockLot || $actorId === null) {
            throw QualityInspectionException::because('scrap_stock_unresolved');
        }

        $warehouse = $this->warehouseOfBin($binId);

        if (! $warehouse instanceof Warehouse) {
            throw QualityInspectionException::because('scrap_stock_unresolved');
        }

        $adjustment = $this->adjustments->execute(new InventoryAdjustmentDTO(
            warehouseId: (string) $warehouse->id,
            reason: 'scrap',
            lines: [[
                'stock_item_id' => (string) $lot->stock_item_id,
                'warehouse_bin_id' => $binId,
                'quantity_delta' => -abs((float) $ncr->quantity),
                'unit_cost' => (float) $ncr->unit_cost,
                'lot_id' => (string) $lot->id,
            ]],
            userId: $actorId,
            notes: 'Scrap of '.$ncr->number,
        ));

        return (string) $adjustment->id;
    }

    public function createSupplierReturn(QiNcr $ncr, ?string $actorId): string
    {
        $inspection = $ncr->inspection_id === null ? null : QiInspection::query()->find($ncr->inspection_id);
        $receipt = $inspection instanceof QiInspection && $inspection->source_type === 'purchase_receipt' && $inspection->source_id !== null
            ? PurchaseReceipt::query()->find($inspection->source_id)
            : null;

        if (! $receipt instanceof PurchaseReceipt || $actorId === null) {
            throw QualityInspectionException::because('supplier_return_source_missing');
        }

        $lines = PurchaseReceiptLine::query()->where('purchase_receipt_id', $receipt->id)->get();
        $line = $lines->first(static fn (PurchaseReceiptLine $candidate): bool => $ncr->lot_code !== null && $candidate->lot_number === $ncr->lot_code) ?? ($lines->count() === 1 ? $lines->first() : null);
        $order = PurchaseOrder::query()->find($receipt->purchase_order_id);

        if (! $line instanceof PurchaseReceiptLine || ! $order instanceof PurchaseOrder) {
            throw QualityInspectionException::because('supplier_return_source_missing');
        }

        $return = $this->procurement->processPurchaseReturn(new ProcessPurchaseReturnDTO(
            purchaseOrderId: (string) $order->id,
            supplierId: (string) ($ncr->supplier_id ?? $order->supplier_id),
            returnDate: now()->toDateString(),
            returnedByUserId: $actorId,
            lines: [['purchase_receipt_line_id' => (string) $line->id, 'quantity_returned' => (string) $ncr->quantity, 'reason' => $ncr->title]],
            purchaseReceiptId: (string) $receipt->id,
            reason: $ncr->number,
            tenantId: $ncr->tenant_id,
        ));

        return (string) $return->id;
    }

    public function findLotId(?string $productId, string $lotCode): ?string
    {
        $lot = StockLot::query()
            ->where('lot_number', $lotCode)
            ->when($productId !== null, static fn ($query) => $query->where('product_id', $productId))
            ->first();

        return $lot instanceof StockLot ? (string) $lot->id : null;
    }

    public function productCategoryId(string $productId): ?string
    {
        $category = DB::table('products')->where('id', $productId)->value('category_id');

        return $category === null ? null : (string) $category;
    }

    public function attachToDeliveryNote(string $deliveryNoteId, string $path, string $originalName, string $mime, int $size, ?string $actorId): bool
    {
        $note = SalesDeliveryNote::query()->find($deliveryNoteId);

        if (! $note instanceof SalesDeliveryNote) {
            return false;
        }

        Attachment::query()->create([
            'tenant_id' => $note->tenant_id,
            'attachable_type' => $note->getMorphClass(),
            'attachable_id' => $note->id,
            'uploaded_by' => $actorId,
            'original_name' => $originalName,
            'disk' => QiStorage::disk(),
            'path' => $path,
            'mime_type' => $mime,
            'size' => $size,
        ]);

        return true;
    }

    private function warehouseOfBin(string $binId): ?Warehouse
    {
        $warehouseId = DB::table('warehouse_bins as bins')
            ->join('warehouse_racks as racks', 'racks.id', '=', 'bins.warehouse_rack_id')
            ->join('warehouse_aisles as aisles', 'aisles.id', '=', 'racks.warehouse_aisle_id')
            ->join('warehouse_zones as zones', 'zones.id', '=', 'aisles.warehouse_zone_id')
            ->where('bins.id', $binId)
            ->value('zones.warehouse_id');

        return $warehouseId === null ? null : Warehouse::query()->find((string) $warehouseId);
    }
}
