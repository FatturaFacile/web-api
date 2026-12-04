<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\ReturnableTransportItems\Domain\Enums\BillingCycle;
use Modules\ReturnableTransportItems\Domain\Enums\BillingStatus;
use Modules\ReturnableTransportItems\Domain\Enums\BillingType;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\MovementType;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageMath;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBilling;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBillingLine;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

/**
 * Demurrage calculation and billing (RtiDemurrageCalculatorService of the issue).
 *
 * Two kinds of charge make a monthly billing, both beyond the free days (+ grace days) frozen on the outbound movement and never charged twice:
 * - the slices that came back (allocations of a return, FIFO for pool items), charged once, when they are returned;
 * - the items still out at the end of the period, charged for the days of the period (the days are remembered on the outbound movement).
 * A type billed "on_return" is never charged while it is out. Lost items are billed at the replacement price (lost_asset_buyout), manually or automatically when
 * the buyout threshold of the movement is exceeded. Billings are drafts until approved; an approved billing becomes a draft sales invoice.
 */
final class DemurrageBillingService
{
    public function __construct(
        private readonly DemurrageMath $math,
        private readonly RtiNumbers $numbers,
        private readonly CustodyService $custody,
        private readonly CustodyBalanceProjector $balances,
        private readonly InvoicingServiceInterface $invoicing,
        private readonly RtiDictionary $dictionary,
        private readonly TenantContext $tenants,
        private readonly DepositLedgerService $deposits,
    ) {}

    /**
     * What a run for the period would bill, without writing anything.
     *
     * @return list<array{counterparty_type: string, counterparty_id: string, currency: string, total: float, lines: list<array<string, mixed>>}>
     */
    public function preview(CarbonInterface $periodStart, CarbonInterface $periodEnd, ?CounterpartyType $counterpartyType = null, ?string $counterpartyId = null): array
    {
        $end = $periodEnd->copy()->endOfDay();
        $types = RtiContainerType::query()->get()->keyBy(fn (RtiContainerType $type): string => (string) $type->getKey());
        $locale = app()->getLocale();
        $groups = [];

        $open = RtiCustodyMovement::query()
            ->whereIn('movement_type', CustodyBalanceProjector::openingTypes())
            ->where('is_fully_closed', false)
            ->where('remaining_open_quantity', '>', 0)
            ->where('movement_date', '<=', $end)
            ->when($counterpartyType, fn ($query) => $query->where('counterparty_type', $counterpartyType?->value))
            ->when($counterpartyId, fn ($query) => $query->where('counterparty_id', $counterpartyId))
            ->orderBy('movement_date')
            ->get();

        foreach ($open as $movement) {
            $type = $types[$movement->rti_container_type_id] ?? null;

            if ($type === null || $type->billing_cycle === BillingCycle::OnReturn) {
                continue;
            }

            $held = $this->math->daysHeld($movement->movement_date, $end);
            $billable = $this->math->billableDays($held, $movement->free_days_applied, $movement->grace_days_applied, $movement->demurrage_billed_days);
            $total = $this->math->amount($movement->remaining_open_quantity, $billable, $movement->daily_demurrage_rate_applied);

            if ($billable === 0 || $total <= 0.0) {
                continue;
            }

            $groups[$this->groupKey($movement)]['lines'][] = [
                'kind' => 'open',
                'movement_id' => (string) $movement->getKey(),
                'allocation_id' => null,
                'rti_serialized_unit_id' => $movement->rti_serialized_unit_id,
                'rti_container_type_id' => $movement->rti_container_type_id,
                'description' => $this->dictionary->text($locale, 'RTI.DOC.LINE_OPEN', ['type' => $type->name, 'movement' => $movement->movement_number, 'days' => $held, 'free' => $movement->free_days_applied + $movement->grace_days_applied, 'billable' => $billable]),
                'days_held' => $held,
                'free_days_deducted' => $movement->free_days_applied + $movement->grace_days_applied,
                'billable_days' => $billable,
                'daily_rate' => $movement->daily_demurrage_rate_applied,
                'quantity' => $movement->remaining_open_quantity,
                'line_total' => $total,
                'currency' => $movement->currency,
                'counterparty_type' => $movement->counterparty_type?->value,
                'counterparty_id' => $movement->counterparty_id,
            ];
        }

        $allocations = RtiMovementAllocation::query()
            ->whereNull('billing_id')
            ->where('returned_at', '<=', $end)
            ->with('outbound')
            ->orderBy('returned_at')
            ->get();

        foreach ($allocations as $allocation) {
            $outbound = $allocation->outbound;

            if ($outbound->counterparty_type === null || ($counterpartyType !== null && $outbound->counterparty_type !== $counterpartyType) || ($counterpartyId !== null && $outbound->counterparty_id !== $counterpartyId)) {
                continue;
            }

            $type = $types[$allocation->rti_container_type_id] ?? null;
            $billable = $this->math->billableDays($allocation->days_held, $outbound->free_days_applied, $outbound->grace_days_applied, $allocation->already_billed_days);
            $total = $this->math->amount($allocation->quantity, $billable, $outbound->daily_demurrage_rate_applied);

            if ($type === null || $billable === 0 || $total <= 0.0) {
                continue;
            }

            $groups[$this->groupKey($outbound)]['lines'][] = [
                'kind' => 'returned',
                'movement_id' => (string) $outbound->getKey(),
                'allocation_id' => (string) $allocation->getKey(),
                'rti_serialized_unit_id' => $outbound->rti_serialized_unit_id,
                'rti_container_type_id' => $allocation->rti_container_type_id,
                'description' => $this->dictionary->text($locale, 'RTI.DOC.LINE_RETURNED', ['type' => $type->name, 'movement' => $outbound->movement_number, 'days' => $allocation->days_held, 'free' => $outbound->free_days_applied + $outbound->grace_days_applied, 'billable' => $billable]),
                'days_held' => $allocation->days_held,
                'free_days_deducted' => $outbound->free_days_applied + $outbound->grace_days_applied,
                'billable_days' => $billable,
                'daily_rate' => $outbound->daily_demurrage_rate_applied,
                'quantity' => $allocation->quantity,
                'line_total' => $total,
                'currency' => $outbound->currency,
                'counterparty_type' => $outbound->counterparty_type->value,
                'counterparty_id' => $outbound->counterparty_id,
            ];
        }

        $result = [];

        foreach ($groups as $key => $group) {
            [$kind, $id, $currency] = explode('|', $key);
            $result[] = [
                'counterparty_type' => $kind,
                'counterparty_id' => $id,
                'currency' => $currency,
                'total' => round(array_sum(array_column($group['lines'], 'line_total')), 2),
                'lines' => $group['lines'],
            ];
        }

        usort($result, static fn (array $a, array $b): int => [$a['counterparty_id'], $a['currency']] <=> [$b['counterparty_id'], $b['currency']]);

        return $result;
    }

