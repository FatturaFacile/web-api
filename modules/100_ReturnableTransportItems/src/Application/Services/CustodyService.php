<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\HolderType;
use Modules\ReturnableTransportItems\Domain\Enums\MovementType;
use Modules\ReturnableTransportItems\Domain\Enums\TrackingMode;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageMath;
use Modules\ReturnableTransportItems\Domain\Services\FifoMatcher;
use Modules\ReturnableTransportItems\Domain\Services\UnitLifecycle;
use Modules\ReturnableTransportItems\Domain\ValueObjects\DemurrageTerms;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

/**
 * The custody ledger. Every movement of a returnable item is one row of rti_custody_movements; the balance per counterparty is derived from the open rows.
 *
 * - Serialized items: unique serial / QR / RFID, state machine, hard dispatch block (SanitationComplianceService), the unit can only be out once.
 * - Pool items (KLT, Gitterbox, CHEP / LPR / IFCO pallets): quantities per counterparty; a return closes the oldest open outbound movements first (FIFO) and every
 *   matched slice is stored as an allocation (the days held of that slice are the days charged).
 * - The commercial terms (free days, grace, rate, buyout threshold, replacement price) are frozen on the outbound movement when it is posted.
 */
final class CustodyService
{
    public function __construct(
        private readonly DemurrageTermsService $terms,
        private readonly SanitationComplianceService $compliance,
        private readonly CustodyBalanceProjector $balances,
        private readonly RtiNumbers $numbers,
        private readonly UnitLifecycle $lifecycle,
        private readonly FifoMatcher $fifo,
        private readonly DemurrageMath $math,
        private readonly DepositLedgerService $deposits,
    ) {}

    /**
     * Dispatch of returnable items to a customer, supplier or carrier.
     *
     * @param  array<string, mixed>  $data
     * @return list<RtiCustodyMovement>
     */
    public function dispatch(array $data, ?string $userId): array
    {
        return DB::transaction(function () use ($data, $userId): array {
            $counterparty = CounterpartyType::from((string) $data['counterparty_type']);
            $counterpartyId = (string) $data['counterparty_id'];
            $on = $this->date($data['movement_date'] ?? null);
            $movements = [];
            $touched = [];

            foreach ($this->items($data) as $item) {
                $load = $this->load($data, $item);
                $movement = isset($item['unit']) && $item['unit'] !== ''
                    ? $this->dispatchUnit((string) $item['unit'], $counterparty, $counterpartyId, $on, $load, $data, $userId)
                    : $this->dispatchPool($item, $counterparty, $counterpartyId, $on, $load, $data, $userId);

                $movements[] = $movement;
                $touched[$movement->rti_container_type_id] = true;
            }

            $this->refreshBalances($counterparty, $counterpartyId, array_keys($touched));
            $this->deposits->chargeDispatched($movements, $userId);

            return $movements;
        });
    }

    /**
     * Return of returnable items from a counterparty.
     *
     * @param  array<string, mixed>  $data
     * @return list<RtiCustodyMovement>
     */
    public function receiveReturn(array $data, ?string $userId): array
    {
        return DB::transaction(function () use ($data, $userId): array {
            $on = $this->date($data['movement_date'] ?? null);
            $movements = [];
            $touched = [];

            foreach ($this->items($data) as $item) {
                if (isset($item['unit']) && $item['unit'] !== '') {
                    [$movement, $counterparty, $counterpartyId] = $this->returnUnit($item, $data, $on, $userId);
                } else {
                    $counterparty = $this->requireCounterparty($data);
                    $counterpartyId = (string) $data['counterparty_id'];
                    $movement = $this->returnPool($item, $counterparty, $counterpartyId, $on, $data, $userId);
                }

                $movements[] = $movement;
                $touched[$counterparty->value.'|'.$counterpartyId][$movement->rti_container_type_id] = true;
            }

            foreach ($touched as $key => $types) {
                [$counterpartyType, $counterpartyId] = explode('|', $key);
                $this->refreshBalances(CounterpartyType::from($counterpartyType), $counterpartyId, array_keys($types));
            }

            $this->deposits->refundReturned($movements, $userId);

            return $movements;
        });
    }

