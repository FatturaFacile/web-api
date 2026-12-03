<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IndustrialEam\Domain\Enums\CapacityBlockKind;

/**
 * Unavailability slot of a work center caused by maintenance: planned for the estimated downtime of a preventive order, or open ended for a breakdown (no end
 * until the machine restarts). The planning (APS) reads the active blocks as lost capacity.
 *
 * @property string|null $work_center_id
 * @property string $asset_id
 * @property string|null $work_order_id
 * @property CapacityBlockKind $kind
 * @property CarbonInterface $starts_at
 * @property CarbonInterface|null $ends_at
 * @property CarbonInterface|null $released_at
 */
final class EamCapacityBlock extends BaseEnterpriseModel
{
    protected $table = 'ieam_capacity_blocks';

    protected function casts(): array
    {
        return [
            'kind' => CapacityBlockKind::class,
            'starts_at' => 'datetime',
            'ends_at' => 'datetime',
            'released_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<EamAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(EamAsset::class, 'asset_id');
    }
}
