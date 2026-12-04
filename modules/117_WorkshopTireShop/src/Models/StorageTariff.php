<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;

/**
 * Storage fee of the tire hotel by season. Rows without a company are the global reference tariffs (read only); a company keeps its own.
 *
 * @property string $code
 * @property SeasonType $season
 * @property string $fee_amount
 * @property string $currency
 * @property int $per_months
 * @property string $vat_rate_key
 * @property bool $is_active
 */
final class StorageTariff extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'wts_storage_tariffs';

    protected function casts(): array
    {
        return [
            'season' => SeasonType::class,
            'fee_amount' => 'decimal:2',
            'per_months' => 'integer',
            'is_active' => 'boolean',
        ];
    }
}
