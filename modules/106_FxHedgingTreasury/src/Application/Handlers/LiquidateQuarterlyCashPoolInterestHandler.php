<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Commands\LiquidateQuarterlyCashPoolInterestCommand;
use Modules\FxHedgingTreasury\Application\Services\CashPoolService;
use Modules\FxHedgingTreasury\Application\Services\HedgingLedgerPoster;
use Modules\FxHedgingTreasury\Application\Services\SafeHarbourService;
use Modules\FxHedgingTreasury\Application\Services\ScalarStatementService;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Compliance\SafeHarbourVerdict;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Enums\LiquidationStatus;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourEnforcement;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\CashPoolRepository;
use Modules\FxHedgingTreasury\Models\CashPoolLiquidation;
use Modules\FxHedgingTreasury\Models\CashPoolLiquidationLine;
use Modules\FxHedgingTreasury\Models\GroupCashPoolParticipant;
use Modules\FxHedgingTreasury\Models\GroupCashPoolStructure;
use Modules\FxHedgingTreasury\Models\IntercompanyScalarLedger;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Quarterly liquidation. Per participant the Hamburg statement of the quarter gives the credit and debit numbers and the interest; the net interest is a credit
 * note (the pool owes the participant) or a debit note (the participant owes the pool). Interest paid across the border bears the withholding tax of the payer
 * jurisdiction (Italy: 26% to non-residents, nil for associated companies under the EU directive / EU-CH agreement; Switzerland: none on arm's length interest).
 * Every rate is validated against the ESTV safe harbour on the average principal of the quarter: a breach is a warning with the withholding tax at risk (35% on
 * the hidden distribution) in the note and the audit trail, or refuses the liquidation (422) when the enforcement is "block". The posted liquidation capitalises
 * the interest on the intercompany current account from the first day of the next quarter and books the entry in the general ledger.
 */
final readonly class LiquidateQuarterlyCashPoolInterestHandler
{
    public function __construct(
        private CashPoolRepository $pools,
        private ScalarStatementService $statements,
        private SafeHarbourService $safeHarbour,
        private CashPoolService $poolService,
        private ComplianceStrategyResolver $strategies,
        private HedgingLedgerPoster $poster,
    ) {}

    /**
     * @return array<string, mixed>
     *
     * @throws FxHedgingException
     */
    public function handle(LiquidateQuarterlyCashPoolInterestCommand $command): array
    {
        if ($command->quarter < 1 || $command->quarter > 4) {
            throw FxHedgingException::because('quarter_invalid');
        }

        $pool = $this->pools->find($command->poolId);
        $start = CarbonImmutable::create($command->year, ($command->quarter - 1) * 3 + 1, 1)->startOfDay();
        $end = $start->addMonthsNoOverflow(3)->subDay();
        $days = (int) $start->diffInDays($end) + 1;

        if (! $command->simulate && CashPoolLiquidation::query()->where('pool_id', $pool->getKey())->where('fiscal_year', $command->year)->where('quarter', $command->quarter)->where('status', LiquidationStatus::Posted->value)->exists()) {
            throw FxHedgingException::because('liquidation_already_posted', [], 409);
        }

        if (! $command->simulate && $this->pools->hasMovementAfter((string) $pool->getKey(), $end->toDateString())) {
            throw FxHedgingException::because('liquidation_before_last_movement');
        }

        $participants = $this->pools->participants((string) $pool->getKey());
        $holdingJurisdiction = $this->safeHarbour->companyJurisdiction((string) $pool->group_holding_company_id);
        $lines = [];
        $breaches = [];
        $creditTotal = '0';
        $debitTotal = '0';
        $sequence = 0;

        foreach ($participants as $participant) {
            $statement = $this->statements->statement($pool, $participant, $start, $end);

            if (Dec::isZero($statement['creditor_numbers']) && Dec::isZero($statement['debtor_numbers'])) {
                continue;
            }

            $sequence++;
            $net = $statement['net_interest'];
            $verdicts = $this->verdicts($pool, $participant, $statement, $days, $end);
            $withholding = $this->withholding($participant, $holdingJurisdiction, $net);
            $status = $this->poolService->worst(array_values(array_map(static fn (SafeHarbourVerdict $v): string => $v->status->value, $verdicts)));

            foreach ($verdicts as $leg => $verdict) {
                if ($verdict->status === SafeHarbourStatus::Breach) {
                    $breaches[] = ['participant_id' => (string) $participant->getKey(), 'leg' => $leg, 'verdict' => $verdict];
                }
            }

            $creditTotal = Dec::add($creditTotal, $statement['credit_interest']);
            $debitTotal = Dec::add($debitTotal, $statement['debit_interest']);

            $lines[] = [
                'participant_id' => (string) $participant->getKey(),
                'participant' => $participant,
                'statement' => $statement,
                'note_type' => Dec::isNegative($net) ? 'debit_note' : 'credit_note',
                'note_number' => sprintf('ICN-%s-%dQ%d-%02d', $pool->pool_code, $command->year, $command->quarter, $sequence),
                'withholding' => $withholding,
                'safe_harbour_status' => $status,
                'safe_harbour_detail' => array_map(static fn (SafeHarbourVerdict $v): array => $v->toArray(), $verdicts),
            ];
        }

        if ($lines === []) {
            throw FxHedgingException::because('liquidation_nothing_to_settle');
        }

        $block = $command->blockOnBreach ?? ($pool->safe_harbour_enforcement === SafeHarbourEnforcement::Block);

        if (! $command->simulate) {
            foreach ($breaches as $breach) {
                $this->safeHarbour->record('cash_pool_participant', $breach['participant_id'], $breach['verdict'], $block, ['pool_id' => (string) $pool->getKey(), 'leg' => $breach['leg'], 'event' => 'quarterly_liquidation', 'period' => $start->toDateString().'/'.$end->toDateString()], $command->actorId);
            }

            if ($block && $breaches !== []) {
                throw FxHedgingException::because('safe_harbour_breach_blocked', ['participants' => count(array_unique(array_column($breaches, 'participant_id')))]);
            }
        }

        $liquidationId = null;
        $journalId = null;

        if (! $command->simulate) {
            [$liquidationId, $journalId] = DB::transaction(fn (): array => $this->persist($pool, $command, $start, $end, $lines, $creditTotal, $debitTotal, count($breaches)));
        }

        return [
            'liquidation_id' => $liquidationId,
            'journal_entry_id' => $journalId,
            'pool_id' => (string) $pool->getKey(),
            'year' => $command->year,
            'quarter' => $command->quarter,
            'period_start' => $start->toDateString(),
            'period_end' => $end->toDateString(),
            'simulated' => $command->simulate,
            'status' => $command->simulate ? LiquidationStatus::Simulated->value : LiquidationStatus::Posted->value,
            'currency' => $pool->currency,
            'lines' => array_map(static fn (array $line): array => [
                'participant_id' => $line['participant_id'],
                'note_type' => $line['note_type'],
                'note_number' => $line['note_number'],
                'creditor_numbers' => $line['statement']['creditor_numbers'],
                'debtor_numbers' => $line['statement']['debtor_numbers'],
                'credit_rate' => $line['statement']['credit_rate'],
                'debit_rate' => $line['statement']['debit_rate'],
                'credit_interest' => $line['statement']['credit_interest'],
                'debit_interest' => $line['statement']['debit_interest'],
                'net_interest' => $line['statement']['net_interest'],
                'intervals' => $line['statement']['intervals'],
                'withholding_tax' => $line['withholding'],
                'safe_harbour_status' => $line['safe_harbour_status'],
                'safe_harbour' => $line['safe_harbour_detail'],
            ], $lines),
            'totals' => ['credit_interest' => Dec::money($creditTotal), 'debit_interest' => Dec::money($debitTotal), 'net_interest' => Dec::money(Dec::sub($creditTotal, $debitTotal))],
            'safe_harbour_breaches' => count($breaches),
        ];
    }

    /**
     * Safe harbour verdict of each leg that carried a balance in the quarter, on its average principal.
     *
     * @param  array<string, mixed>  $statement
     * @return array<string, SafeHarbourVerdict>
     */
    private function verdicts(GroupCashPoolStructure $pool, GroupCashPoolParticipant $participant, array $statement, int $days, CarbonImmutable $end): array
    {
        $fraction = Dec::div((string) $days, '365');
        $verdicts = [];

        foreach ([['lending', (string) $statement['creditor_numbers'], 1], ['borrowing', (string) $statement['debtor_numbers'], -1]] as [$leg, $numbers, $sign]) {
            if (Dec::isZero($numbers)) {
                continue;
            }

            $average = Dec::div(Dec::mul($numbers, '100'), (string) $days);
            $check = $this->safeHarbour->checkLeg($pool, $participant, $sign > 0 ? $average : Dec::neg($average), $fraction, $end);

            if ($check !== null) {
                $verdicts[$leg] = $check['verdict'];
            }
        }

        return $verdicts;
    }

    /**
     * Withholding on the net interest: the payer is the pool (holding) for a credit note and the participant for a debit note.
     *
     * @return array{rate_percent: string, amount: string, basis_code: string}
     */
    private function withholding(GroupCashPoolParticipant $participant, string $holdingJurisdiction, string $net): array
    {
        $gross = Dec::abs($net);
        $participantJurisdiction = strtoupper((string) $participant->jurisdiction);
        $creditNote = ! Dec::isNegative($net);
        $payer = $creditNote ? $holdingJurisdiction : $participantJurisdiction;
        $payee = $creditNote ? $participantJurisdiction : $holdingJurisdiction;

        if (Dec::isZero($gross) || ! $this->strategies->supports($payer)) {
            return ['rate_percent' => '0.00', 'amount' => '0.00', 'basis_code' => 'no_withholding'];
        }

        return $this->strategies->forJurisdiction($payer)->withholdingOnIntercompanyInterest($gross, $payee, true)->toArray();
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @return array{0: string, 1: string}
     */
    private function persist(GroupCashPoolStructure $pool, LiquidateQuarterlyCashPoolInterestCommand $command, CarbonImmutable $start, CarbonImmutable $end, array $lines, string $credit, string $debit, int $breaches): array
    {
        $roles = [HedgingAccountRole::InterestExpenseIntercompany, HedgingAccountRole::InterestIncomeIntercompany];
        $needsPayable = false;
        $needsReceivable = false;

        foreach ($lines as $line) {
            if (Dec::isPositive($line['withholding']['amount'])) {
                if (Dec::isNegative($line['statement']['net_interest'])) {
                    $needsReceivable = true;
                } else {
                    $needsPayable = true;
                }
            }

            if ($line['participant']->intercompany_current_account_id === null) {
                throw FxHedgingException::because('intercompany_account_missing', ['participant' => (string) $line['participant_id']]);
            }
        }

        $accounts = $this->poster->accountsFor([...$roles, ...($needsPayable ? [HedgingAccountRole::WithholdingTaxPayable] : []), ...($needsReceivable ? [HedgingAccountRole::WithholdingTaxReceivable] : [])]);

        $liquidation = CashPoolLiquidation::query()->create([
            'pool_id' => $pool->getKey(), 'fiscal_year' => $command->year, 'quarter' => $command->quarter, 'period_start' => $start->toDateString(), 'period_end' => $end->toDateString(),
            'status' => LiquidationStatus::Posted->value, 'total_credit_interest' => Dec::money($credit), 'total_debit_interest' => Dec::money($debit),
            'safe_harbour_breaches' => $breaches, 'created_by' => $command->actorId,
        ]);

        $entryLines = [];
        $label = sprintf('%s %dQ%d', $pool->pool_code, $command->year, $command->quarter);
        $capitalisationDate = $end->addDay()->toDateString();

        foreach ($lines as $line) {
            $statement = $line['statement'];
            $net = $statement['net_interest'];
            $tax = $line['withholding']['amount'];
            $icAccount = (string) $line['participant']->intercompany_current_account_id;

            CashPoolLiquidationLine::query()->create([
                'liquidation_id' => $liquidation->getKey(), 'participant_id' => $line['participant_id'], 'creditor_numbers' => $statement['creditor_numbers'], 'debtor_numbers' => $statement['debtor_numbers'],
                'credit_rate' => $statement['credit_rate'], 'debit_rate' => $statement['debit_rate'], 'credit_interest' => $statement['credit_interest'], 'debit_interest' => $statement['debit_interest'],
                'net_interest' => $net, 'withholding_tax_amount' => $tax, 'note_type' => $line['note_type'], 'note_number' => $line['note_number'],
                'safe_harbour_status' => $line['safe_harbour_status'], 'safe_harbour_detail' => $line['safe_harbour_detail'], 'created_by' => $command->actorId,
            ]);

            if (Dec::isZero($net)) {
                continue;
            }

            $description = $label.' '.$line['note_number'];
            $amount = Dec::abs($net);

            if (Dec::isNegative($net)) {
                // The participant owes the pool: interest income of the pool, less the tax the participant withheld.
                $entryLines[] = ['account_id' => $icAccount, 'debit' => Dec::money(Dec::sub($amount, $tax)), 'credit' => '0.00', 'description' => $description];

                if (Dec::isPositive($tax)) {
                    $entryLines[] = ['account_id' => $accounts[HedgingAccountRole::WithholdingTaxReceivable->value], 'debit' => $tax, 'credit' => '0.00', 'description' => $description];
                }

                $entryLines[] = ['account_id' => $accounts[HedgingAccountRole::InterestIncomeIntercompany->value], 'debit' => '0.00', 'credit' => Dec::money($amount), 'description' => $description];
            } else {
                // The pool owes the participant: interest expense of the pool, the tax withheld is a payable to the tax authority.
                $entryLines[] = ['account_id' => $accounts[HedgingAccountRole::InterestExpenseIntercompany->value], 'debit' => Dec::money($amount), 'credit' => '0.00', 'description' => $description];
                $entryLines[] = ['account_id' => $icAccount, 'debit' => '0.00', 'credit' => Dec::money(Dec::sub($amount, $tax)), 'description' => $description];

                if (Dec::isPositive($tax)) {
                    $entryLines[] = ['account_id' => $accounts[HedgingAccountRole::WithholdingTaxPayable->value], 'debit' => '0.00', 'credit' => $tax, 'description' => $description];
                }
            }

            // The net interest is capitalised on the intercompany current account from the first day of the next quarter.
            $closing = $this->pools->intercompanyBalance($line['participant_id'], $capitalisationDate);
            $netToAccount = Dec::money(Dec::sub($net, Dec::isNegative($net) ? Dec::neg($tax) : $tax));

            IntercompanyScalarLedger::query()->create([
                'pool_id' => $pool->getKey(), 'participant_id' => $line['participant_id'], 'value_date' => $capitalisationDate, 'movement_amount' => $netToAccount,
                'balance_after' => Dec::money(Dec::add($closing, $netToAccount)), 'entry_type' => 'liquidation', 'created_by' => $command->actorId,
            ]);
        }

        $journal = $this->poster->postLines($end->toDateString(), 'fx_cash_pool_liquidation', (string) $liquidation->getKey(), 'Cash pool interest '.$label, $entryLines, $command->actorId);
        $liquidation->forceFill(['journal_entry_id' => (string) $journal->getKey(), 'posted_at' => CarbonImmutable::now()])->save();

        return [(string) $liquidation->getKey(), (string) $journal->getKey()];
    }
}
