<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\FxHedgingTreasury\Application\Commands\ExecuteDailyCashPoolSweepAndInterestCalcCommand;
use Modules\FxHedgingTreasury\Application\Services\SafeHarbourService;
use Modules\FxHedgingTreasury\Domain\Enums\PoolStatus;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourEnforcement;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\FxHedgingTreasury\Domain\Enums\SweepStatus;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\Services\CashPoolSweepCalculator;
use Modules\FxHedgingTreasury\Domain\Services\HamburgScalarCalculator;
use Modules\FxHedgingTreasury\Domain\Services\RateRuleCalculator;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\CashPoolRepository;
use Modules\FxHedgingTreasury\Models\DailySweepJournalEntry;
use Modules\FxHedgingTreasury\Models\IntercompanyScalarLedger;
use Modules\Treasury\Currency\Domain\Support\Dec;
use Modules\Treasury\Models\BankAccount;

/**
 * Executes the daily sweep of a pool. The plan comes from the pooling technique; the intercompany current account of a participant moves with the transfer
 * (a participant that pays up becomes a creditor of the pool, one that is funded down a debtor; notional pooling records the virtual offset as the
 * position). Every participant rate is validated against the ESTV safe harbour: a breach is a warning and written to the audit trail, or with the "block"
 * enforcement of the pool refuses the execution (422) before anything moves. The daily interest accrual is the position x the rate of its direction / divisor.
 */
