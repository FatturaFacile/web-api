<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Support\Carbon;

/**
 * Historically versioned tariff of an environmental scheme (CONAI, SWICO, SENS, INOBAT, VetroSwiss). A document always uses the version valid on its date.
 * Rows without tenant are the global reference tariffs (read-only); a company overrides one by creating its own row for the same code and period.
 *
 * @property string $country_iso
 * @property string $scheme
 * @property string $tariff_code
 * @property string|null $material
 * @property string $basis
 * @property string|null $rate_per_ton
 * @property string|null $rate_per_kg
 * @property string|null $rate_per_unit
 * @property string $currency
 * @property Carbon $valid_from
 * @property Carbon|null $valid_to
 * @property string|null $label_key
 * @property string|null $custom_label
 */
final class PackagingTariff extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'packaging_tariffs';

    protected function casts(): array
    {
        return [
            'rate_per_ton' => 'decimal:4',
            'rate_per_kg' => 'decimal:6',
            'rate_per_unit' => 'decimal:4',
            'valid_from' => 'date',
            'valid_to' => 'date',
        ];
    }
}
