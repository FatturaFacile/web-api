<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Stamp duty rule of a country and instrument. Rows without a tenant are the global defaults (read-only); a company row of the same country and
 * instrument overrides them.
 *
 * @property string $country
 * @property string $effect_type
 * @property string $rate_per_mille
 * @property string $rounding_unit
 * @property string $min_amount
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_to
 * @property bool $is_active
 * @property string|null $legal_reference
 */
final class StampRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'portfolio_stamp_rules';

    protected function casts(): array
    {
        return [
            'rate_per_mille' => 'decimal:3',
            'rounding_unit' => 'decimal:2',
            'min_amount' => 'decimal:2',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'is_active' => 'boolean',
        ];
    }

    public function isValidOn(string $date): bool
    {
        return $this->is_active
            && ($this->valid_from === null || $this->valid_from->toDateString() <= $date)
            && ($this->valid_to === null || $this->valid_to->toDateString() >= $date);
    }
}
