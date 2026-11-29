<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EyewearManufacturing\Domain\Enums\TransferType;

/**
 * Hand over of semi-finished frames from a stage to the next, with the delivery note of a triangulation between two workshops.
 *
 * @property string $lot_id
 * @property string $from_stage_id
 * @property string|null $to_stage_id
 * @property string|null $from_contact_id
 * @property string|null $to_contact_id
 * @property int $quantity
 * @property int $scrap_quantity
 * @property TransferType $ddt_type
 * @property string|null $ddt_number
 * @property Carbon|null $issued_at
 * @property string|null $notes
 * @property string|null $created_by
 */
final class StageTransfer extends BaseEnterpriseModel
{
    protected $table = 'eyewear_stage_transfers';

    protected function casts(): array
    {
        return [
            'quantity' => 'integer',
            'scrap_quantity' => 'integer',
            'ddt_type' => TransferType::class,
            'issued_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<ProductionLot, $this>
     */
    public function lot(): BelongsTo
    {
        return $this->belongsTo(ProductionLot::class, 'lot_id');
    }

    /**
     * @return BelongsTo<LotStage, $this>
     */
    public function fromStage(): BelongsTo
    {
        return $this->belongsTo(LotStage::class, 'from_stage_id');
    }

    /**
     * @return BelongsTo<LotStage, $this>
     */
    public function toStage(): BelongsTo
    {
        return $this->belongsTo(LotStage::class, 'to_stage_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function fromContact(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'from_contact_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function toContact(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'to_contact_id');
    }
}
