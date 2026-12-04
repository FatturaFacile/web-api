<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Persisted month of the three statements of a scenario (income statement, balance sheet, cash flow and debt service).
 *
 * @property string $scenario_id
 * @property int $month_index
 * @property CarbonInterface $period
 * @property array<string, float> $income
 * @property array<string, float> $balance
 * @property array<string, float> $cashflow
 * @property array<string, float> $debt
 * @property string $ending_cash
 * @property string $ebitda
 * @property string $net_income
 * @property string $balance_check
 * @property int $solver_iterations
 * @property CarbonInterface|null $calculated_at
 */
final class ProjectedStatementMonthly extends BaseEnterpriseModel
{
    protected $table = 'projected_statements_monthly';

    protected function casts(): array
    {
        return [
            'month_index' => 'integer', 'period' => 'date', 'income' => 'array', 'balance' => 'array', 'cashflow' => 'array', 'debt' => 'array',
            'ending_cash' => 'decimal:2', 'ebitda' => 'decimal:2', 'net_income' => 'decimal:2', 'balance_check' => 'decimal:2',
            'solver_iterations' => 'integer', 'calculated_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<FinancialScenario, $this> */
    public function scenario(): BelongsTo
    {
        return $this->belongsTo(FinancialScenario::class, 'scenario_id');
    }
}
