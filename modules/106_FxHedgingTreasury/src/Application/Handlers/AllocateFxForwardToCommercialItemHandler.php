<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Commands\AllocateFxForwardToCommercialItemCommand;
use Modules\FxHedgingTreasury\Domain\Enums\AllocationStatus;
use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\CommercialItemResolver;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\FxContractRepository;
use Modules\FxHedgingTreasury\Models\ContractAllocation;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Links a contract to a commercial item. A purchase side item (supplier invoice, purchase order) must be in the buy currency of the contract, a sale
 * side item (customer invoice, sales order) in its sell currency. The allocated amount may not exceed what is still open on the item (net of other
 * allocations) nor the free notional of the contract; the buy-currency equivalent of a sale side amount is the amount divided by the contract rate.
 */
final readonly class AllocateFxForwardToCommercialItemHandler
{
    private const string TOLERANCE = '0.01';

    public function __construct(
        private FxContractRepository $contracts,
        private CommercialItemResolver $items,
    ) {}

    /**
     * @throws FxHedgingException
     */
    public function handle(AllocateFxForwardToCommercialItemCommand $command): ContractAllocation
    {
        return DB::transaction(function () use ($command): ContractAllocation {
            $contract = $this->contracts->find($command->contractId, lock: true);

            if (! in_array($contract->status, [ContractStatus::Active, ContractStatus::PartiallyAllocated], true)) {
                throw FxHedgingException::because('contract_not_allocatable', ['status' => $contract->status->value]);
            }

            if ($contract->hedge_purpose === HedgePurpose::SpeculativeNonHedge) {
                throw FxHedgingException::because('speculative_cannot_be_allocated');
            }

            $amount = Dec::money($command->allocatedAmount);

            if (! Dec::isPositive($amount)) {
                throw FxHedgingException::because('allocation_amount_invalid');
            }

            $item = $this->items->resolve($command->itemType, $command->itemId);
            $payable = in_array($command->itemType, [CommercialItemType::SupplierInvoice, CommercialItemType::PurchaseOrder], true);
            $expected = $payable ? $contract->buy_currency : $contract->sell_currency;

            if ($item['currency'] !== $expected) {
                throw FxHedgingException::because('item_currency_mismatch', ['expected' => $expected, 'actual' => $item['currency']]);
            }

            $open = Dec::sub($item['outstanding'], $this->items->allocatedElsewhere($command->itemType, $command->itemId));

            if (Dec::cmp($amount, Dec::add($open, self::TOLERANCE)) > 0) {
                throw FxHedgingException::because('allocation_exceeds_item', ['open' => Dec::money($open)]);
            }

            $strike = (string) $contract->forward_strike_rate;
            $notional = Dec::money($payable ? $amount : Dec::div($amount, $strike));
            $free = Dec::sub((string) $contract->notional_amount, (string) $contract->allocated_notional);

            if (Dec::cmp($notional, Dec::add($free, self::TOLERANCE)) > 0) {
                throw FxHedgingException::because('allocation_exceeds_contract', ['free' => Dec::money($free)]);
            }

            $allocation = ContractAllocation::query()->create([
                'contract_id' => $contract->getKey(),
                'item_type' => $command->itemType->value,
                'item_id' => $command->itemId,
                'item_reference' => $item['reference'],
                'item_currency' => $item['currency'],
                'item_due_date' => $item['due_date'],
                'allocated_amount' => $amount,
                'allocated_notional' => $notional,
                'locked_rate' => $strike,
                'status' => AllocationStatus::Open->value,
                'created_by' => $command->actorId,
            ]);

            $contract->forceFill([
                'allocated_notional' => Dec::money(Dec::add((string) $contract->allocated_notional, $notional)),
                'status' => ContractStatus::PartiallyAllocated->value,
            ])->save();

            return $allocation;
        });
    }

    /**
     * Cancels an open allocation and frees its notional.
     *
     * @throws FxHedgingException allocation_not_open
     */
    public function cancel(string $allocationId): ContractAllocation
    {
        return DB::transaction(function () use ($allocationId): ContractAllocation {
            $allocation = $this->contracts->findAllocation($allocationId, lock: true);

            if ($allocation->status !== AllocationStatus::Open || Dec::isPositive((string) $allocation->settled_amount)) {
                throw FxHedgingException::because('allocation_not_open');
            }

            $contract = $this->contracts->find((string) $allocation->contract_id, lock: true);
            $allocation->forceFill(['status' => AllocationStatus::Cancelled->value])->save();

            $remainingAllocated = '0';

            foreach (ContractAllocation::query()->where('contract_id', $contract->getKey())->where('status', '<>', AllocationStatus::Cancelled->value)->get(['allocated_notional']) as $row) {
                $remainingAllocated = Dec::add($remainingAllocated, (string) $row->allocated_notional);
            }

            $contract->forceFill([
                'allocated_notional' => Dec::money($remainingAllocated),
                'status' => Dec::isPositive($remainingAllocated) || $contract->status === ContractStatus::Settled ? $contract->status->value : ContractStatus::Active->value,
            ])->save();

            return $allocation;
        });
    }
}
