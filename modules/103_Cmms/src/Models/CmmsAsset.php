<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Cmms\Domain\Enums\AssetLevel;
use Modules\Cmms\Domain\Enums\Criticality;
use Modules\Cmms\Domain\Enums\MeterType;
use Modules\Cmms\Domain\Enums\OperationalStatus;

/**
 * A piece of equipment in the five level hierarchy plant > production line > machine > sub-assembly > component (adjacency list plus materialized path).
 *
 * @property AssetLevel $asset_level
 * @property Criticality $criticality
 * @property OperationalStatus $operational_status
 * @property MeterType|null $meter_type
 * @property array<int|string, mixed>|null $specs
 * @property int $depth
 * @property int|null $manufacture_year
 * @property CarbonInterface|null $installation_date
 * @property CarbonInterface|null $warranty_expires_at
 * @property float $current_reading
 * @property float $operating_hours_per_day
 * @property CarbonInterface|null $last_reading_at
 */
final class CmmsAsset extends BaseEnterpriseModel
{
    protected $table = 'cmms_assets';

    protected function casts(): array
    {
        return [
            'asset_level' => AssetLevel::class,
            'criticality' => Criticality::class,
            'operational_status' => OperationalStatus::class,
            'meter_type' => MeterType::class,
            'specs' => 'array',
            'depth' => 'integer',
            'manufacture_year' => 'integer',
            'installation_date' => 'date',
            'warranty_expires_at' => 'date',
            'current_reading' => 'float',
            'operating_hours_per_day' => 'float',
            'last_reading_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<CmmsAsset, $this>
     */
    public function parent(): BelongsTo
    {
        return $this->belongsTo(CmmsAsset::class, 'parent_id');
    }

    /**
     * @return HasMany<CmmsAsset, $this>
     */
    public function children(): HasMany
    {
        return $this->hasMany(CmmsAsset::class, 'parent_id');
    }

    /**
     * @return HasMany<CmmsMeterReading, $this>
     */
    public function readings(): HasMany
    {
        return $this->hasMany(CmmsMeterReading::class, 'asset_id');
    }

    /**
     * @return HasMany<CmmsMaintenancePlan, $this>
     */
    public function plans(): HasMany
    {
        return $this->hasMany(CmmsMaintenancePlan::class, 'asset_id');
    }

    /**
     * @return HasMany<CmmsWorkOrder, $this>
     */
    public function workOrders(): HasMany
    {
        return $this->hasMany(CmmsWorkOrder::class, 'asset_id');
    }

    /**
     * @return HasMany<CmmsSparePart, $this>
     */
    public function spareParts(): HasMany
    {
        return $this->hasMany(CmmsSparePart::class, 'asset_id');
    }
}
