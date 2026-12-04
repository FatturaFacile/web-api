<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Support\Carbon;

/**
 * ECB euro reference rate of a day: units of the currency for one euro.
 *
 * @property Carbon $rate_date
 * @property string $currency
 * @property string $rate_per_eur
 */
final class ExchangeRate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tax_engine_exchange_rates';

    protected function casts(): array
    {
        return ['rate_date' => 'date', 'rate_per_eur' => 'decimal:6'];
    }
}
