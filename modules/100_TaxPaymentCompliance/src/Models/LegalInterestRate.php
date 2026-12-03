<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Statutory legal interest rate (tasso di interesse legale) in force over a date range. Global rows.
 *
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_to
 */
final class LegalInterestRate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tpc_legal_interest_rates';

    protected function casts(): array
    {
        return [
            'valid_from' => 'date',
            'valid_to' => 'date',
            'annual_percent' => 'float',
        ];
    }
}
