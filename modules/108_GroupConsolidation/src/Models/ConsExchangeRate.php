<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\GroupConsolidation\Domain\Enums\RateType;

/**
 * Exchange rate of the translation: closing, average, opening per currency, historical per entity.
 */
final class ConsExchangeRate extends BaseEnterpriseModel
{
    protected $table = 'cons_exchange_rates';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'rate_type' => RateType::class,
            'rate' => 'decimal:8',
            'rate_date' => 'date',
        ];
    }
}
