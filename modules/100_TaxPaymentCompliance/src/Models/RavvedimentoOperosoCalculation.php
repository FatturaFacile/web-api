<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Persisted ravvedimento operoso calculation: reduced sanction and day by day interest of one late tax payment.
 *
 * @property CarbonInterface|null $original_due_date
 * @property CarbonInterface|null $planned_late_payment_date
 */
final class RavvedimentoOperosoCalculation extends BaseEnterpriseModel
{
    protected $table = 'tpc_ravvedimento_calculations';

    protected function casts(): array
    {
        return [
            'original_tax_amount' => 'decimal:2',
            'original_due_date' => 'date',
            'planned_late_payment_date' => 'date',
            'delay_days_count' => 'integer',
            'reduced_penalty_percentage' => 'float',
            'calculated_penalty_amount' => 'decimal:2',
            'interest_breakdown_by_year' => 'array',
            'calculated_interest_amount' => 'decimal:2',
            'interest_added_to_tax' => 'boolean',
        ];
    }
}
