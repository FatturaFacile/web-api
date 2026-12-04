<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Modules\ReturnableTransportItems\Contracts\DepositVatRegimeResolver;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\DepositEntryType;
use Modules\ReturnableTransportItems\Domain\Enums\MovementType;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiDepositEntry;

/**
 * The deposit ledger. A deposit is charged when containers with a deposit leave for a customer, refunded (first in, first out) when
 * they come back and forfeited when they are declared lost; the forfeited deposit becomes part of the price of the sale and takes the
 * ordinary VAT rate. While the containers are expected back the deposit carries the VAT regime of the fiscal country of the company
 * (art. 15 DPR 633/72 nature N1 in Italy, art. 18 LIVA in Switzerland), supplied through the DepositVatRegimeResolver contract.
 */
final class DepositLedgerService
{
    public function __construct(
        private readonly DepositVatRegimeResolver $regimes,
        private readonly RtiNumbers $numbers,
    ) {}

    /**
     * Charges the deposit of the containers dispatched to customers.
     *
     * @param  list<RtiCustodyMovement>  $movements
     * @return list<RtiDepositEntry>
     */
    public function chargeDispatched(array $movements, ?string $userId): array
    {
        $entries = [];
        $regime = $this->regimes->forActiveCompany();

        foreach ($movements as $movement) {
            if ($movement->movement_type !== MovementType::OutboundToCustomer || $movement->counterparty_id === null) {
                continue;
            }

            $type = RtiContainerType::query()->find($movement->rti_container_type_id);

            if ($type === null || $type->deposit_amount <= 0.0) {
                continue;
            }

            $entries[] = $this->post(DepositEntryType::Charge, $movement, $type, $movement->quantity, $type->deposit_amount, $regime, null, $userId);
        }

        return $entries;
    }

    /**
     * Refunds the deposit of the containers that came back, oldest charge first.
     *
     * @param  list<RtiCustodyMovement>  $movements  return movements
     * @return list<RtiDepositEntry>
     */
    public function refundReturned(array $movements, ?string $userId): array
    {
        $entries = [];
        $regime = $this->regimes->forActiveCompany();

        foreach ($movements as $movement) {
            if ($movement->movement_type !== MovementType::ReturnFromCustomer) {
                continue;
            }

            foreach ($this->settle($movement, DepositEntryType::Refund, $regime, $userId) as $entry) {
                $entries[] = $entry;
            }
        }

        return $entries;
    }

    /**
     * Keeps the deposit of the containers declared lost: it is the consideration of a sale and carries the ordinary VAT rate.
     *
     * @param  list<RtiCustodyMovement>  $movements  buyout movements
     * @return list<RtiDepositEntry>
     */
    public function forfeitLost(array $movements, ?string $userId): array
    {
        $entries = [];
        $regime = $this->regimes->forActiveCompany();

        foreach ($movements as $movement) {
            if ($movement->movement_type !== MovementType::DeclaredLostBuyout) {
                continue;
            }

            foreach ($this->settle($movement, DepositEntryType::Forfeit, $regime, $userId) as $entry) {
                $entries[] = $entry;
            }
        }

        return $entries;
    }

    /**
     * The ordinary VAT rate of a sale of containers: the one of the regime of the company, the configured one by currency otherwise.
     */
    public function ordinaryRate(string $currency): float
    {
        $regime = $this->regimes->forActiveCompany();

        return $regime !== null ? $regime['taxable_vat_rate'] : (float) config('rti.tax_rate.'.strtoupper($currency), config('rti.tax_rate.default', 22.0));
    }

    /**
     * Deposits kept for the lost containers of a movement and not yet offset on an invoice.
     *
     * @return Collection<int, RtiDepositEntry>
     */
    public function unbilledForfeits(string $movementId): Collection
    {
        return RtiDepositEntry::query()
            ->where('entry_type', DepositEntryType::Forfeit->value)
            ->where('movement_id', $movementId)
            ->whereNull('billing_id')
            ->get();
    }

    /**
     * Frees the deposits offset on a cancelled billing.
     */
    public function release(string $billingId): void
    {
        RtiDepositEntry::query()->where('billing_id', $billingId)->update(['billing_id' => null]);
    }