    /**
     * Items declared lost: the custody is closed (the demurrage up to the day of the declaration stays billable), the unit becomes "lost_billed" and a
     * buyout movement is posted at the replacement price frozen on the outbound movement. The buyout invoice is prepared by DemurrageBillingService.
     *
     * @param  array<string, mixed>  $data
     * @return list<RtiCustodyMovement> the buyout movements
     */
    public function declareLost(array $data, ?string $userId): array
    {
        return DB::transaction(function () use ($data, $userId): array {
            $on = $this->date($data['movement_date'] ?? null);
            $movements = [];
            $touched = [];

            foreach ($this->items($data) as $item) {
                if (isset($item['unit']) && $item['unit'] !== '') {
                    $unit = $this->resolveUnit((string) $item['unit']);

                    if (! $unit->status->isOutside()) {
                        throw RtiRuleViolation::because('UNIT_NOT_OUT', ['serial_number' => $unit->serial_number, 'status' => $unit->status->value]);
                    }

                    $counterparty = CounterpartyType::from($unit->current_holder_type->value);
                    $counterpartyId = (string) $unit->current_holder_id;
                    $open = $this->openMovementOfUnit($unit);
                    $allocation = $this->closeUnitCustody($open, $on);
                    $movement = $this->lostMovement($open->rti_container_type_id, 1.0, $counterparty, $counterpartyId, $on, $open, $unit, $data, $userId);
                    $this->lifecycle->assertCanTransition($unit->status, UnitStatus::LostBilled, $unit->serial_number);
                    $allocation->update(['return_movement_id' => $movement->getKey()]);
                    $unit->update(['status' => UnitStatus::LostBilled, 'last_movement_at' => $on]);
                } else {
                    $counterparty = $this->requireCounterparty($data);
                    $counterpartyId = (string) $data['counterparty_id'];
                    $type = $this->poolType((string) $item['container_type_id']);
                    $quantity = $this->quantity($item);
                    $slices = $this->closeFifo($counterparty, $counterpartyId, $type, $quantity, $on, null, false);
                    $movement = $this->lostMovement((string) $type->getKey(), $quantity, $counterparty, $counterpartyId, $on, $slices[0]['movement'] ?? null, null, $data, $userId);

                    foreach ($slices as $slice) {
                        $slice['allocation']->update(['return_movement_id' => $movement->getKey()]);
                    }
                }

                $movements[] = $movement;
                $touched[$counterparty->value.'|'.$counterpartyId][$movement->rti_container_type_id] = true;
            }

            foreach ($touched as $key => $types) {
                [$counterpartyType, $counterpartyId] = explode('|', $key);
                $this->refreshBalances(CounterpartyType::from($counterpartyType), $counterpartyId, array_keys($types));
            }

            $this->deposits->forfeitLost($movements, $userId);

            return $movements;
        });
    }

    /**
     * Move between warehouses of the company (no custody effect).
     *
     * @param  array<string, mixed>  $data
     * @return list<RtiCustodyMovement>
     */
    public function transfer(array $data, ?string $userId): array
    {
        return DB::transaction(function () use ($data, $userId): array {
            $on = $this->date($data['movement_date'] ?? null);
            $movements = [];

            foreach ($this->items($data) as $item) {
                if (isset($item['unit']) && $item['unit'] !== '') {
                    $unit = $this->resolveUnit((string) $item['unit']);

                    if ($unit->status->isOutside()) {
                        throw RtiRuleViolation::because('UNIT_NOT_IN_HOUSE', ['serial_number' => $unit->serial_number, 'status' => $unit->status->value]);
                    }

                    $unit->update(['current_warehouse_id' => $data['warehouse_id'], 'last_movement_at' => $on]);
                    $movements[] = $this->record(MovementType::InternalTransfer, (string) $unit->rti_container_type_id, 1.0, $on, null, null, $data, $userId, unit: $unit, closed: true);
                } else {
                    $type = $this->poolType((string) $item['container_type_id']);
                    $movements[] = $this->record(MovementType::InternalTransfer, (string) $type->getKey(), $this->quantity($item), $on, null, null, $data, $userId, closed: true);
                }
            }

            return $movements;
        });
    }

