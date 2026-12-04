<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\WorkshopTireShop\Domain\Enums\BayType;

/**
 * Vertical attributes of a bay of the workshop module (workshop_bays stays the source of truth): bay type, capacity and planner colour.
 *
 * @property string $bay_id
 * @property BayType $bay_type
 * @property int $capacity
 * @property string|null $color
 * @property int $sort_order
 */
final class BayProfile extends BaseEnterpriseModel
{
    protected $table = 'wts_bay_profiles';

    protected function casts(): array
    {
        return [
            'bay_type' => BayType::class,
            'capacity' => 'integer',
            'sort_order' => 'integer',
        ];
    }
}