    /**
     * Writes the draft billings of the period (one per counterparty and currency) and marks what they bill. A second run bills nothing that was billed.
     *
     * @return list<RtiDemurrageBilling>
     */
    public function generate(CarbonInterface $periodStart, CarbonInterface $periodEnd, ?CounterpartyType $counterpartyType = null, ?string $counterpartyId = null): array
    {
        return DB::transaction(function () use ($periodStart, $periodEnd, $counterpartyType, $counterpartyId): array {
            $billings = [];

            foreach ($this->preview($periodStart, $periodEnd, $counterpartyType, $counterpartyId) as $group) {
                $billing = RtiDemurrageBilling::query()->create([
                    'billing_number' => $this->numbers->next(RtiNumbers::BILLING, RtiDemurrageBilling::class, 'billing_number'),
                    'billing_type' => BillingType::MonthlyDemurrageRental,
                    'counterparty_type' => $group['counterparty_type'],
                    'counterparty_id' => $group['counterparty_id'],
                    'period_start' => $periodStart->toDateString(),
                    'period_end' => $periodEnd->toDateString(),
                    'status' => BillingStatus::Draft,
                    'tax_rate' => $this->taxRate($group['currency']),
                    'total_amount' => $group['total'],
                    'currency' => $group['currency'],
                ]);

                $touched = [];

                foreach ($group['lines'] as $line) {
                    RtiDemurrageBillingLine::query()->create([
                        'billing_id' => $billing->getKey(),
                        'movement_id' => $line['movement_id'],
                        'allocation_id' => $line['allocation_id'],
                        'rti_serialized_unit_id' => $line['rti_serialized_unit_id'],
                        'rti_container_type_id' => $line['rti_container_type_id'],
                        'description' => $line['description'],
                        'days_held' => $line['days_held'],
                        'free_days_deducted' => $line['free_days_deducted'],
                        'billable_days' => $line['billable_days'],
                        'daily_rate' => $line['daily_rate'],
                        'quantity' => $line['quantity'],
                        'line_total' => $line['line_total'],
                    ]);

                    if ($line['allocation_id'] !== null) {
                        RtiMovementAllocation::query()->whereKey($line['allocation_id'])->update(['billing_id' => $billing->getKey()]);
                    } else {
                        RtiCustodyMovement::query()->whereKey($line['movement_id'])->increment('demurrage_billed_days', (int) $line['billable_days']);
                    }

                    $touched[$line['rti_container_type_id']] = true;
                }

                foreach (array_keys($touched) as $typeId) {
                    $this->balances->refresh(CounterpartyType::from($group['counterparty_type']), $group['counterparty_id'], (string) $typeId);
                }

                $billings[] = $billing->load('lines');
            }

            return $billings;
        });
    }