    /**
     * Reconciliation of a pool balance: a positive delta adds custody (found at the customer), a negative one removes it (FIFO, the counterparty returned them
     * earlier or the count was wrong). `waive_demurrage` cancels the demurrage of the removed slices.
     *
     * @param  array<string, mixed>  $data
     */
    public function adjustPool(array $data, ?string $userId): RtiCustodyMovement
    {
        return DB::transaction(function () use ($data, $userId): RtiCustodyMovement {
            $counterparty = CounterpartyType::from((string) $data['counterparty_type']);
            $counterpartyId = (string) $data['counterparty_id'];
            $type = $this->poolType((string) $data['container_type_id']);
            $on = $this->date($data['movement_date'] ?? null);
            $delta = round((float) $data['delta'], 3);

            if ($delta === 0.0) {
                throw RtiRuleViolation::because('QUANTITY_POSITIVE');
            }

            if ($delta > 0) {
                $terms = $this->terms->termsFor($type, $counterparty, $counterpartyId, $on);
                $movement = $this->record(MovementType::PoolAdjustment, (string) $type->getKey(), $delta, $on, $counterparty, $counterpartyId, $data, $userId, terms: $terms, open: true);
            } else {
                $movement = $this->record(MovementType::PoolAdjustment, (string) $type->getKey(), $delta, $on, $counterparty, $counterpartyId, $data, $userId, closed: true);
                $this->closeFifo($counterparty, $counterpartyId, $type, abs($delta), $on, $movement, (bool) ($data['waive_demurrage'] ?? false));
            }

            $this->refreshBalances($counterparty, $counterpartyId, [(string) $type->getKey()]);

            return $movement;
        });
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return RtiCustodyMovement::query()
            ->with(['type', 'unit'])
            ->when($filters['movement_type'] ?? null, fn ($query, $value) => $query->where('movement_type', $value))
            ->when($filters['rti_container_type_id'] ?? null, fn ($query, $value) => $query->where('rti_container_type_id', $value))
            ->when($filters['counterparty_type'] ?? null, fn ($query, $value) => $query->where('counterparty_type', $value))
            ->when($filters['counterparty_id'] ?? null, fn ($query, $value) => $query->where('counterparty_id', $value))
            ->when($filters['rti_serialized_unit_id'] ?? null, fn ($query, $value) => $query->where('rti_serialized_unit_id', $value))
            ->when($filters['open_only'] ?? null, fn ($query) => $query->where('is_fully_closed', false)->where('remaining_open_quantity', '>', 0))
            ->when($filters['from'] ?? null, fn ($query, $value) => $query->where('movement_date', '>=', $value))
            ->when($filters['to'] ?? null, fn ($query, $value) => $query->where('movement_date', '<=', Carbon::parse((string) $value)->endOfDay()))
            ->when($filters['search'] ?? null, fn ($query, $value) => $query->where('movement_number', 'like', '%'.$value.'%'))
            ->orderByDesc('movement_date')
            ->orderByDesc('movement_number')
            ->paginate($perPage);
    }

    public function find(string $id): RtiCustodyMovement
    {
        return RtiCustodyMovement::query()->with(['type', 'unit'])->findOrFail($id);
    }

    /**
     * Finds a serialized unit by the code that was scanned (serial number, QR code or RFID EPC).
     */
    public function resolveUnit(string $code): RtiSerializedUnit
    {
        $code = trim($code);
        $unit = RtiSerializedUnit::query()
            ->where(fn ($query) => $query->where('serial_number', $code)->orWhere('qr_code', $code)->orWhere('rfid_epc', strtoupper($code)))
            ->lockForUpdate()
            ->first();

        if ($unit === null) {
            throw RtiRuleViolation::because('UNIT_NOT_FOUND', ['code' => $code], 404);
        }

        return $unit;
    }

