<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Commands\SettleFxForwardCommand;
use Modules\FxHedgingTreasury\Application\Services\HedgingLedgerPoster;
use Modules\FxHedgingTreasury\Application\Services\MarketRateService;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Compliance\ProposedEntryLine;
use Modules\FxHedgingTreasury\Domain\Compliance\SettlementAccountingContext;
use Modules\FxHedgingTreasury\Domain\Enums\AllocationStatus;
use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\EntryEvent;
use Modules\FxHedgingTreasury\Domain\Enums\EntryStatus;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\FxContractRepository;
use Modules\FxHedgingTreasury\Models\AccountingEntry;
use Modules\FxHedgingTreasury\Models\ContractAllocation;
use Modules\FxHedgingTreasury\Models\FxHedgingDerivativeContract;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Settlement of a share of a forward. Rates are sell currency per buy currency; K is the contract rate and S the spot of the settlement.
 *  - purchase side item (the company buys the currency, amount A in the buy currency): hedged cost A x K, unhedged cost A x S, result (S - K) x A in the
 *    sell currency (a gain when the spot is above the locked rate);
 *  - sale side item (the company sells the currency, amount A in the sell currency): hedged proceeds A / K, unhedged A / S, result in the buy currency.
 * The result is converted to the reporting currency at the spot of the day. The share of the contract settled is booked: the carrying amount of the share is
 * released against the cash, the difference is the realised result, and the hedge reserve of the share is recycled to the income statement.
 */
