<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\FxHedgingTreasury\Domain\Enums\RateSource;

/**
 * FX spot and forward point of a currency pair (ECB / SNB feed or manual override). A row without tenant is the global baseline.
 *
 * @property CarbonInterface $rate_date
 * @property string $base_currency
 * @property string $quote_currency
 * @property int $tenor_days
 * @property string $rate
 * @property string $swap_points
 * @property RateSource $source
 * @property bool $is_manual
 */
final class MarketRate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'fxh_market_rates';

    protected function casts(): array
    {
        return [
            'rate_date' => 'date',
            'tenor_days' => 'integer',
            'rate' => 'decimal:8',
            'swap_points' => 'decimal:8',
            'source' => RateSource::class,
            'is_manual' => 'boolean',
        ];
    }
}