    /**
     * @param  array{hazard_class: ?string, allergens: list<string>, food: bool, product_id: ?string}  $load
     * @param  array<string, mixed>  $data
     */
    private function dispatchUnit(string $code, CounterpartyType $counterparty, string $counterpartyId, CarbonInterface $on, array $load, array $data, ?string $userId): RtiCustodyMovement
    {
        $unit = $this->resolveUnit($code);

        if ($unit->status->isOutside()) {
            throw RtiRuleViolation::because('UNIT_ALREADY_OUT', ['unit_id' => (string) $unit->getKey(), 'serial_number' => $unit->serial_number, 'status' => $unit->status->value, 'holder_type' => $unit->current_holder_type->value, 'holder_id' => $unit->current_holder_id]);
        }

        $type = RtiContainerType::query()->findOrFail($unit->rti_container_type_id);
        $this->compliance->assertDispatchable($unit, $type, $load['hazard_class'], $load['allergens'], $load['food'], $on);
        $this->lifecycle->assertCanTransition($unit->status, $counterparty === CounterpartyType::Supplier ? UnitStatus::AtSupplier : UnitStatus::AtCustomer, $unit->serial_number);

        $terms = $this->terms->termsFor($type, $counterparty, $counterpartyId, $on);
        $movement = $this->record($counterparty === CounterpartyType::Supplier ? MovementType::OutboundToSupplier : MovementType::OutboundToCustomer, (string) $type->getKey(), 1.0, $on, $counterparty, $counterpartyId, $data, $userId, terms: $terms, unit: $unit, open: true, load: $load);

        $unit->update([
            'status' => $counterparty->outsideStatus(),
            'current_holder_type' => $counterparty->holder(),
            'current_holder_id' => $counterpartyId,
            'current_warehouse_id' => null,
            'last_contained_product_id' => $load['product_id'],
            'last_contained_hazard_class' => $load['hazard_class'],
            'allergen_flags' => $load['allergens'] === [] ? null : $load['allergens'],
            'last_movement_at' => $on,
        ]);

        return $movement;
    }

    /**
     * @param  array<string, mixed>  $item
     * @param  array{hazard_class: ?string, allergens: list<string>, food: bool, product_id: ?string}  $load
     * @param  array<string, mixed>  $data
     */
    private function dispatchPool(array $item, CounterpartyType $counterparty, string $counterpartyId, CarbonInterface $on, array $load, array $data, ?string $userId): RtiCustodyMovement
    {
        $type = $this->poolType((string) ($item['container_type_id'] ?? ''));
        $terms = $this->terms->termsFor($type, $counterparty, $counterpartyId, $on);

        return $this->record($counterparty === CounterpartyType::Supplier ? MovementType::OutboundToSupplier : MovementType::OutboundToCustomer, (string) $type->getKey(), $this->quantity($item), $on, $counterparty, $counterpartyId, $data, $userId, terms: $terms, open: true, load: $load);
    }

    /**
     * @param  array<string, mixed>  $item
     * @param  array<string, mixed>  $data
     * @return array{0: RtiCustodyMovement, 1: CounterpartyType, 2: string}
     */
    private function returnUnit(array $item, array $data, CarbonInterface $on, ?string $userId): array
    {
        $unit = $this->resolveUnit((string) $item['unit']);

        if (! $unit->status->isOutside()) {
            throw RtiRuleViolation::because('UNIT_NOT_OUT', ['serial_number' => $unit->serial_number, 'status' => $unit->status->value]);
        }

        $counterparty = CounterpartyType::from($unit->current_holder_type->value);
        $counterpartyId = (string) $unit->current_holder_id;

        if (isset($data['counterparty_id']) && ($data['counterparty_id'] !== $counterpartyId)) {
            throw RtiRuleViolation::because('UNIT_NOT_HELD_BY_COUNTERPARTY', ['serial_number' => $unit->serial_number, 'holder_id' => $counterpartyId]);
        }

        $type = RtiContainerType::query()->findOrFail($unit->rti_container_type_id);
        $open = $this->openMovementOfUnit($unit);
        $allocationBase = $this->closeUnitCustody($open, $on);

        $movement = $this->record($counterparty === CounterpartyType::Supplier ? MovementType::ReturnFromSupplier : MovementType::ReturnFromCustomer, (string) $type->getKey(), 1.0, $on, $counterparty, $counterpartyId, $data, $userId, unit: $unit, closed: true, load: [
            'product_id' => $unit->last_contained_product_id, 'hazard_class' => $unit->last_contained_hazard_class, 'allergens' => $unit->allergen_flags ?? [], 'food' => false,
        ], itemNotes: $item['notes'] ?? null);

        $allocationBase->update(['return_movement_id' => $movement->getKey()]);
        $this->compliance->applyReturn($unit, $type, $on, (bool) ($item['quarantine'] ?? false));
        $unit->fill([
            'current_holder_type' => HolderType::Warehouse,
            'current_holder_id' => null,
            'current_warehouse_id' => $data['warehouse_id'] ?? null,
            'last_movement_at' => $on,
        ])->save();

        return [$movement, $counterparty, $counterpartyId];
    }

