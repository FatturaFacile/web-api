<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\SupplierCatalog\Domain\Enums\PreferentialStatus;

/**
 * Origin of the articles of a supplier: the country, the preferential status and the duty rates the landed cost comparison
 * uses. A row with an item id describes one article, a row without it is the default of the supplier.
 *
 * @property string $supplier_id
 * @property string|null $item_id
 * @property string $origin_country
 * @property PreferentialStatus $preferential_status
 * @property string|null $agreement_code
 * @property string|null $hs_code
 * @property float $duty_rate_percent
 * @property float|null $preferential_duty_rate_percent
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_until
 * @property string|null $notes
 */
final class SupplierOriginStatus extends BaseEnterpriseModel
{
    protected $table = 'supplier_origin_statuses';

    protected function casts(): array
    {
        return [
            'preferential_status' => PreferentialStatus::class,
            'duty_rate_percent' => 'float',
            'preferential_duty_rate_percent' => 'float',
            'valid_from' => 'date',
            'valid_until' => 'date',
        ];
    }
}