    /**
     * Declares the items lost and prepares their buyout billing.
     *
     * @param  array<string, mixed>  $data  custody payload of CustodyService::declareLost
     * @return list<RtiDemurrageBilling>
     */
    public function buyout(array $data, ?string $userId): array
    {
        return DB::transaction(fn (): array => $this->buyoutBillings($this->custody->declareLost($data, $userId)));
    }

    /**
     * Buyout of everything that stayed out longer than the buyout threshold frozen on its outbound movement.
     *
     * @return list<RtiDemurrageBilling>
     */
    public function autoBuyout(CarbonInterface $asOf, ?string $userId = null): array
    {
        return DB::transaction(function () use ($asOf, $userId): array {
            $due = RtiCustodyMovement::query()
                ->whereIn('movement_type', CustodyBalanceProjector::openingTypes())
                ->where('is_fully_closed', false)
                ->where('remaining_open_quantity', '>', 0)
                ->whereNotNull('buyout_threshold_days_applied')
                ->orderBy('movement_date')
                ->get()
                ->filter(fn (RtiCustodyMovement $movement): bool => $this->math->buyoutDue($this->math->daysHeld($movement->movement_date, $asOf), $movement->buyout_threshold_days_applied));

            $billings = [];

            foreach ($due->groupBy(fn (RtiCustodyMovement $movement): string => $movement->counterparty_type?->value.'|'.$movement->counterparty_id) as $key => $movements) {
                [$kind, $id] = explode('|', (string) $key);
                $items = [];

                foreach ($movements as $movement) {
                    $items[] = $movement->rti_serialized_unit_id !== null
                        ? ['unit' => (string) RtiSerializedUnit::query()->findOrFail($movement->rti_serialized_unit_id)->serial_number]
                        : ['container_type_id' => $movement->rti_container_type_id, 'quantity' => $movement->remaining_open_quantity];
                }

                $lost = $this->custody->declareLost(['counterparty_type' => $kind, 'counterparty_id' => $id, 'movement_date' => $asOf->toDateString(), 'notes' => $this->dictionary->text(app()->getLocale(), 'RTI.DOC.AUTO_BUYOUT_NOTE'), 'items' => $items], $userId);
                array_push($billings, ...$this->buyoutBillings($lost));
            }

            return $billings;
        });
    }

    /**
     * Buyout movements that no live billing covers (their billing was cancelled, or the loss was posted through the custody endpoint): billed in a new draft.
     *
     * @return list<RtiDemurrageBilling>
     */
    public function billPendingBuyouts(): array
    {
        return DB::transaction(function (): array {
            $billed = RtiDemurrageBillingLine::query()
                ->whereIn('billing_id', RtiDemurrageBilling::query()->where('status', '!=', BillingStatus::Cancelled->value)->where('billing_type', BillingType::LostAssetBuyout->value)->select('id'))
                ->whereNotNull('movement_id')
                ->pluck('movement_id')
                ->all();

            $pending = RtiCustodyMovement::query()
                ->where('movement_type', MovementType::DeclaredLostBuyout->value)
                ->whereNotIn('id', $billed)
                ->orderBy('movement_date')
                ->get()
                ->all();

            return $this->buyoutBillings($pending);
        });
    }

    public function approve(string $id, ?string $userId): RtiDemurrageBilling
    {
        return DB::transaction(function () use ($id, $userId): RtiDemurrageBilling {
            $billing = RtiDemurrageBilling::query()->lockForUpdate()->findOrFail($id);

            if ($billing->status !== BillingStatus::Draft) {
                throw RtiRuleViolation::because('BILLING_NOT_DRAFT', ['status' => $billing->status->value]);
            }

            $billing->update(['status' => BillingStatus::Approved, 'approved_by_user_id' => $userId, 'approved_at' => now()]);

            return $billing->load('lines');
        });
    }

