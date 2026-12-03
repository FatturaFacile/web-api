<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\AsnStatus;

/**
 * An advance shipping notice (ASN) of a supplier: the supplier delivery note, the lines with lots and expiry dates and
 * the logistic units with their SSCC, announced before the goods arrive.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $purchase_order_id
 * @property string $asn_number
 * @property string $supplier_ddt_number
 * @property Carbon|null $supplier_ddt_date
 * @property Carbon $ship_date
 * @property Carbon|null $expected_arrival_date
 * @property string|null $carrier_name
 * @property string|null $tracking_number
 * @property int|null $packages_count
 * @property string|null $gross_weight_kg
 * @property AsnStatus $status
 * @property string|null $notes
 * @property string|null $created_by_user_id
 * @property Carbon|null $submitted_at
 * @property Carbon|null $receiving_started_at
 * @property Carbon|null $received_at
 * @property Carbon|null $cancelled_at
 * @property string|null $cancel_reason
 * @property string|null $last_purchase_receipt_id
 * @property Supplier|null $supplier
 * @property PurchaseOrder|null $purchaseOrder
 */
final class Asn extends BaseEnterpriseModel
{
    protected $table = 'sp_asns';

    protected function casts(): array
    {
        return [
            'status' => AsnStatus::class,
            'supplier_ddt_date' => 'date',
            'ship_date' => 'date',
            'expected_arrival_date' => 'date',
            'packages_count' => 'integer',
            'gross_weight_kg' => 'decimal:3',
            'submitted_at' => 'datetime',
            'receiving_started_at' => 'datetime',
            'received_at' => 'datetime',
            'cancelled_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<AsnLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(AsnLine::class, 'asn_id')->orderBy('line_number');
    }

    /**
     * @return HasMany<AsnLogisticUnit, $this>
     */
    public function logisticUnits(): HasMany
    {
        return $this->hasMany(AsnLogisticUnit::class, 'asn_id')->orderBy('created_at')->orderBy('sscc');
    }

    /**
     * @return BelongsTo<PurchaseOrder, $this>
     */
    public function purchaseOrder(): BelongsTo
    {
        return $this->belongsTo(PurchaseOrder::class, 'purchase_order_id');
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }
}