    /**
     * @param  array<string, mixed>  $item
     * @param  array<string, mixed>  $data
     */
    private function returnPool(array $item, CounterpartyType $counterparty, string $counterpartyId, CarbonInterface $on, array $data, ?string $userId): RtiCustodyMovement
    {
        $type = $this->poolType((string) ($item['container_type_id'] ?? ''));
        $quantity = $this->quantity($item);
        $movement = $this->record($counterparty === CounterpartyType::Supplier ? MovementType::ReturnFromSupplier : MovementType::ReturnFromCustomer, (string) $type->getKey(), $quantity, $on, $counterparty, $counterpartyId, $data, $userId, closed: true, itemNotes: $item['notes'] ?? null);
        $this->closeFifo($counterparty, $counterpartyId, $type, $quantity, $on, $movement, false);

        return $movement;
    }

    /**
     * Closes the oldest open outbound movements of a counterparty for a pool type, quantity by quantity. Returns the slices that were closed.
     *
     * @return list<array{movement: RtiCustodyMovement, allocation: RtiMovementAllocation}>
     */
    private function closeFifo(CounterpartyType $counterparty, string $counterpartyId, RtiContainerType $type, float $quantity, CarbonInterface $on, ?RtiCustodyMovement $returnMovement, bool $waive): array
    {
        $lots = RtiCustodyMovement::query()
            ->where('counterparty_type', $counterparty->value)
            ->where('counterparty_id', $counterpartyId)
            ->where('rti_container_type_id', $type->getKey())
            ->where('is_fully_closed', false)
            ->where('remaining_open_quantity', '>', 0)
            ->whereIn('movement_type', CustodyBalanceProjector::openingTypes())
            ->orderBy('movement_date')
            ->orderBy('movement_number')
            ->lockForUpdate()
            ->get();

        $match = $this->fifo->match($lots->map(static fn (RtiCustodyMovement $lot): array => ['id' => (string) $lot->getKey(), 'remaining' => $lot->remaining_open_quantity])->all(), $quantity);

        if ($match['unmatched'] > 0) {
            throw RtiRuleViolation::because('RETURN_EXCEEDS_CUSTODY', ['container_type' => $type->code, 'requested' => $quantity, 'in_custody' => round($quantity - $match['unmatched'], 3)]);
        }

        $slices = [];

        foreach ($match['allocations'] as $slice) {
            /** @var RtiCustodyMovement $lot */
            $lot = $lots->firstWhere('id', $slice['movement_id']);

            if ($lot->movement_date->copy()->startOfDay()->gt($on->copy()->startOfDay())) {
                throw RtiRuleViolation::because('RETURN_BEFORE_OUTBOUND', ['movement_number' => $lot->movement_number, 'outbound_at' => $lot->movement_date->toDateString()]);
            }

            $remaining = round($lot->remaining_open_quantity - $slice['quantity'], 3);
            $held = $this->math->daysHeld($lot->movement_date, $on);
            $allocation = RtiMovementAllocation::query()->create([
                'outbound_movement_id' => $lot->getKey(),
                'return_movement_id' => $returnMovement?->getKey() ?? $lot->getKey(),
                'rti_container_type_id' => $type->getKey(),
                'quantity' => $slice['quantity'],
                'outbound_at' => $lot->movement_date,
                'returned_at' => $on,
                'days_held' => $held,
                'already_billed_days' => $waive ? $held : $lot->demurrage_billed_days,
            ]);
            $lot->update(['remaining_open_quantity' => $remaining, 'is_fully_closed' => $remaining <= 0.0]);
            $slices[] = ['movement' => $lot, 'allocation' => $allocation];
        }

        return $slices;
    }

