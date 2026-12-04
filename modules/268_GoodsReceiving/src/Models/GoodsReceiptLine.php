<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\GoodsReceiving\Enums\EnforcementMode;
use Modules\GoodsReceiving\Enums\QualityStatus;
use Modules\GoodsReceiving\Enums\ToleranceStatus;

/**
 * A received order line: quantities split in free stock, quarantine and rejected, the tolerance outcome and the quality-control state.
 *
 * @property string $id
 * @property string $goods_receipt_id
 * @property string $purchase_order_line_id
 * @property int $line_number
 * @property string|null $item_id
 * @property string $ordered_quantity
 * @property string $previously_received_quantity
 * @property string $received_quantity
 * @property string $accepted_quantity
 * @property string $quarantined_quantity
 * @property string $rejected_quantity
 * @property string|null $unit_of_measure
 * @property ToleranceStatus $tolerance_status
 * @property string $variance_pct
 * @property string $over_delivery_pct_applied
 * @property string $under_delivery_pct_applied
 * @property EnforcementMode $enforcement_mode
 * @property bool $is_final_delivery
 * @property bool $requires_quality_control
 * @property QualityStatus $quality_status
 * @property string|null $quality_inspection_id
 * @property string $quality_released_quantity
 * @property Carbon|null $quality_resolved_at
 * @property string|null $quality_resolved_by
 * @property string|null $quality_resolution_notes
 * @property list<string>|null $purchase_receipt_line_ids
 * @property string|null $destination_location_id
 * @property string|null $notes
 * @property string|null $ncr_id
 * @property string|null $ncr_number
 * @property string|null $ncr_severity
 * @property Carbon|null $ncr_raised_at
 * @property string|null $ncr_raised_by
 */
final class GoodsReceiptLine extends BaseEnterpriseModel
{
    protected $table = 'goods_receiving_lines';

    protected function casts(): array
    {
        return [
            'tolerance_status' => ToleranceStatus::class,
            'enforcement_mode' => EnforcementMode::class,
            'quality_status' => QualityStatus::class,
            'line_number' => 'integer',
            'ordered_quantity' => 'decimal:4',
            'previously_received_quantity' => 'decimal:4',
            'received_quantity' => 'decimal:4',
            'accepted_quantity' => 'decimal:4',
            'quarantined_quantity' => 'decimal:4',
            'rejected_quantity' => 'decimal:4',
            'variance_pct' => 'decimal:4',
            'over_delivery_pct_applied' => 'decimal:2',
            'under_delivery_pct_applied' => 'decimal:2',
            'quality_released_quantity' => 'decimal:4',
            'is_final_delivery' => 'boolean',
            'requires_quality_control' => 'boolean',
            'quality_resolved_at' => 'datetime',
            'ncr_raised_at' => 'datetime',
            'purchase_receipt_line_ids' => 'array',
        ];
    }

    /**
     * @return BelongsTo<GoodsReceipt, $this>
     */
    public function receipt(): BelongsTo
    {
        return $this->belongsTo(GoodsReceipt::class, 'goods_receipt_id');
    }

    /**
     * @return HasMany<GoodsReceiptTracking, $this>
     */
    public function tracking(): HasMany
    {
        return $this->hasMany(GoodsReceiptTracking::class, 'goods_receipt_line_id')->orderBy('lot_number')->orderBy('serial_number')->orderBy('id');
    }
}
