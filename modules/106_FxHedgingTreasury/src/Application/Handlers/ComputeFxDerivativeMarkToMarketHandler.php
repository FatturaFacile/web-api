<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Commands\ComputeFxDerivativeMarkToMarketCommand;
use Modules\FxHedgingTreasury\Application\Services\HedgingLedgerPoster;
use Modules\FxHedgingTreasury\Application\Services\MarketRateService;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Compliance\DerivativeAccountingContext;
use Modules\FxHedgingTreasury\Domain\Compliance\ProposedEntryLine;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\EntryEvent;
use Modules\FxHedgingTreasury\Domain\Enums\EntryStatus;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\Services\DerivativeTerms;
use Modules\FxHedgingTreasury\Domain\Services\ForwardPricer;
use Modules\FxHedgingTreasury\Domain\Services\HedgeEffectivenessCalculator;
use Modules\FxHedgingTreasury\Domain\Services\MarketSnapshot;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\FxContractRepository;
use Modules\FxHedgingTreasury\Models\AccountingEntry;
use Modules\FxHedgingTreasury\Models\FxHedgingDerivativeContract;
use Modules\FxHedgingTreasury\Models\Valuation;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * FX mark-to-market: the remaining notional of the contract is valued with the forward of the maturity (BCE / BNS points, or the interest-rate-parity
 * fallback at hierarchy level 3) discounted at the money market rate of the sell currency. The carrying amount follows the standard of the company
 * jurisdiction (OIC 32 at fair value; Art. 960b CO may carry a speculative derivative without observable market at no more than zero). The cumulative
 * effective / ineffective split goes to the contract; the entry books the change since the previous valuation.
 */
final readonly class ComputeFxDerivativeMarkToMarketHandler
{
    public function __construct(
        private FxContractRepository $contracts,
        private MarketRateService $rates,
        private ForwardPricer $pricer,
        private HedgeEffectivenessCalculator $effectiveness,
        private ComplianceStrategyResolver $strategies,
        private HedgingLedgerPoster $poster,
    ) {}

    /**
     * @return array{contract: FxHedgingDerivativeContract, valuation: Valuation, entry: AccountingEntry|null, effectiveness: array{offset_ratio: string|null, within_corridor: bool|null}}
     *
     * @throws FxHedgingException contract_not_valuable, contract_fully_settled, rate_unavailable, account_mapping_missing
     */
    public function handle(ComputeFxDerivativeMarkToMarketCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $contract = $this->contracts->find($command->contractId, lock: true);

            if (! in_array($contract->status, [ContractStatus::Active, ContractStatus::PartiallyAllocated], true)) {
                throw FxHedgingException::because('contract_not_valuable', ['status' => $contract->status->value]);
            }

            $remaining = Dec::sub((string) $contract->notional_amount, (string) $contract->settled_notional);

            if (! Dec::isPositive($remaining)) {
                throw FxHedgingException::because('contract_fully_settled');
            }

            $date = $command->valuationDate->startOfDay();
            $market = $this->rates->forward($contract->buy_currency, $contract->sell_currency, $date, $contract->maturity_date->toImmutable());
            $snapshot = new MarketSnapshot($market['spot'], $market['forward'], $this->rates->rate($contract->sell_currency), $this->rates->toReporting($contract->sell_currency, $date), $market['observable']);

            $terms = new DerivativeTerms(
                $contract->instrument_type, $contract->buy_currency, $contract->sell_currency, $remaining, (string) $contract->forward_strike_rate,
                $contract->spot_rate_at_inception === null ? null : (string) $contract->spot_rate_at_inception, (string) $contract->swap_points,
                $contract->option_cap_rate === null ? null : (string) $contract->option_cap_rate, $contract->option_floor_rate === null ? null : (string) $contract->option_floor_rate,
                $contract->value_date->toImmutable(), $contract->maturity_date->toImmutable(),
            );

            $valuation = $this->pricer->value($terms, $snapshot, $date);
            $strategy = $this->strategies->forJurisdiction($contract->jurisdiction);
            $carrying = $strategy->carryingAmount($contract->hedge_purpose, $valuation->fairValueReporting, $valuation->observable);
            $split = $this->effectiveness->split($contract->hedge_purpose, $carrying, $valuation->hypotheticalFairValueReporting);

            $context = new DerivativeAccountingContext(
                $contract->hedge_purpose,
                (string) $contract->carrying_amount,
                $carrying,
                Dec::money(Dec::sub($split['effective'], (string) $contract->effective_portion_mtm)),
                Dec::money(Dec::sub($split['ineffective'], (string) $contract->ineffective_portion_mtm)),
                $contract->contract_code.' '.$date->toDateString(),
            );
            $lines = $strategy->valuationEntries($context);

            // A valuation of the same day replaces the previous one (the date column is compared as a date, not as a string).
            $valuationAttributes = [
                'spot_rate' => $valuation->spotRate, 'forward_rate' => $valuation->forwardRate, 'discount_factor' => $valuation->discountFactor,
                'fair_value_sell_currency' => $valuation->fairValueSellCurrency, 'fair_value' => $valuation->fairValueReporting, 'carrying_amount' => $carrying,
                'hypothetical_fair_value' => $valuation->hypotheticalFairValueReporting, 'effective_portion' => $split['effective'], 'ineffective_portion' => $split['ineffective'],
                'offset_ratio' => $split['offset_ratio'], 'within_corridor' => $split['within_corridor'], 'market_observable' => $valuation->observable,
                'hierarchy_level' => $valuation->observable ? 'level_2' : 'level_3', 'reporting_currency' => $contract->reporting_currency,
            ];
            $row = Valuation::query()->where('contract_id', $contract->getKey())->whereDate('valuation_date', $date->toDateString())->first();

            if ($row === null) {
                $row = Valuation::query()->create(['contract_id' => $contract->getKey(), 'valuation_date' => $date->toDateString(), 'created_by' => $command->actorId] + $valuationAttributes);
            } else {
                $row->forceFill($valuationAttributes)->save();
            }

            $contract->forceFill([
                'mark_to_market_fair_value' => $valuation->fairValueReporting,
                'carrying_amount' => $carrying,
                'effective_portion_mtm' => $split['effective'],
                'ineffective_portion_mtm' => $split['ineffective'],
                'last_mtm_valuation_date' => $date->toDateString(),
            ])->save();

            $entry = null;

            if ($lines !== []) {
                $entry = AccountingEntry::query()->create([
                    'contract_id' => $contract->getKey(),
                    'valuation_id' => $row->getKey(),
                    'event_type' => EntryEvent::Valuation->value,
                    'entry_date' => $date->toDateString(),
                    'standard' => $strategy->standard(),
                    'jurisdiction' => $contract->jurisdiction,
                    'description' => $context->description,
                    'lines' => array_map(static fn (ProposedEntryLine $line): array => $line->toArray(), $lines),
                    'total_amount' => $this->total($lines),
                    'status' => EntryStatus::Proposed->value,
                    'created_by' => $command->actorId,
                ]);

                if ($command->postToLedger) {
                    $this->poster->postEntry($entry, $command->actorId);
                }
            }

            return [
                'contract' => $contract->refresh(),
                'valuation' => $row,
                'entry' => $entry,
                'effectiveness' => ['offset_ratio' => $split['offset_ratio'], 'within_corridor' => $split['within_corridor']],
            ];
        });
    }

    /**
     * @param  list<ProposedEntryLine>  $lines
     */
    private function total(array $lines): string
    {
        $total = '0';

        foreach ($lines as $line) {
            $total = Dec::add($total, $line->debit);
        }

        return Dec::money($total);
    }
}
