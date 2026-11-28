<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Eye size, bridge and temple length grid entry of a model (52 square 18-145).
 *
 * @property string $model_id
 * @property int $lens_width
 * @property int $bridge
 * @property int $temple_length
 * @property string|null $base_curve
 * @property string $label
 */
final class Caliber extends BaseEnterpriseModel
{
    protected $table = 'eyewear_caliber_sizes';

    protected function casts(): array
    {
        return [
            'lens_width' => 'integer',
            'bridge' => 'integer',
            'temple_length' => 'integer',
            'base_curve' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<CollectionModel, $this>
     */
    public function model(): BelongsTo
    {
        return $this->belongsTo(CollectionModel::class, 'model_id');
    }
}
