<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Facades\DB;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;
use Modules\AiOrchestrator\Domain\Services\CostEstimator;
use Modules\AiOrchestrator\Models\AiInvocationTelemetry;

/**
 * Spend of the current calendar month of a company, summed from the telemetry (rows in another currency than the budget one are
 * converted, so a change of the budget currency in the middle of the month does not reset the meter).
 */
final readonly class BudgetGuard
{
    public function __construct(private CostEstimator $costs) {}

    public function monthStart(?CarbonInterface $at = null): CarbonInterface
    {
        return ($at ?? now())->copy()->startOfMonth();
    }

    public function monthSpend(string $tenantId, BudgetCurrency $currency, ?CarbonInterface $at = null): float
    {
        $rows = AiInvocationTelemetry::query()
            ->where('tenant_id', $tenantId)
            ->where('created_at', '>=', $this->monthStart($at))
            ->groupBy('currency')
            ->select('currency', DB::raw('SUM(estimated_cost) as total'))
            ->get();

        $spent = 0.0;

        foreach ($rows as $row) {
            $spent += $this->costs->convert((float) $row->getAttribute('total'), (string) $row->getAttribute('currency'), $currency->value);
        }

        return round($spent, 6);
    }

    public function isExceeded(string $tenantId, BudgetCurrency $currency, ?string $cap, ?CarbonInterface $at = null): bool
    {
        if ($cap === null || (float) $cap <= 0.0) {
            return false;
        }

        return $this->monthSpend($tenantId, $currency, $at) >= (float) $cap;
    }
}