    /**
     * Cancels a billing that was not invoiced and releases what it billed, so the next run bills it again.
     */
    public function cancel(string $id): RtiDemurrageBilling
    {
        return DB::transaction(function () use ($id): RtiDemurrageBilling {
            $billing = RtiDemurrageBilling::query()->lockForUpdate()->findOrFail($id);

            if (! $billing->status->isOpen()) {
                throw RtiRuleViolation::because('BILLING_NOT_CANCELLABLE', ['status' => $billing->status->value]);
            }

            $types = [];

            foreach ($billing->lines as $line) {
                if ($line->allocation_id !== null) {
                    RtiMovementAllocation::query()->whereKey($line->allocation_id)->update(['billing_id' => null]);
                } elseif ($billing->billing_type === BillingType::MonthlyDemurrageRental && $line->movement_id !== null) {
                    RtiCustodyMovement::query()->whereKey($line->movement_id)->decrement('demurrage_billed_days', min($line->billable_days, (int) RtiCustodyMovement::query()->whereKey($line->movement_id)->value('demurrage_billed_days')));
                }

                $types[$line->rti_container_type_id] = true;
            }

            // The deposits that were offset on this billing are free to be offset on the next one.
            $this->deposits->release((string) $billing->getKey());

            $billing->update(['status' => BillingStatus::Cancelled]);

            foreach (array_keys($types) as $typeId) {
                $this->balances->refresh($billing->counterparty_type, $billing->counterparty_id, (string) $typeId);
            }

            return $billing->load('lines');
        });
    }

    /**
     * Turns an approved billing into a draft sales invoice of the counterparty (the invoice is issued from the invoicing module).
     */
    public function invoice(string $id): RtiDemurrageBilling
    {
        return DB::transaction(function () use ($id): RtiDemurrageBilling {
            $billing = RtiDemurrageBilling::query()->with('lines')->lockForUpdate()->findOrFail($id);

            if ($billing->status !== BillingStatus::Approved) {
                throw RtiRuleViolation::because('BILLING_NOT_APPROVED', ['status' => $billing->status->value]);
            }

            $buyout = $billing->billing_type === BillingType::LostAssetBuyout;
            $items = $billing->lines->map(static fn (RtiDemurrageBillingLine $line): array => $buyout
                ? ['description' => $line->description, 'quantity' => $line->quantity, 'unit_price' => $line->quantity > 0 ? round($line->line_total / $line->quantity, 4) : $line->line_total, 'tax_rate' => $line->line_total < 0 ? 0.0 : $billing->tax_rate]
                : ['description' => $line->description, 'quantity' => round($line->quantity * $line->billable_days, 3), 'unit_price' => $line->daily_rate, 'tax_rate' => $billing->tax_rate])->all();

            $invoice = $this->invoicing->createInvoice([
                'tenant_id' => $this->tenants->getTenantId(),
                'contact_id' => $billing->counterparty_id,
                'currency' => $billing->currency,
                'notes' => $this->dictionary->text(app()->getLocale(), $buyout ? 'RTI.DOC.INVOICE_NOTE_BUYOUT' : 'RTI.DOC.INVOICE_NOTE_DEMURRAGE', ['number' => $billing->billing_number, 'from' => $billing->period_start->toDateString(), 'to' => $billing->period_end->toDateString()]),
                'created_by' => auth()->id(),
            ], $items);

            $billing->update(['status' => BillingStatus::Invoiced, 'generated_invoice_id' => (string) $invoice->id, 'generated_invoice_number' => $invoice->invoice_number]);

            return $billing->load('lines');
        });
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return RtiDemurrageBilling::query()
            ->withCount('lines')
            ->when($filters['status'] ?? null, fn ($query, $value) => $query->where('status', $value))
            ->when($filters['billing_type'] ?? null, fn ($query, $value) => $query->where('billing_type', $value))
            ->when($filters['counterparty_type'] ?? null, fn ($query, $value) => $query->where('counterparty_type', $value))
            ->when($filters['counterparty_id'] ?? null, fn ($query, $value) => $query->where('counterparty_id', $value))
            ->orderByDesc('period_end')
            ->orderByDesc('billing_number')
            ->paginate($perPage);
    }

    public function find(string $id): RtiDemurrageBilling
    {
        return RtiDemurrageBilling::query()->with('lines')->findOrFail($id);
    }

