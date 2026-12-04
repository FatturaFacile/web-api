<?php

declare(strict_types=1);

namespace Modules\Payroll\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\SoftDeletes;
use Modules\HumanResources\Models\Employee;

/**
 * The annual Art. 165 TUIR statement of a new frontier worker, frozen with the exchange rate it was calculated with.
 */
final class PayrollFrontierTaxStatement extends PayrollRecord
{
    use SoftDeletes;

    protected $table = 'payroll_frontier_tax_statements';

    protected function casts(): array
    {
        return [
            'year' => 'integer',
            'exchange_rate' => 'decimal:6',
            'gross_eur' => 'decimal:2',
            'taxable_base_eur' => 'decimal:2',
            'swiss_tax_paid_eur' => 'decimal:2',
            'credit_art165_eur' => 'decimal:2',
            'residual_irpef_eur' => 'decimal:2',
            'figures' => 'array',
            'generated_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