final readonly class ExecuteDailyCashPoolSweepAndInterestCalcHandler
{
    private const string DAY_FRACTION = '0.0027397260';

    public function __construct(
        private CashPoolRepository $pools,
        private CashPoolSweepCalculator $calculator,
        private HamburgScalarCalculator $scalar,
        private SafeHarbourService $safeHarbour,
    ) {}

    /**
     * @return array<string, mixed>
     *
     * @throws FxHedgingException
     */
    public function handle(ExecuteDailyCashPoolSweepAndInterestCalcCommand $command): array
    {
        $pool = $this->pools->find($command->poolId);
        $date = $command->sweepDate->startOfDay();

        if ($pool->status === PoolStatus::Closed || (! $command->simulate && $pool->status !== PoolStatus::Active)) {
            throw FxHedgingException::because('pool_not_active', ['status' => $pool->status->value]);
        }

        $participants = $this->pools->participants((string) $pool->getKey(), true);

        if ($participants->isEmpty()) {
            throw FxHedgingException::because('pool_without_participants');
        }

        $accounts = $this->pools->accounts([(string) $pool->header_master_account_id, ...$participants->pluck('subsidiary_bank_account_id')->map(static fn (mixed $v): string => (string) $v)->all()]);
        $planInput = [];

        foreach ($participants as $participant) {
            $account = $accounts[(string) $participant->subsidiary_bank_account_id] ?? throw FxHedgingException::because('bank_account_not_found', [], 404);

            if ($account['currency'] !== $pool->currency) {
                throw FxHedgingException::because('participant_currency_mismatch', ['expected' => $pool->currency, 'actual' => $account['currency']]);
            }

            $planInput[] = [
                'participant_id' => (string) $participant->getKey(), 'balance' => $account['balance'],
                'floor' => $participant->target_floor === null ? null : (string) $participant->target_floor,
                'ceiling' => $participant->target_ceiling === null ? null : (string) $participant->target_ceiling,
            ];
        }

        $plan = $this->calculator->plan($pool->pooling_type, (string) $pool->target_balance_amount, $planInput);
        $divisor = $this->scalar->divisor($pool->day_count_convention);
        $lendingRate = RateRuleCalculator::effective($pool->intercompany_lending_rate_rule);
        $borrowingRate = RateRuleCalculator::effective($pool->intercompany_borrowing_rate_rule);
        $byId = $participants->keyBy(static fn ($p): string => (string) $p->getKey());
        $rows = [];
        $breaches = [];

        foreach ($plan['transfers'] as $transfer) {
            $participant = $byId[$transfer['participant_id']];
            $last = $this->pools->intercompanyBalance($transfer['participant_id'], $date->toDateString());
            $after = $transfer['is_virtual'] ? $transfer['transfer_amount'] : Dec::add($last, $transfer['transfer_amount']);
            $movement = Dec::sub($after, $last);
            $leg = $this->safeHarbour->checkLeg($pool, $participant, $after, self::DAY_FRACTION, $date);
            $rate = Dec::isZero($after) ? null : (Dec::isPositive($after) ? $lendingRate : $borrowingRate);
            $status = $leg === null ? SafeHarbourStatus::NotApplicable : $leg['verdict']->status;

            if ($status === SafeHarbourStatus::Breach) {
                $breaches[] = ['participant_id' => $transfer['participant_id'], 'verdict' => $leg['verdict']];
            }

            $rows[] = $transfer + [
                'account_iban' => $accounts[(string) $participant->subsidiary_bank_account_id]['iban'] ?? null,
                'intercompany_balance_before' => Dec::money($last),
                'intercompany_movement' => Dec::money($movement),
                'intercompany_balance_after' => Dec::money($after),
                'applied_rate' => $rate,
                'daily_interest' => $rate === null ? '0.00' : Dec::money(Dec::div(Dec::mul($after, $rate), Dec::mul('100', $divisor))),
                'safe_harbour_status' => $status->value,
                'safe_harbour' => $leg === null ? null : $leg['verdict']->toArray(),
            ];
        }

        $block = $pool->safe_harbour_enforcement === SafeHarbourEnforcement::Block && $breaches !== [];

        if (! $command->simulate) {
            foreach ($breaches as $breach) {
                $this->safeHarbour->record('cash_pool_participant', $breach['participant_id'], $breach['verdict'], $block, ['pool_id' => (string) $pool->getKey(), 'event' => 'daily_sweep', 'sweep_date' => $date->toDateString()], $command->actorId);
            }

            if ($block) {
                throw FxHedgingException::because('safe_harbour_breach_blocked', ['participants' => count($breaches)]);
            }
        }

        $runId = null;

        if (! $command->simulate) {
            $runId = DB::transaction(function () use ($pool, $date, $rows, $plan, $command, $byId): string {
                $this->pools->find((string) $pool->getKey(), lock: true);

                if ($this->pools->sweepExecuted((string) $pool->getKey(), $date->toDateString())) {
                    throw FxHedgingException::because('sweep_already_executed', ['date' => $date->toDateString()], 409);
                }

                if ($this->pools->hasMovementAfter((string) $pool->getKey(), $date->toDateString())) {
                    throw FxHedgingException::because('sweep_date_before_last_movement');
                }

                $run = (string) Str::uuid7();

                foreach ($rows as $row) {
                    $sweep = DailySweepJournalEntry::query()->create([
                        'pool_id' => $pool->getKey(), 'participant_id' => $row['participant_id'], 'run_id' => $run, 'sweep_date' => $date->toDateString(),
                        'status' => SweepStatus::Executed->value, 'direction' => $row['direction'], 'is_virtual' => $row['is_virtual'],
                        'balance_before' => $row['balance_before'], 'transfer_amount' => $row['transfer_amount'], 'balance_after' => $row['balance_after'],
                        'applied_rate' => $row['applied_rate'], 'safe_harbour_status' => $row['safe_harbour_status'], 'created_by' => $command->actorId,
                    ]);

                    if (! Dec::isZero($row['intercompany_movement'])) {
                        IntercompanyScalarLedger::query()->create([
                            'pool_id' => $pool->getKey(), 'participant_id' => $row['participant_id'], 'sweep_id' => $sweep->getKey(), 'value_date' => $date->toDateString(),
                            'movement_amount' => $row['intercompany_movement'], 'balance_after' => $row['intercompany_balance_after'], 'entry_type' => 'sweep', 'created_by' => $command->actorId,
                        ]);
                    }

                    if (! $row['is_virtual'] && ! Dec::isZero($row['transfer_amount'])) {
                        $this->moveBalance((string) $byId[$row['participant_id']]->subsidiary_bank_account_id, Dec::neg($row['transfer_amount']));
                    }
                }

                if ($pool->pooling_type->value !== 'notional_pooling' && ! Dec::isZero($plan['net_to_master'])) {
                    $this->moveBalance((string) $pool->header_master_account_id, $plan['net_to_master']);
                }

                return $run;
            });
        }

        $masterBefore = $accounts[(string) $pool->header_master_account_id]['balance'] ?? '0';
        $virtual = $pool->pooling_type->value === 'notional_pooling';

        return [
            'run_id' => $runId,
            'pool_id' => (string) $pool->getKey(),
            'sweep_date' => $date->toDateString(),
            'simulated' => $command->simulate,
            'status' => $command->simulate ? SweepStatus::Simulated->value : SweepStatus::Executed->value,
            'pooling_type' => $pool->pooling_type->value,
            'currency' => $pool->currency,
            'transfers' => $rows,
            'totals' => [
                'upstream_total' => $plan['upstream_total'], 'downstream_total' => $plan['downstream_total'], 'net_to_master' => $plan['net_to_master'],
                'master_balance_before' => Dec::money($masterBefore),
                'master_balance_after' => Dec::money($virtual ? $masterBefore : Dec::add($masterBefore, $plan['net_to_master'])),
                'daily_interest_net' => Dec::money(array_reduce($rows, static fn (string $carry, array $row): string => Dec::add($carry, $row['daily_interest']), '0')),
            ],
            'safe_harbour_breaches' => count($breaches),
        ];
    }

    private function moveBalance(string $accountId, string $delta): void
    {
        $account = BankAccount::query()->lockForUpdate()->find($accountId) ?? throw FxHedgingException::because('bank_account_not_found', [], 404);
        $account->forceFill([
            'current_balance' => Dec::money(Dec::add((string) $account->current_balance, $delta)),
            'available_balance' => Dec::money(Dec::add((string) $account->available_balance, $delta)),
        ])->save();
    }
}
