<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\ElectronicsRepair\Domain\Enums\QualityTier;

/**
 * A spare part fitted on a ticket (scanned by barcode), with the serial / batch number for the supplier RMA.
 *
 * @property string $ticket_id
 * @property string|null $variant_id
 * @property string|null $barcode
 * @property string $description
 * @property QualityTier|null $quality_tier
 * @property string|null $serial_or_batch
 * @property int $quantity
 * @property string $unit_price
 * @property bool $is_defective
 * @property string|null $defect_note
 * @property bool $stock_deducted
 */
final class TicketPart extends BaseEnterpriseModel
{
    protected $table = 'erepair_ticket_parts';

    protected function casts(): array
    {
        return [
            'quality_tier' => QualityTier::class,
            'quantity' => 'integer',
            'unit_price' => 'decimal:2',
            'is_defective' => 'boolean',
            'stock_deducted' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<RepairTicket, $this>
     */
    public function ticket(): BelongsTo
    {
        return $this->belongsTo(RepairTicket::class, 'ticket_id');
    }

    /**
     * @return BelongsTo<PartVariant, $this>
     */
    public function variant(): BelongsTo
    {
        return $this->belongsTo(PartVariant::class, 'variant_id');
    }

    /**
     * @return HasOne<RmaClaim, $this>
     */
    public function rmaClaim(): HasOne
    {
        return $this->hasOne(RmaClaim::class, 'ticket_part_id');
    }

    public function lineTotal(): string
    {
        return number_format($this->quantity * (float) $this->unit_price, 2, '.', '');
    }
}
