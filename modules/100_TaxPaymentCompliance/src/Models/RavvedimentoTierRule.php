<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Reduced sanction band of the ravvedimento operoso for one legal regime. Global rows.
 */
final class RavvedimentoTierRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tpc_ravvedimento_tiers';

    protected function casts(): array
    {
        return [
            'violation_from' => 'date',
            'violation_to' => 'date',
            'min_days' => 'integer',
            'max_days' => 'integer',
            'percent_per_day' => 'float',
            'fixed_percent' => 'float',
            'base_sanction_percent' => 'float',
        ];
    }
}