    /**
     * @param  array<string, mixed>  $filters  counterparty_type, counterparty_id, entry_type, rti_container_type_id, from, to
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return RtiDepositEntry::query()
            ->with('type:id,code,name')
            ->when($filters['counterparty_type'] ?? null, fn ($query, $value) => $query->where('counterparty_type', $value))
            ->when($filters['counterparty_id'] ?? null, fn ($query, $value) => $query->where('counterparty_id', $value))
            ->when($filters['entry_type'] ?? null, fn ($query, $value) => $query->where('entry_type', $value))
            ->when($filters['rti_container_type_id'] ?? null, fn ($query, $value) => $query->where('rti_container_type_id', $value))
            ->when($filters['from'] ?? null, fn ($query, $value) => $query->whereDate('entry_date', '>=', $value))
            ->when($filters['to'] ?? null, fn ($query, $value) => $query->whereDate('entry_date', '<=', $value))
            ->orderByDesc('entry_date')
            ->orderByDesc('entry_number')
            ->paginate($perPage);
    }

    /**
     * Deposit position per counterparty, container type and currency: what was charged, refunded and forfeited, and what is still held.
     *
     * @param  array<string, mixed>  $filters  counterparty_type, counterparty_id
     * @return list<array<string, mixed>>
     */
    public function balances(array $filters = []): array
    {
        $entries = RtiDepositEntry::query()
            ->when($filters['counterparty_type'] ?? null, fn ($query, $value) => $query->where('counterparty_type', $value))
            ->when($filters['counterparty_id'] ?? null, fn ($query, $value) => $query->where('counterparty_id', $value))
            ->get();

        $rows = [];

        foreach ($entries as $entry) {
            $key = $entry->counterparty_type->value.'|'.$entry->counterparty_id.'|'.$entry->rti_container_type_id.'|'.$entry->currency;
            $rows[$key] ??= [
                'counterparty_type' => $entry->counterparty_type->value,
                'counterparty_id' => $entry->counterparty_id,
                'rti_container_type_id' => $entry->rti_container_type_id,
                'currency' => $entry->currency,
                'charged_quantity' => 0.0, 'charged_amount' => 0.0,
                'refunded_quantity' => 0.0, 'refunded_amount' => 0.0,
                'forfeited_quantity' => 0.0, 'forfeited_amount' => 0.0,
            ];
            $column = match ($entry->entry_type) {
                DepositEntryType::Charge => 'charged',
                DepositEntryType::Refund => 'refunded',
                DepositEntryType::Forfeit => 'forfeited',
            };
            $rows[$key][$column.'_quantity'] += $entry->quantity;
            $rows[$key][$column.'_amount'] += $entry->amount;
        }

        $result = [];

        foreach ($rows as $row) {
            $row['open_quantity'] = round($row['charged_quantity'] - $row['refunded_quantity'] - $row['forfeited_quantity'], 3);
            $row['open_amount'] = round($row['charged_amount'] - $row['refunded_amount'] - $row['forfeited_amount'], 2);
            $result[] = array_map(static fn (mixed $value): mixed => is_float($value) ? round($value, 3) : $value, $row);
        }

        usort($result, static fn (array $a, array $b): int => [$a['counterparty_id'], $a['rti_container_type_id']] <=> [$b['counterparty_id'], $b['rti_container_type_id']]);

        return $result;
    }

    /**
     * Settles the open charges of the counterparty and type of a movement, oldest first, up to the quantity of the movement.
     *
     * @param  array{regime: string, country: string, sdi_nature: string|null, taxable_vat_rate: float}|null  $regime
     * @return list<RtiDepositEntry>
     */
    private function settle(RtiCustodyMovement $movement, DepositEntryType $kind, ?array $regime, ?string $userId): array
    {
        if ($movement->counterparty_id === null || $movement->counterparty_type === null) {
            return [];
        }

        $type = RtiContainerType::query()->find($movement->rti_container_type_id);

        if ($type === null) {
            return [];
        }

        $remaining = round($movement->quantity, 3);
        $entries = [];
        $charges = RtiDepositEntry::query()
            ->where('entry_type', DepositEntryType::Charge->value)
            ->where('counterparty_type', $movement->counterparty_type->value)
            ->where('counterparty_id', $movement->counterparty_id)
            ->where('rti_container_type_id', $movement->rti_container_type_id)
            ->orderBy('entry_date')
            ->orderBy('entry_number')
            ->lockForUpdate()
            ->get();

        foreach ($charges as $charge) {
            if ($remaining <= 0.0) {
                break;
            }

            $settled = (float) RtiDepositEntry::query()->where('settles_entry_id', $charge->getKey())->sum('quantity');
            $open = round($charge->quantity - $settled, 3);

            if ($open <= 0.0) {
                continue;
            }

            $quantity = min($open, $remaining);
            $entries[] = $this->post($kind, $movement, $type, $quantity, $charge->unit_amount, $regime, (string) $charge->getKey(), $userId, $charge->currency);
            $remaining = round($remaining - $quantity, 3);
        }

        return $entries;
    }

    /**
     * @param  array{regime: string, country: string, sdi_nature: string|null, taxable_vat_rate: float}|null  $regime
     */
    private function post(DepositEntryType $kind, RtiCustodyMovement $movement, RtiContainerType $type, float $quantity, float $unitAmount, ?array $regime, ?string $settles, ?string $userId, ?string $currency = null): RtiDepositEntry
    {
        $amount = round($quantity * $unitAmount, 2);
        $currency ??= $movement->currency ?: $type->currency;
        $forfeit = $kind === DepositEntryType::Forfeit;
        $rate = $forfeit ? $this->ordinaryRate($currency) : 0.0;

        return RtiDepositEntry::query()->create([
            'entry_number' => $this->numbers->next(RtiNumbers::DEPOSIT, RtiDepositEntry::class, 'entry_number'),
            'entry_type' => $kind,
            'rti_container_type_id' => (string) $type->getKey(),
            'movement_id' => (string) $movement->getKey(),
            'settles_entry_id' => $settles,
            'counterparty_type' => CounterpartyType::from($movement->counterparty_type->value),
            'counterparty_id' => $movement->counterparty_id,
            'quantity' => $quantity,
            'unit_amount' => $unitAmount,
            'amount' => $amount,
            'currency' => strtoupper($currency),
            'vat_regime' => $regime['regime'] ?? null,
            'vat_nature' => $forfeit ? null : ($regime['sdi_nature'] ?? null),
            'vat_rate' => $rate,
            'vat_amount' => round($amount * $rate / 100, 2),
            'entry_date' => $movement->movement_date->toDateString(),
            'created_by' => $userId,
        ]);
    }
}