    /**
     * @param  list<RtiCustodyMovement>  $lost  buyout movements
     * @return list<RtiDemurrageBilling>
     */
    private function buyoutBillings(array $lost): array
    {
        $groups = [];

        foreach ($lost as $movement) {
            if ($movement->movement_type === MovementType::DeclaredLostBuyout && $movement->counterparty_type !== null) {
                $groups[$movement->counterparty_type->value.'|'.$movement->counterparty_id.'|'.$movement->currency][] = $movement;
            }
        }

        $types = RtiContainerType::query()->get()->keyBy(fn (RtiContainerType $type): string => (string) $type->getKey());
        $billings = [];

        foreach ($groups as $key => $movements) {
            [$kind, $id, $currency] = explode('|', $key);
            $dates = array_map(static fn (RtiCustodyMovement $m): string => $m->movement_date->toDateString(), $movements);
            $total = 0.0;
            $billing = RtiDemurrageBilling::query()->create([
                'billing_number' => $this->numbers->next(RtiNumbers::BILLING, RtiDemurrageBilling::class, 'billing_number'),
                'billing_type' => BillingType::LostAssetBuyout,
                'counterparty_type' => $kind,
                'counterparty_id' => $id,
                'period_start' => min($dates),
                'period_end' => max($dates),
                'status' => BillingStatus::Draft,
                'tax_rate' => $this->taxRate($currency),
                'total_amount' => 0,
                'currency' => $currency,
            ]);

            foreach ($movements as $movement) {
                $type = $types[$movement->rti_container_type_id];
                $price = $movement->replacement_unit_price_applied ?? $type->replacement_value;
                $line = round($movement->quantity * $price, 2);
                $total += $line;
                $serial = $movement->rti_serialized_unit_id === null ? null : RtiSerializedUnit::query()->find($movement->rti_serialized_unit_id)?->serial_number;

                RtiDemurrageBillingLine::query()->create([
                    'billing_id' => $billing->getKey(),
                    'movement_id' => $movement->getKey(),
                    'rti_serialized_unit_id' => $movement->rti_serialized_unit_id,
                    'rti_container_type_id' => $movement->rti_container_type_id,
                    'description' => $this->dictionary->text(app()->getLocale(), 'RTI.DOC.LINE_BUYOUT', ['type' => $type->name, 'serial' => $serial ?? $movement->movement_number]),
                    'days_held' => (int) RtiMovementAllocation::query()->where('return_movement_id', $movement->getKey())->sum('days_held'),
                    'quantity' => $movement->quantity,
                    'daily_rate' => 0,
                    'line_total' => $line,
                ]);

                // The deposit collected at the shipment was outside the VAT base; the replacement price is taxed in full, so the deposit kept is deducted
                // without VAT (the amount to pay is the price with VAT less the deposit already paid).
                foreach ($this->deposits->unbilledForfeits((string) $movement->getKey()) as $forfeit) {
                    RtiDemurrageBillingLine::query()->create([
                        'billing_id' => $billing->getKey(),
                        'movement_id' => $movement->getKey(),
                        'rti_serialized_unit_id' => $movement->rti_serialized_unit_id,
                        'rti_container_type_id' => $movement->rti_container_type_id,
                        'description' => $this->dictionary->text(app()->getLocale(), 'RTI.DOC.LINE_DEPOSIT_APPLIED', ['type' => $type->name, 'number' => $forfeit->entry_number]),
                        'days_held' => 0,
                        'quantity' => $forfeit->quantity,
                        'daily_rate' => 0,
                        'line_total' => -$forfeit->amount,
                    ]);
                    $total -= $forfeit->amount;
                    $forfeit->update(['billing_id' => $billing->getKey()]);
                }
            }

            $billing->update(['total_amount' => round($total, 2)]);
            $billings[] = $billing->load('lines');
        }

        return $billings;
    }

    private function groupKey(RtiCustodyMovement $movement): string
    {
        return $movement->counterparty_type?->value.'|'.$movement->counterparty_id.'|'.$movement->currency;
    }

    /**
     * The ordinary VAT rate of the billing: the one of the deposit regime of the company when it has one (art. 15 DPR 633/72 for Italy,
     * art. 18 LIVA for Switzerland, through the DepositVatRegimeResolver contract), the configured rate by currency otherwise.
     */
    private function taxRate(string $currency): float
    {
        return $this->deposits->ordinaryRate($currency);
    }
}
