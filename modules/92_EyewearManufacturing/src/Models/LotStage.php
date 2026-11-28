<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EyewearManufacturing\Domain\Enums\ProductionStage;
use Modules\EyewearManufacturing\Domain\Enums\StageStatus;

/**
 * Stage of a production lot at an external workshop, with the work in progress and the scrap.
 *
 * @property string $lot_id
 * @property int $sequence
 * @property ProductionStage $stage
 * @property string|null $subcontractor_contact_id
 * @property StageStatus $status
 * @property int $quantity_in
 * @property int $quantity_out
 * @property int $scrap_quantity
 * @property string $scrap_percent
 * @property string $expected_scrap_percent
 * @property Carbon|null $expected_end
 * @property Carbon|null $started_at
 * @property Carbon|null $completed_at
 */
final class LotStage extends BaseEnterpriseModel
{
    protected $table = 'eyewear_lot_stages';

    protected function casts(): array
    {
        return [
            'sequence' => 'integer',
            'stage' => ProductionStage::class,
            'status' => StageStatus::class,
            'quantity_in' => 'integer',
            'quantity_out' => 'integer',
            'scrap_quantity' => 'integer',
            'scrap_percent' => 'decimal:2',
            'expected_scrap_percent' => 'decimal:2',
            'expected_end' => 'date:Y-m-d',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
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
     * @return BelongsTo<Contact, $this>
     */
    public function subcontractor(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'subcontractor_contact_id');
    }
}
