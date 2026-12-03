<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use App\Models\Warehouse;
use Modules\Inventory\Models\StockLot;
use Modules\Procurement\Models\Supplier;
use Modules\Returns\Services\ReturnsStockBooker;
use Modules\Returns\Services\SupplierReturnService;
use Modules\RmaEngine\Application\Contracts\ReturnInventoryGateway;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaAuthorizationLine;

/**
 * Books the stock effect of the inspection through the inventory stock service. Sellable goods return to the warehouse; quarantine / repair and
 * scrap use their own bays (warehouses RMA-QUAR and RMA-SCRAP) so the goods never count as sellable stock; scrap is booked in and out of the scrap
 * bay so the write-off stays on the movement trail; goods for the supplier enter the warehouse and a back-to-back supplier return is drafted.
 */
final readonly class StockReturnInventoryGateway implements ReturnInventoryGateway
{
    public const string QuarantineBay = 'RMA-QUAR';

    public const string ScrapBay = 'RMA-SCRAP';

    public function __construct(private ReturnsStockBooker $stock, private SupplierReturnService $supplierReturns) {}

    public function restock(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId): GatewayResult
    {
        $warehouse = $this->stock->warehouse((string) $rma->tenant_id, $warehouseId ?? $rma->warehouse_id);
        $movement = $this->stock->receive((string) $line->product_id, $quantity, $warehouse, $rma, $this->note('restock', $rma));

        return new GatewayResult($movement, $rma->rma_number, null, ['warehouse_id' => (string) $warehouse->id]);
    }

    public function quarantine(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId): GatewayResult
    {
        $bay = $this->bay((string) $rma->tenant_id, self::QuarantineBay, 'RMA quarantine / repair');
        $movement = $this->stock->receive((string) $line->product_id, $quantity, $bay, $rma, $this->note('quarantine', $rma));

        return new GatewayResult($movement, $rma->rma_number, null, ['warehouse_id' => (string) $bay->id, 'lot_blocked' => $this->flagLot($line)]);
    }

    public function scrap(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId): GatewayResult
    {
        $bay = $this->bay((string) $rma->tenant_id, self::ScrapBay, 'RMA scrap / write-off');
        $this->stock->receive((string) $line->product_id, $quantity, $bay, $rma, $this->note('scrap_in', $rma));
        $movement = $this->stock->issue((string) $line->product_id, $quantity, $bay, $rma, $this->note('scrap_out', $rma));

        return new GatewayResult($movement, $rma->rma_number, null, ['warehouse_id' => (string) $bay->id]);
    }

    public function returnToSupplier(RmaAuthorization $rma, RmaAuthorizationLine $line, string $quantity, ?string $warehouseId, ?string $userId): GatewayResult
    {
        $supplierId = $line->supplier_id ?? $this->lotSupplier($line);

        if ($supplierId === null || ! Supplier::query()->where('tenant_id', $rma->tenant_id)->whereKey($supplierId)->exists()) {
            throw RmaError::on('lines', 'inspect.supplier_required', ['line' => (string) $line->description]);
        }

        $warehouse = $this->stock->warehouse((string) $rma->tenant_id, $warehouseId ?? $rma->warehouse_id);
        $movement = $this->stock->receive((string) $line->product_id, $quantity, $warehouse, $rma, $this->note('supplier', $rma));
        $return = $this->supplierReturns->create((string) $rma->tenant_id, [
            'supplier_id' => $supplierId,
            'warehouse_id' => (string) $warehouse->id,
            'rma_id' => (string) $rma->id,
            'notes' => $rma->rma_number,
            'currency' => $rma->currency,
            'lines' => [[
                'product_id' => (string) $line->product_id,
                'description' => $line->description,
                'quantity' => $quantity,
                'rma_line_id' => (string) $line->id,
                'serial_number' => $line->serial_number,
                'lot_number' => $line->lot_number,
            ]],
        ], $userId);

        return new GatewayResult((string) $return->id, (string) $return->return_number, null, [
            'supplier_id' => $supplierId,
            'stock_movement_id' => $movement,
            'warehouse_id' => (string) $warehouse->id,
        ]);
    }

    private function bay(string $tenantId, string $code, string $name): Warehouse
    {
        $bay = Warehouse::query()->where('tenant_id', $tenantId)->where('code', $code)->first();

        return $bay ?? Warehouse::create(['tenant_id' => $tenantId, 'code' => $code, 'name' => $name, 'is_primary' => false]);
    }

    private function lotSupplier(RmaAuthorizationLine $line): ?string
    {
        $lot = $this->lot($line);

        return $lot?->supplier_id;
    }

    /**
     * Blocks the lot of the goods that went to quarantine so it is not sold while the repair or the supplier claim is open.
     */
    private function flagLot(RmaAuthorizationLine $line): bool
    {
        $lot = $this->lot($line);

        if ($lot === null || $lot->is_quarantined) {
            return false;
        }

        $lot->update(['is_quarantined' => true, 'quarantined_at' => now(), 'quarantine_reason' => 'RMA '.$line->rma_id]);

        return true;
    }

    private function lot(RmaAuthorizationLine $line): ?StockLot
    {
        return $line->lot_or_serial_id === null ? null : StockLot::query()->find($line->lot_or_serial_id);
    }

    private function note(string $kind, RmaAuthorization $rma): string
    {
        return __('rma_errors.stock.'.$kind, ['number' => $rma->rma_number]);
    }
}
