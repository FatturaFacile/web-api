<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\GoodsReceiving\Enums\PackageCondition;
use Modules\GoodsReceiving\Enums\ReceiptStatus;
use Modules\Procurement\Models\PurchaseOrder;

/**
 * Entrata merci: the physical arrival of goods against a purchase order, with the supplier DDT, the carrier and the package condition.
 *
 * @property string $id
 * @property string $receipt_number
 * @property string $purchase_order_id
 * @property string $supplier_id
 * @property string|null $warehouse_id
 * @property string $supplier_ddt_number
 * @property Carbon|null $supplier_ddt_date
 * @property Carbon $physical_arrival_date
 * @property string|null $carrier_name
 * @property string|null $tracking_number
 * @property int $package_count
 * @property PackageCondition $package_condition
 * @property string|null $package_condition_notes
 * @property ReceiptStatus $status
 * @property string|null $tolerance_decision
 * @property string|null $tolerance_approved_by
 * @property Carbon|null $tolerance_approved_at
 * @property string|null $tolerance_approval_notes
 * @property string|null $tolerance_rejected_by
 * @property Carbon|null $tolerance_rejected_at
 * @property string|null $tolerance_rejection_notes
 * @property list<array<string, mixed>>|null $tolerance_warnings
 * @property Carbon|null $internal_voucher_generated_at
 * @property Carbon|null $posted_at
 * @property string|null $posted_by
 * @property list<string>|null $purchase_receipt_ids
 * @property string|null $notes
 * @property string|null $created_by
 */
final class GoodsReceipt extends BaseEnterpriseModel
{
    protected $table = 'goods_receiving_receipts';

    protected function casts(): array
    {
        return [
            'status' => ReceiptStatus::class,
            'package_condition' => PackageCondition::class,
            'supplier_ddt_date' => 'date',
            'physical_arrival_date' => 'date',
            'package_count' => 'integer',
            'tolerance_approved_at' => 'datetime',
            'tolerance_rejected_at' => 'datetime',
            'tolerance_warnings' => 'array',
            'internal_voucher_generated_at' => 'datetime',
            'posted_at' => 'datetime',
            'purchase_receipt_ids' => 'array',
        ];
    }

    /**
     * @return BelongsTo<PurchaseOrder, $this>
     */
    public function purchaseOrder(): BelongsTo
    {
        return $this->belongsTo(PurchaseOrder::class, 'purchase_order_id');
    }

    /**
     * @return HasMany<GoodsReceiptLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(GoodsReceiptLine::class, 'goods_receipt_id')->orderBy('line_number')->orderBy('id');
    }
}
