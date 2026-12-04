<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A point of the rating history of a supplier.
 *
 * @property string $supplier_id
 * @property string $score
 * @property string $tier
 * @property string|null $otif_score
 * @property string|null $quality_score
 * @property string|null $price_score
 * @property string|null $compliance_score
 * @property string $trigger
 * @property Carbon $calculated_at
 */
final class RatingSnapshot extends BaseEnterpriseModel
{
    protected $table = 'supplier_rating_snapshots';

    protected function casts(): array
    {
        return [
            'calculated_at' => 'datetime',
            'score' => 'decimal:2',
            'otif_score' => 'decimal:2',
            'quality_score' => 'decimal:2',
            'price_score' => 'decimal:2',
            'compliance_score' => 'decimal:2',
            'weights' => 'array',
            'sample' => 'array',
        ];
    }
}