final readonly class SettleFxForwardHandler
{
    private const string TOLERANCE = '0.01';

    public function __construct(
        private FxContractRepository $contracts,
        private MarketRateService $rates,
        private ComplianceStrategyResolver $strategies,
        private HedgingLedgerPoster $poster,
    ) {}

    /**
     * @return array{contract: FxHedgingDerivativeContract, allocation: ContractAllocation|null, result: array<string, string>, entries: list<AccountingEntry>}
     *
     * @throws FxHedgingException
     */
    public function handle(SettleFxForwardCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $contract = $this->contracts->find($command->contractId, lock: true);

            if (! in_array($contract->status, [ContractStatus::Active, ContractStatus::PartiallyAllocated], true)) {
                throw FxHedgingException::because('contract_not_settleable', ['status' => $contract->status->value]);
            }

            $allocation = $command->allocationId === null ? null : $this->contracts->findAllocation($command->allocationId, lock: true);

            if ($allocation !== null && ((string) $allocation->contract_id !== (string) $contract->getKey() || $allocation->status !== AllocationStatus::Open)) {
                throw FxHedgingException::because('allocation_not_open');
            }

            $date = $command->settlementDate->startOfDay();
            $strike = (string) $contract->forward_strike_rate;
            $spot = $command->spotRate !== null ? Dec::norm($command->spotRate) : $this->rates->requireSpot($contract->buy_currency, $contract->sell_currency, $date);

            if (! Dec::isPositive($spot)) {
                throw FxHedgingException::because('rate_not_positive');
            }

            $payable = $allocation === null || in_array($allocation->item_type, [CommercialItemType::SupplierInvoice, CommercialItemType::PurchaseOrder], true);
            $remainingItem = $allocation === null ? null : Dec::sub((string) $allocation->allocated_amount, (string) $allocation->settled_amount);
            $amount = $command->amount !== null ? Dec::money($command->amount) : ($remainingItem ?? Dec::sub((string) $contract->notional_amount, (string) $contract->settled_notional));

            if (! Dec::isPositive($amount) || ($remainingItem !== null && Dec::cmp($amount, Dec::add($remainingItem, self::TOLERANCE)) > 0)) {
                throw FxHedgingException::because('settlement_amount_invalid');
            }

            if ($payable) {
                $notional = $amount;
                $hedged = Dec::mul($amount, $strike);
                $unhedged = Dec::mul($amount, $spot);
                $result = Dec::sub($unhedged, $hedged);
                $legCurrency = $contract->sell_currency;
            } else {
                $notional = Dec::money(Dec::div($amount, $strike));
                $hedged = Dec::div($amount, $strike);
                $unhedged = Dec::div($amount, $spot);
                $result = Dec::sub($hedged, $unhedged);
                $legCurrency = $contract->buy_currency;
            }

            $remainingNotional = Dec::sub((string) $contract->notional_amount, (string) $contract->settled_notional);

            if (Dec::cmp($notional, Dec::add($remainingNotional, self::TOLERANCE)) > 0) {
                throw FxHedgingException::because('settlement_exceeds_contract', ['remaining' => Dec::money($remainingNotional)]);
            }

            $rate = $this->rates->toReporting($legCurrency, $date);
            $resultReporting = Dec::money(Dec::mul($result, $rate));
            $hedgedReporting = Dec::money(Dec::mul($hedged, $rate));
            $unhedgedReporting = Dec::money(Dec::mul($unhedged, $rate));

            $share = Dec::cmp($notional, $remainingNotional) >= 0 ? '1' : Dec::div($notional, $remainingNotional);
            $strategy = $this->strategies->forJurisdiction($contract->jurisdiction);
            $context = new SettlementAccountingContext(
                $contract->hedge_purpose, $share, (string) $contract->carrying_amount, (string) $contract->effective_portion_mtm, $resultReporting,
                $contract->contract_code.' '.$date->toDateString(),
            );

            $entries = [];

            foreach ([[EntryEvent::Settlement, $strategy->settlementEntries($context)], [EntryEvent::Recycling, $strategy->recyclingEntries($context)]] as [$event, $lines]) {
                if ($lines === []) {
                    continue;
                }

                $entry = AccountingEntry::query()->create([
                    'contract_id' => $contract->getKey(),
                    'allocation_id' => $allocation?->getKey(),
                    'event_type' => $event->value,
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

                $entries[] = $entry;
            }

            $keep = Dec::sub('1', $share);
            $settledNotional = Dec::add((string) $contract->settled_notional, $notional);
            $fullySettled = Dec::cmp(Dec::add($settledNotional, self::TOLERANCE), (string) $contract->notional_amount) >= 0;

            $contract->forceFill([
                'settled_notional' => Dec::money($settledNotional),
                'mark_to_market_fair_value' => Dec::money(Dec::mul((string) $contract->mark_to_market_fair_value, $keep)),
                'carrying_amount' => Dec::money(Dec::mul((string) $contract->carrying_amount, $keep)),
                'effective_portion_mtm' => Dec::money(Dec::mul((string) $contract->effective_portion_mtm, $keep)),
                'ineffective_portion_mtm' => Dec::money(Dec::mul((string) $contract->ineffective_portion_mtm, $keep)),
                'status' => $fullySettled ? ContractStatus::Settled->value : $contract->status->value,
            ])->save();

            if ($allocation !== null) {
                $settledItem = Dec::add((string) $allocation->settled_amount, $amount);
                $closed = Dec::cmp(Dec::add($settledItem, self::TOLERANCE), (string) $allocation->allocated_amount) >= 0;

                $allocation->forceFill([
                    'settled_amount' => Dec::money($settledItem),
                    'settlement_date' => $date->toDateString(),
                    'settlement_spot_rate' => Dec::round($spot, 8),
                    'hedged_value_reporting' => Dec::money(Dec::add((string) ($allocation->hedged_value_reporting ?? 0), $hedgedReporting)),
                    'unhedged_value_reporting' => Dec::money(Dec::add((string) ($allocation->unhedged_value_reporting ?? 0), $unhedgedReporting)),
                    'realized_result' => Dec::money(Dec::add((string) ($allocation->realized_result ?? 0), $resultReporting)),
                    'status' => $closed ? AllocationStatus::Settled->value : AllocationStatus::Open->value,
                ])->save();
            }

            return [
                'contract' => $contract->refresh(),
                'allocation' => $allocation?->refresh(),
                'result' => [
                    'settlement_spot_rate' => Dec::round($spot, 8),
                    'locked_rate' => $strike,
                    'amount' => Dec::money($amount),
                    'settled_notional' => Dec::money($notional),
                    'hedged_value_reporting' => $hedgedReporting,
                    'unhedged_value_reporting' => $unhedgedReporting,
                    'realized_result_reporting' => $resultReporting,
                    'result_currency' => $legCurrency,
                ],
                'entries' => $entries,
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
