<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use App\Models\Contact;
use App\Models\DeliveryNote;
use App\Models\Invoice;
use App\Models\Product;
use App\Models\User;
use Carbon\CarbonImmutable;
use DateTimeInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Enums\LotComplianceStatus;

/**
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $company_id
 * @property string $stock_item_id
 * @property string|null $product_id
 * @property string $serial_number
 * @property string $status
 * @property string $compliance_status
 * @property string|null $block_reason
 * @property Carbon|null $blocked_at
 * @property string|null $blocked_by
 * @property string|null $current_warehouse_bin_id
 * @property string|null $current_warehouse_id
 * @property string|null $current_location_id
 * @property string|null $lot_id
 * @property string|null $stock_lot_id
 * @property Carbon|null $warranty_start_date
 * @property Carbon|null $warranty_end_date
 * @property int|null $warranty_months
 * @property string|null $warranty_terms
 * @property string|null $contact_id
 * @property string|null $customer_id
 * @property string|null $sales_ddt_id
 * @property string|null $invoice_id
 * @property Carbon|null $purchase_date
 * @property float|string|null $purchase_value
 * @property string|null $purchase_currency
 * @property string|null $notes
 */
class StockSerialNumber extends BaseEnterpriseModel
{
    protected $table = 'stock_serial_numbers';

    protected function casts(): array
    {
        return [
            'warranty_start_date' => 'date',
            'warranty_end_date' => 'date',
            'purchase_date' => 'date',
            'purchase_value' => 'decimal:2',
            'warranty_months' => 'integer',
            'blocked_at' => 'datetime',
        ];
    }

    protected static function booted(): void
    {
        self::saving(static function (self $serial): void {
            if ($serial->stock_lot_id !== null && $serial->lot_id === null) {
                $serial->lot_id = $serial->stock_lot_id;
            } elseif ($serial->lot_id !== null && $serial->stock_lot_id === null) {
                $serial->stock_lot_id = $serial->lot_id;
            } elseif ($serial->isDirty('lot_id')) {
                $serial->stock_lot_id = $serial->lot_id;
            } elseif ($serial->isDirty('stock_lot_id')) {
                $serial->lot_id = $serial->stock_lot_id;
            }

            if ($serial->current_location_id !== null && $serial->current_warehouse_bin_id === null) {
                $serial->current_warehouse_bin_id = $serial->current_location_id;
            } elseif ($serial->current_warehouse_bin_id !== null && $serial->current_location_id === null) {
                $serial->current_location_id = $serial->current_warehouse_bin_id;
            } elseif ($serial->isDirty('current_warehouse_bin_id')) {
                $serial->current_location_id = $serial->current_warehouse_bin_id;
            } elseif ($serial->isDirty('current_location_id')) {
                $serial->current_warehouse_bin_id = $serial->current_location_id;
            }

            if ($serial->current_warehouse_bin_id !== null && $serial->current_warehouse_id === null) {
                $warehouseId = WarehouseBin::query()
                    ->where('id', $serial->current_warehouse_bin_id)
                    ->value('warehouse_id');
                if (is_string($warehouseId) && $warehouseId !== '') {
                    $serial->current_warehouse_id = $warehouseId;
                }
            }

            if ($serial->customer_id !== null && $serial->contact_id === null) {
                $serial->contact_id = $serial->customer_id;
            } elseif ($serial->contact_id !== null && $serial->customer_id === null) {
                $serial->customer_id = $serial->contact_id;
            } elseif ($serial->isDirty('contact_id')) {
                $serial->customer_id = $serial->contact_id;
            } elseif ($serial->isDirty('customer_id')) {
                $serial->contact_id = $serial->customer_id;
            }

            if ($serial->product_id === null && $serial->stock_item_id !== '') {
                $productId = StockItem::query()
                    ->where('id', $serial->stock_item_id)
                    ->value('product_id');
                if (is_string($productId) && $productId !== '') {
                    $serial->product_id = $productId;
                }
            }

            if (! $serial->compliance_status) {
                $serial->compliance_status = LotComplianceStatus::Released->value;
            }
        });
    }

    public function isRestricted(): bool
    {
        if (in_array((string) $this->compliance_status, LotComplianceStatus::restrictedValues(), true)) {
            return true;
        }

        if ($this->status === 'scrapped') {
            return true;
        }

        return false;
    }

    public function activateWarranty(DateTimeInterface|string $dispatchDate, ?int $months = null): void
    {
        $start = $dispatchDate instanceof DateTimeInterface
            ? CarbonImmutable::instance($dispatchDate)
            : CarbonImmutable::parse($dispatchDate);
        $durationMonths = max(1, $months ?? (int) ($this->warranty_months ?? 24));

        $this->warranty_months = $durationMonths;
        $this->warranty_start_date = Carbon::parse($start->toDateString());
        $this->warranty_end_date = Carbon::parse($start->addMonths($durationMonths)->toDateString());
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }

    /**
     * @return BelongsTo<WarehouseBin, $this>
     */
    public function bin(): BelongsTo
    {
        return $this->belongsTo(WarehouseBin::class, 'current_warehouse_bin_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'current_warehouse_id');
    }

    /**
     * @return BelongsTo<StockLot, $this>
     */
    public function lot(): BelongsTo
    {
        return $this->belongsTo(StockLot::class, 'lot_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return BelongsTo<DeliveryNote, $this>
     */
    public function salesDdt(): BelongsTo
    {
        return $this->belongsTo(DeliveryNote::class, 'sales_ddt_id');
    }

    /**
     * @return BelongsTo<Invoice, $this>
     */
    public function invoice(): BelongsTo
    {
        return $this->belongsTo(Invoice::class, 'invoice_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function blockedByUser(): BelongsTo
    {
        return $this->belongsTo(User::class, 'blocked_by');
    }

    /**
     * @return HasMany<StockTraceabilityLink, $this>
     */
    public function traceabilityParentLinks(): HasMany
    {
        return $this->hasMany(StockTraceabilityLink::class, 'child_serial_id');
    }

    /**
     * @return HasMany<StockTraceabilityLink, $this>
     */
    public function traceabilityChildLinks(): HasMany
    {
        return $this->hasMany(StockTraceabilityLink::class, 'parent_serial_id');
    }
}
