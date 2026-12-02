<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Services\HamburgScalarCalculator;
use Modules\FxHedgingTreasury\Domain\Services\RateRuleCalculator;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\CashPoolRepository;
use Modules\FxHedgingTreasury\Models\GroupCashPoolParticipant;
use Modules\FxHedgingTreasury\Models\GroupCashPoolStructure;
use Modules\FxHedgingTreasury\Models\IntercompanyScalarLedger;

/**
 * Scalar statement (estratto conto scalare) of the intercompany current account of a participant by the Hamburg method: movements by value date, the
 * credit numbers (numeri creditori) and debit numbers (numeri debitori) of the period and the interest at the lending and the borrowing rate of the pool.
 */
final readonly class ScalarStatementService
{
    public function __construct(
        private HamburgScalarCalculator $calculator,
        private CashPoolRepository $pools,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function statement(GroupCashPoolStructure $pool, GroupCashPoolParticipant $participant, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $opening = $this->pools->intercompanyBalance((string) $participant->getKey(), $from->subDay()->toDateString());

        $entries = IntercompanyScalarLedger::query()
            ->where('participant_id', $participant->getKey())
            ->whereDate('value_date', '>=', $from->toDateString())->whereDate('value_date', '<=', $to->toDateString())
            ->orderBy('value_date')->orderBy('id')->get();

        $creditRate = RateRuleCalculator::effective($pool->intercompany_lending_rate_rule);
        $debitRate = RateRuleCalculator::effective($pool->intercompany_borrowing_rate_rule);

        $result = $this->calculator->statement(
            $entries->map(static fn (IntercompanyScalarLedger $entry): array => ['value_date' => $entry->value_date->toDateString(), 'balance_after' => (string) $entry->balance_after])->all(),
            $opening,
            $from,
            $to,
            $pool->day_count_convention,
            $creditRate,
            $debitRate,
        );

        return [
            'pool_id' => (string) $pool->getKey(),
            'participant_id' => (string) $participant->getKey(),
            'period_start' => $from->toDateString(),
            'period_end' => $to->toDateString(),
            'currency' => $pool->currency,
            'day_count_convention' => $pool->day_count_convention->value,
            'credit_rate' => $creditRate,
            'debit_rate' => $debitRate,
            'opening_balance' => $opening,
            'movements' => $entries->map(static fn (IntercompanyScalarLedger $entry): array => [
                'value_date' => $entry->value_date->toDateString(), 'movement_amount' => (string) $entry->movement_amount, 'balance_after' => (string) $entry->balance_after, 'entry_type' => $entry->entry_type,
            ])->all(),
        ] + $result;
    }
}