    private function openMovementOfUnit(RtiSerializedUnit $unit): RtiCustodyMovement
    {
        $open = RtiCustodyMovement::query()
            ->where('rti_serialized_unit_id', $unit->getKey())
            ->where('is_fully_closed', false)
            ->whereIn('movement_type', CustodyBalanceProjector::openingTypes())
            ->orderByDesc('movement_date')
            ->lockForUpdate()
            ->first();

        if ($open === null) {
            throw RtiRuleViolation::because('NO_OPEN_CUSTODY', ['serial_number' => $unit->serial_number]);
        }

        return $open;
    }

    /**
     * Closes the custody of a serialized unit and stores the allocation (the return movement is attached by the caller when there is one).
     */
    private function closeUnitCustody(RtiCustodyMovement $open, CarbonInterface $on): RtiMovementAllocation
    {
        if ($open->movement_date->copy()->startOfDay()->gt($on->copy()->startOfDay())) {
            throw RtiRuleViolation::because('RETURN_BEFORE_OUTBOUND', ['movement_number' => $open->movement_number, 'outbound_at' => $open->movement_date->toDateString()]);
        }

        $allocation = RtiMovementAllocation::query()->create([
            'outbound_movement_id' => $open->getKey(),
            'return_movement_id' => $open->getKey(),
            'rti_container_type_id' => $open->rti_container_type_id,
            'quantity' => 1,
            'outbound_at' => $open->movement_date,
            'returned_at' => $on,
            'days_held' => $this->math->daysHeld($open->movement_date, $on),
            'already_billed_days' => $open->demurrage_billed_days,
        ]);
        $open->update(['remaining_open_quantity' => 0, 'is_fully_closed' => true]);

        return $allocation;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function lostMovement(string $typeId, float $quantity, CounterpartyType $counterparty, string $counterpartyId, CarbonInterface $on, ?RtiCustodyMovement $source, ?RtiSerializedUnit $unit, array $data, ?string $userId): RtiCustodyMovement
    {
        $terms = $source === null ? null : new DemurrageTerms(
            freeDays: $source->free_days_applied,
            dailyRate: $source->daily_demurrage_rate_applied,
            graceDays: $source->grace_days_applied,
            buyoutThresholdDays: $source->buyout_threshold_days_applied,
            replacementPrice: $source->replacement_unit_price_applied ?? 0.0,
            currency: $source->currency,
            source: 'outbound_snapshot',
        );

        return $this->record(MovementType::DeclaredLostBuyout, $typeId, $quantity, $on, $counterparty, $counterpartyId, $data, $userId, terms: $terms, unit: $unit, closed: true);
    }

    /**
     * @param  array<string, mixed>  $data
     * @param  array{hazard_class: ?string, allergens: list<string>, food: bool, product_id: ?string}|null  $load
     */
    private function record(
        MovementType $type,
        string $typeId,
        float $quantity,
        CarbonInterface $on,
        ?CounterpartyType $counterparty,
        ?string $counterpartyId,
        array $data,
        ?string $userId,
        ?DemurrageTerms $terms = null,
        ?RtiSerializedUnit $unit = null,
        bool $open = false,
        bool $closed = false,
        ?array $load = null,
        ?string $itemNotes = null,
    ): RtiCustodyMovement {
        $notes = trim(implode("\n", array_filter([(string) ($data['notes'] ?? ''), (string) $itemNotes])));

        return RtiCustodyMovement::query()->create([
            'movement_number' => $this->numbers->next(RtiNumbers::MOVEMENT, RtiCustodyMovement::class, 'movement_number'),
            'movement_type' => $type,
            'rti_container_type_id' => $typeId,
            'rti_serialized_unit_id' => $unit?->getKey(),
            'quantity' => $quantity,
            'counterparty_type' => $counterparty,
            'counterparty_id' => $counterpartyId,
            'warehouse_id' => $data['warehouse_id'] ?? null,
            'linked_document_type' => $data['linked_document_type'] ?? null,
            'linked_document_id' => $data['linked_document_id'] ?? null,
            'movement_date' => $on,
            'free_days_applied' => $terms->freeDays ?? 0,
            'grace_days_applied' => $terms->graceDays ?? 0,
            'free_until_date' => $terms === null ? null : $this->math->freeUntil($on, $terms->exemptDays())->toDateString(),
            'daily_demurrage_rate_applied' => $terms->dailyRate ?? 0,
            'buyout_threshold_days_applied' => $terms?->buyoutThresholdDays,
            'replacement_unit_price_applied' => $terms?->replacementPrice,
            'currency' => $terms->currency ?? 'EUR',
            'remaining_open_quantity' => $open ? $quantity : 0,
            'is_fully_closed' => $closed || ! $open,
            'contained_product_id' => $load['product_id'] ?? null,
            'hazard_class' => $load['hazard_class'] ?? null,
            'allergen_flags' => ($load['allergens'] ?? []) === [] ? null : $load['allergens'],
            'hazard_or_allergen_notes' => $data['hazard_or_allergen_notes'] ?? null,
            'performed_by_user_id' => $userId,
            'notes' => $notes === '' ? null : $notes,
        ]);
    }

    /**
     * @param  list<string>  $typeIds
     */
    private function refreshBalances(CounterpartyType $counterparty, string $counterpartyId, array $typeIds): void
    {
        foreach ($typeIds as $typeId) {
            $this->balances->refresh($counterparty, $counterpartyId, (string) $typeId);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return list<array<string, mixed>>
     */
    private function items(array $data): array
    {
        $items = array_values(array_filter((array) ($data['items'] ?? []), 'is_array'));

        if ($items === []) {
            throw RtiRuleViolation::because('NO_ITEMS');
        }

        return $items;
    }

    /**
     * What is going to be loaded into the containers (header values, overridable per item).
     *
     * @param  array<string, mixed>  $data
     * @param  array<string, mixed>  $item
     * @return array{hazard_class: ?string, allergens: list<string>, food: bool, product_id: ?string}
     */
    private function load(array $data, array $item): array
    {
        $hazard = trim((string) ($item['hazard_class'] ?? $data['hazard_class'] ?? ''));
        $allergens = array_values(array_unique(array_map(static fn ($value): string => strtoupper(trim((string) $value)), (array) ($item['allergen_flags'] ?? $data['allergen_flags'] ?? []))));

        return [
            'hazard_class' => $hazard === '' ? null : strtoupper($hazard),
            'allergens' => array_values(array_filter($allergens, static fn (string $value): bool => $value !== '')),
            'food' => (bool) ($item['food_contact'] ?? $data['food_contact'] ?? false),
            'product_id' => $item['contained_product_id'] ?? $data['contained_product_id'] ?? null,
        ];
    }

    private function poolType(string $id): RtiContainerType
    {
        $type = RtiContainerType::query()->find($id);

        if ($type === null) {
            throw RtiRuleViolation::because('TYPE_NOT_FOUND', [], 404);
        }

        if ($type->tracking_mode !== TrackingMode::PoolQuantitative) {
            throw RtiRuleViolation::because('TYPE_IS_SERIALIZED', ['container_type' => $type->code]);
        }

        if (! $type->is_active) {
            throw RtiRuleViolation::because('TYPE_INACTIVE', ['container_type' => $type->code]);
        }

        return $type;
    }

    /**
     * @param  array<string, mixed>  $item
     */
    private function quantity(array $item): float
    {
        $quantity = round((float) ($item['quantity'] ?? 0), 3);

        if ($quantity <= 0.0) {
            throw RtiRuleViolation::because('QUANTITY_POSITIVE');
        }

        return $quantity;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function requireCounterparty(array $data): CounterpartyType
    {
        if (empty($data['counterparty_type']) || empty($data['counterparty_id'])) {
            throw RtiRuleViolation::because('COUNTERPARTY_REQUIRED');
        }

        return CounterpartyType::from((string) $data['counterparty_type']);
    }

    private function date(mixed $value): CarbonInterface
    {
        return $value === null || $value === '' ? now() : Carbon::parse((string) $value);
    }
}
