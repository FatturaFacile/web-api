<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Enums\AssetType;

/**
 * Pump, dosing controller, electrolysis cell, UV lamp, heat exchanger or sensor of a technical room, with warranty and maintenance intervals.
 *
 * @property string $installation_id
 * @property AssetType $asset_type
 * @property string $name
 * @property string|null $manufacturer
 * @property string|null $model
 * @property string|null $serial_number
 * @property Carbon|null $installed_on
 * @property Carbon|null $warranty_expires_on
 * @property int|null $maintenance_interval_months
 * @property Carbon|null $next_maintenance_due
 * @property int|null $replacement_interval_months
 * @property Carbon|null $replacement_due_on
 * @property string|null $notes
 */
final class TechnicalRoomAsset extends BaseEnterpriseModel
{
    protected $table = 'pool_technical_room_assets';

    protected function casts(): array
    {
        return [
            'asset_type' => AssetType::class,
            'installed_on' => 'date:Y-m-d',
            'warranty_expires_on' => 'date:Y-m-d',
            'next_maintenance_due' => 'date:Y-m-d',
            'replacement_due_on' => 'date:Y-m-d',
            'maintenance_interval_months' => 'integer',
            'replacement_interval_months' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<Installation, $this>
     */
    public function installation(): BelongsTo
    {
        return $this->belongsTo(Installation::class, 'installation_id');
    }
}
