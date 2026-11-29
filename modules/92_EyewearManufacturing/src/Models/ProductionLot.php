<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\EyewearManufacturing\Domain\Enums\LotStatus;

/**
 * Production lot of one model, colorway and caliber, run through the chained subcontracting stages.
 *
 * @property string $model_id
 * @property string $colorway_id
 * @property string $caliber_id
 * @property string|null $lens_type
 * @property string $reference
 * @property int $quantity_planned
 * @property int $quantity_start
 * @property int $quantity_good
 * @property int $quantity_scrap
 * @property LotStatus $status
 * @property string|null $current_stage
 * @property Carbon|null $planned_start
 * @property Carbon|null $eta
 * @property array<int|string, mixed>|null $requirements
 * @property array<int|string, mixed>|null $shortfalls
 * @property string|null $created_by
 */
final class ProductionLot extends BaseEnterpriseModel
{
    protected $table = 'eyewear_production_lots';

    protected function casts(): array
    {
        return [
            'quantity_planned' => 'integer',
            'quantity_start' => 'integer',
            'quantity_good' => 'integer',
            'quantity_scrap' => 'integer',
            'status' => LotStatus::class,
            'planned_start' => 'date:Y-m-d',
            'eta' => 'date:Y-m-d',
            'requirements' => 'array',
            'shortfalls' => 'array',
        ];
    }

    /**
     * @return BelongsTo<CollectionModel, $this>
     */
    public function model(): BelongsTo
    {
        return $this->belongsTo(CollectionModel::class, 'model_id');
    }

    /**
     * @return BelongsTo<Colorway, $this>
     */
    public function colorway(): BelongsTo
    {
        return $this->belongsTo(Colorway::class, 'colorway_id');
    }

    /**
     * @return BelongsTo<Caliber, $this>
     */
    public function caliber(): BelongsTo
    {
        return $this->belongsTo(Caliber::class, 'caliber_id');
    }

    /**
     * @return HasMany<LotStage, $this>
     */
    public function stages(): HasMany
    {
        return $this->hasMany(LotStage::class, 'lot_id');
    }

    /**
     * @return HasMany<StageTransfer, $this>
     */
    public function transfers(): HasMany
    {
        return $this->hasMany(StageTransfer::class, 'lot_id');
    }
}
