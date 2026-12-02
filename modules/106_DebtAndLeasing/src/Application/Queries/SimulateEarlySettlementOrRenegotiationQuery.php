<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Queries;

use DateTimeImmutable;
use Modules\DebtAndLeasing\Application\Services\LoanScheduleService;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;

/**
 * What-if early payoff, SARON/EURIBOR rate shift or renegotiation. Nothing is written: the stored schedule stays as it is
 * until the simulation is confirmed through the settlement or renegotiation command.
 */
final readonly class SimulateEarlySettlementOrRenegotiationQuery
{
    public function __construct(private LoanScheduleService $schedules, private FinancialActuarialEngine $engine) {}

    /**
     * @param  array{target_date?: string|null, penalty_percent?: string|null, new_rate_percent?: string|null, rate_shift_bps?: string|null, new_remaining_installments?: int|null, renegotiation_cost?: string|null}  $input
     * @return array<string, mixed>
     */
    public function __invoke(FinancialLoanOrMortgage $loan, array $input): array
    {
        $schedule = $this->schedules->currentSchedule($loan);
        if ($schedule === []) {
            throw DebtLeasingException::because('schedule_missing');
        }

        $target = new DateTimeImmutable($input['target_date'] ?? now()->toDateString());
        $penalty = (string) ($input['penalty_percent'] ?? $loan->early_settlement_penalty_percent);
        $currentRate = $this->rateAt($schedule, $target);
        $payoff = $this->engine->earlyPayoff($schedule, $target, $penalty, $currentRate, $loan->day_count_convention);

        $result = [
            'loan_id' => (string) $loan->id,
            'currency' => $loan->currency,
            'current_rate_percent' => $currentRate,
            'early_settlement' => $payoff + ['penalty_percent' => $this->engine->round($penalty, 4)],
            'renegotiation' => null,
        ];

        $newRate = $input['new_rate_percent'] ?? null;
        if ($newRate === null && ($input['rate_shift_bps'] ?? null) !== null) {
            $newRate = $this->engine->round(bcadd($currentRate, bcdiv((string) $input['rate_shift_bps'], '100', 8), 8), FinancialActuarialEngine::RATE_SCALE);
        }
        if ($newRate !== null) {
            if (bccomp($payoff['residual_principal'], '0', 2) <= 0) {
                throw DebtLeasingException::because('nothing_to_renegotiate');
            }
            $cost = $this->engine->round((string) ($input['renegotiation_cost'] ?? '0'));
            $comparison = $this->engine->renegotiate($schedule, $target, (string) $newRate, $input['new_remaining_installments'] ?? null, $this->schedules->templateSpec($loan), $cost);
            $saving = bcsub($comparison['current']['next_installment'], $comparison['renegotiated']['next_installment'], 2);
            $comparison['new_rate_percent'] = $this->engine->round((string) $newRate, FinancialActuarialEngine::RATE_SCALE);
            $comparison['renegotiation_cost'] = $cost;
            $comparison['break_even_installments'] = bccomp($saving, '0', 2) > 0 && bccomp($cost, '0', 2) > 0
                ? (int) ceil((float) bcdiv($cost, $saving, 4))
                : null;
            $result['renegotiation'] = $comparison;
        }

        return $result;
    }

    /**
     * The annual rate applied at a date: the rate of the first installment still ahead (else the last one).
     *
     * @param  list<array<string, mixed>>  $schedule
     */
    private function rateAt(array $schedule, DateTimeImmutable $target): string
    {
        $date = $target->format('Y-m-d');
        foreach ($schedule as $row) {
            if ((string) $row['due_date'] > $date) {
                return (string) $row['applied_annual_rate_percent'];
            }
        }

        return (string) $schedule[array_key_last($schedule)]['applied_annual_rate_percent'];
    }
}
