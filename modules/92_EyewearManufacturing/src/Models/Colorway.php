<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Front and temple colorway of a model (C01 glossy black, C02 havana tortoise).
 *
 * @property string $model_id
 * @property string $code
 * @property string $name
 * @property string|null $front_color
 * @property string|null $temple_color
 * @property string|null $front_image_url
 * @property string|null $three_quarter_image_url
 * @property bool $is_active
 */
final class Colorway extends BaseEnterpriseModel
{
    protected $table = 'eyewear_colorways';

    protected function casts(): array
    {
        return [
            'is_active' => 'boolean',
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
