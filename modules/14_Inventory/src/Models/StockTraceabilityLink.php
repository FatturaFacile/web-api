<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use App\Models\Contact;
use App\Models\DeliveryNote;
use App\Models\Invoice;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseReceipt;

/**
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $company_id
 * @property string $event_type
 * @property string|null $parent_lot_id
 * @property string|null $child_lot_id
 * @property string|null $parent_serial_id
 * @property string|null $child_serial_id
 * @property string|null $stock_item_id
 * @property float|string $quantity
 * @property string $uom
 * @property string|null $source_warehouse_id
 * @property string|null $source_bin_id
 * @property string|null $destination_warehouse_id
 * @property string|null $destination_bin_id
 * @property string|null $reference_type
 * @property string|null $reference_id
 * @property string|null $document_number
 * @property string|null $purchase_order_id
 * @property string|null $goods_receipt_id
 * @property string|null $production_order_id
 * @property string|null $delivery_note_id
 * @property string|null $invoice_id
 * @property string|null $rma_id
 * @property string|null $supplier_id
 * @property string|null $customer_id
 * @property string|null $stock_movement_id
 * @property Carbon|null $occurred_at
 * @property string|null $actor_user_id
 * @property string|null $notes
 */
final class StockTraceabilityLink extends BaseEnterpriseModel
{
    protected $table = 'stock_traceability_links';

    protected function casts(): array
    {
        return [
            'quantity' => 'decimal:4',
            'occurred_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<StockLot, $this>
     */
    public function parentLot(): BelongsTo
    {
        return $this->belongsTo(StockLot::class, 'parent_lot_id');
    }

    /**
     * @return BelongsTo<StockLot, $this>
     */
    public function childLot(): BelongsTo
    {
        return $this->belongsTo(StockLot::class, 'child_lot_id');
    }

    /**
     * @return BelongsTo<StockSerialNumber, $this>
     */
    public function parentSerial(): BelongsTo
    {
        return $this->belongsTo(StockSerialNumber::class, 'parent_serial_id');
    }

    /**
     * @return BelongsTo<StockSerialNumber, $this>
     */
    public function childSerial(): BelongsTo
    {
        return $this->belongsTo(StockSerialNumber::class, 'child_serial_id');
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function stockItem(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function sourceWarehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'source_warehouse_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function destinationWarehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'destination_warehouse_id');
    }

    /**
     * Procurement is referenced by name only: Inventory never imports Procurement classes.
     *
     * @return BelongsTo<PurchaseOrder, $this>
     */
    public function purchaseOrder(): BelongsTo
    {
        return $this->belongsTo('Modules\Procurement\Models\PurchaseOrder', 'purchase_order_id');
    }

    /**
     * @return BelongsTo<PurchaseReceipt, $this>
     */
    public function goodsReceipt(): BelongsTo
    {
        return $this->belongsTo('Modules\Procurement\Models\PurchaseReceipt', 'goods_receipt_id');
    }

    /**
     * @return BelongsTo<MfgProductionOrder, $this>
     */
    public function productionOrder(): BelongsTo
    {
        return $this->belongsTo(MfgProductionOrder::class, 'production_order_id');
    }

    /**
     * @return BelongsTo<DeliveryNote, $this>
     */
    public function deliveryNote(): BelongsTo
    {
        return $this->belongsTo(DeliveryNote::class, 'delivery_note_id');
    }

    /**
     * @return BelongsTo<Invoice, $this>
     */
    public function invoice(): BelongsTo
    {
        return $this->belongsTo(Invoice::class, 'invoice_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'supplier_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return BelongsTo<StockMovement, $this>
     */
    public function stockMovement(): BelongsTo
    {
        return $this->belongsTo(StockMovement::class, 'stock_movement_id');
    }
}
