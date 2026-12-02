<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Statutory installment dates and interest rates of a Swiss tax authority level (IFD, canton, ESTV, Verrechnungssteuer). Global rows.
 */
final class SwissAuthorityRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tpc_ch_authority_rules';

    protected function casts(): array
    {
        return [
            'tax_year_from' => 'integer',
            'tax_year_to' => 'integer',
            'installment_count' => 'integer',
            'due_dates' => 'array',
            'remunerative_rate' => 'float',
            'default_rate' => 'float',
            'grace_days' => 'integer',
            'day_basis' => 'integer',
            'profit_tax_rate' => 'float',
            'capital_tax_permille' => 'float',
        ];
    }
}
