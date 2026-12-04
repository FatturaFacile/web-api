<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ReturnableTransportItems\Domain\Enums\HolderType;
use Modules\ReturnableTransportItems\Domain\Enums\TrackingMode;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageMath;
use Modules\ReturnableTransportItems\Domain\Services\UnitLifecycle;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;
use Modules\ReturnableTransportItems\Models\RtiSanitationCycle;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

/**
 * Registry of the serialized units: search, creation (single and batch of serials / QR codes), maintenance data and the lifecycle timeline of one unit.
 */
final class UnitService
{
    private const int MAX_BATCH = 500;

    public function __construct(private readonly UnitLifecycle $lifecycle, private readonly DemurrageMath $math) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $today = now()->toDateString();

        return RtiSerializedUnit::query()
            ->with('type')
            ->when($filters['status'] ?? null, fn ($query, $value) => $query->where('status', $value))
            ->when($filters['rti_container_type_id'] ?? null, fn ($query, $value) => $query->where('rti_container_type_id', $value))
            ->when($filters['holder_type'] ?? null, fn ($query, $value) => $query->where('current_holder_type', $value))
            ->when($filters['holder_id'] ?? null, fn ($query, $value) => $query->where('current_holder_id', $value))
            ->when($filters['warehouse_id'] ?? null, fn ($query, $value) => $query->where('current_warehouse_id', $value))
            ->when($filters['inspection_expired'] ?? null, fn ($query) => $query->whereNotNull('next_inspection_due_at')->where('next_inspection_due_at', '<', $today))
            ->when($filters['inspection_due_before'] ?? null, fn ($query, $value) => $query->whereNotNull('next_inspection_due_at')->where('next_inspection_due_at', '<=', $value))
            ->when($filters['sanitation_due'] ?? null, fn ($query) => $query->where(fn ($inner) => $inner->whereIn('status', [UnitStatus::ReturnedPendingSanitation->value, UnitStatus::InSanitation->value])->orWhere('next_sanitation_due_at', '<=', $today)))
            ->when($filters['search'] ?? null, fn ($query, $value) => $query->where(fn ($inner) => $inner->where('serial_number', 'like', '%'.$value.'%')->orWhere('qr_code', 'like', '%'.$value.'%')->orWhere('rfid_epc', 'like', '%'.strtoupper((string) $value).'%')))
            ->orderBy('serial_number')
            ->paginate($perPage);
    }

    public function find(string $id): RtiSerializedUnit
    {
        return RtiSerializedUnit::query()->with('type')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): RtiSerializedUnit
    {
        $type = $this->serializedType((string) $data['rti_container_type_id']);
        $this->assertFree((string) $data['serial_number'], $data['qr_code'] ?? null, $data['rfid_epc'] ?? null);

        return RtiSerializedUnit::query()->create($this->attributes($type, $data))->load('type');
    }

    /**
     * Batch of units with consecutive serial numbers (PREFIX-000001 ...) whose QR code equals the serial number.
     *
     * @param  array<string, mixed>  $data  rti_container_type_id, prefix, start, count, padding, warehouse_id, next_inspection_due_at, last_inspection_at
     * @return list<RtiSerializedUnit>
     */
    public function generateBatch(array $data): array
    {
        $count = (int) $data['count'];

        if ($count < 1 || $count > self::MAX_BATCH) {
            throw RtiRuleViolation::because('BATCH_SIZE_INVALID', ['max' => self::MAX_BATCH]);
        }

        $type = $this->serializedType((string) $data['rti_container_type_id']);
        $prefix = strtoupper(trim((string) ($data['prefix'] ?? $type->code)));
        $start = (int) ($data['start'] ?? 1);
        $padding = (int) ($data['padding'] ?? 6);
        $serials = [];

        for ($i = 0; $i < $count; $i++) {
            $serials[] = sprintf('%s-%0'.$padding.'d', $prefix, $start + $i);
        }

        $taken = RtiSerializedUnit::withTrashed()->where(fn ($query) => $query->whereIn('serial_number', $serials)->orWhereIn('qr_code', $serials))->pluck('serial_number')->all();

        if ($taken !== []) {
            throw RtiRuleViolation::because('SERIAL_EXISTS', ['serial_number' => $taken[0], 'conflicts' => count($taken)], 409);
        }

        return DB::transaction(function () use ($serials, $type, $data): array {
            $units = [];

            foreach ($serials as $serial) {
                $units[] = RtiSerializedUnit::query()->create($this->attributes($type, ['serial_number' => $serial, 'qr_code' => $serial] + $data));
            }

            return $units;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): RtiSerializedUnit
    {
        return DB::transaction(function () use ($id, $data): RtiSerializedUnit {
            $unit = RtiSerializedUnit::query()->lockForUpdate()->findOrFail($id);
            $type = RtiContainerType::query()->findOrFail($unit->rti_container_type_id);

            $this->assertFree($data['serial_number'] ?? $unit->serial_number, $data['qr_code'] ?? null, $data['rfid_epc'] ?? null, (string) $unit->getKey());

            if (isset($data['status'])) {
                $target = UnitStatus::from((string) $data['status']);

                if ($target->isOutside() || $unit->status->isOutside()) {
                    throw RtiRuleViolation::because('STATUS_MANAGED_BY_CUSTODY', ['serial_number' => $unit->serial_number]);
                }

                $this->lifecycle->assertCanTransition($unit->status, $target, $unit->serial_number);
            }

            $unit->update(array_filter($data, static fn ($value, $key): bool => in_array($key, ['serial_number', 'qr_code', 'rfid_epc', 'notes', 'status', 'current_warehouse_id', 'last_inspection_at', 'next_inspection_due_at', 'next_sanitation_due_at'], true), ARRAY_FILTER_USE_BOTH));

            if (isset($data['rfid_epc'])) {
                $unit->update(['rfid_epc' => strtoupper((string) $data['rfid_epc'])]);
            }

            return $unit->load('type');
        });
    }

    public function delete(string $id): void
    {
        $unit = RtiSerializedUnit::query()->findOrFail($id);

        if (RtiCustodyMovement::query()->where('rti_serialized_unit_id', $unit->getKey())->exists() || $unit->status->isOutside()) {
            throw RtiRuleViolation::because('UNIT_HAS_HISTORY', ['serial_number' => $unit->serial_number]);
        }

        $unit->delete();
    }

    /**
     * Unit found by the scanned code with its compliance state.
     *
     * @return array{unit: RtiSerializedUnit, can_dispatch: bool, block: ?string}
     */
    public function scan(string $code): array
    {
        $code = trim($code);
        $unit = RtiSerializedUnit::query()
            ->with('type')
            ->where(fn ($query) => $query->where('serial_number', $code)->orWhere('qr_code', $code)->orWhere('rfid_epc', strtoupper($code)))
            ->first();

        if ($unit === null) {
            throw RtiRuleViolation::because('UNIT_NOT_FOUND', ['code' => $code], 404);
        }

        $block = $unit->status->blocksDispatch() ? $unit->status->value : ($unit->status->isOutside() ? 'already_out' : null);

        if ($block === null && $unit->type->requires_periodic_inspection && ($unit->next_inspection_due_at === null || $unit->next_inspection_due_at->toDateString() < now()->toDateString())) {
            $block = 'inspection_overdue';
        }

        return ['unit' => $unit, 'can_dispatch' => $block === null, 'block' => $block];
    }

    /**
     * Full history of a unit: custody movements and sanitation / inspection cycles in chronological order, and the demurrage state of its open custody.
     *
     * @return array{unit: RtiSerializedUnit, events: list<array<string, mixed>>, demurrage: ?array<string, mixed>}
     */
    public function timeline(string $id): array
    {
        $unit = RtiSerializedUnit::query()->with('type')->findOrFail($id);
        $events = [];

        foreach (RtiCustodyMovement::query()->where('rti_serialized_unit_id', $unit->getKey())->orderBy('movement_date')->get() as $movement) {
            $events[] = [
                'kind' => 'movement',
                'at' => $movement->movement_date->toIso8601String(),
                'id' => (string) $movement->getKey(),
                'type' => $movement->movement_type->value,
                'number' => $movement->movement_number,
                'counterparty_type' => $movement->counterparty_type?->value,
                'counterparty_id' => $movement->counterparty_id,
                'contained_product_id' => $movement->contained_product_id,
                'hazard_class' => $movement->hazard_class,
                'allergen_flags' => $movement->allergen_flags ?? [],
                'notes' => $movement->notes,
            ];
        }

        foreach (RtiSanitationCycle::query()->where('rti_serialized_unit_id', $unit->getKey())->get() as $cycle) {
            $events[] = [
                'kind' => 'cycle',
                'at' => ($cycle->completed_at ?? $cycle->started_at ?? $cycle->created_at)?->toIso8601String(),
                'id' => (string) $cycle->getKey(),
                'type' => $cycle->cycle_type->value,
                'status' => $cycle->status->value,
                'certificate_number' => $cycle->certificate_number,
                'performed_by' => $cycle->performed_by,
                'previous_hazard_or_allergen' => $cycle->previous_hazard_or_allergen,
                'next_inspection_valid_until' => $cycle->next_inspection_valid_until?->toDateString(),
                'notes' => $cycle->notes,
            ];
        }

        usort($events, static fn (array $a, array $b): int => strcmp((string) $a['at'], (string) $b['at']));

        $open = RtiCustodyMovement::query()->where('rti_serialized_unit_id', $unit->getKey())->where('is_fully_closed', false)->whereIn('movement_type', CustodyBalanceProjector::openingTypes())->first();
        $demurrage = null;

        if ($open !== null) {
            $held = $this->math->daysHeld($open->movement_date, now());
            $demurrage = [
                'movement_number' => $open->movement_number,
                'since' => $open->movement_date->toDateString(),
                'days_held' => $held,
                'free_days' => $open->free_days_applied,
                'grace_days' => $open->grace_days_applied,
                'free_until' => $open->free_until_date?->toDateString(),
                'days_remaining' => $this->math->freeDaysRemaining($open->movement_date, $open->free_days_applied, now(), $open->grace_days_applied),
                'overdue_days' => $this->math->overdueDays($held, $open->free_days_applied, $open->grace_days_applied),
                'accrued' => $this->math->amount(1, $this->math->billableDays($held, $open->free_days_applied, $open->grace_days_applied, $open->demurrage_billed_days), $open->daily_demurrage_rate_applied),
                'daily_rate' => $open->daily_demurrage_rate_applied,
                'currency' => $open->currency,
            ];
        }

        $unbilled = RtiMovementAllocation::query()->whereNull('billing_id')->whereIn('outbound_movement_id', RtiCustodyMovement::query()->where('rti_serialized_unit_id', $unit->getKey())->select('id'))->count();

        return ['unit' => $unit, 'events' => $events, 'demurrage' => $demurrage === null && $unbilled === 0 ? null : ($demurrage ?? ['unbilled_allocations' => $unbilled])];
    }

    private function serializedType(string $id): RtiContainerType
    {
        $type = RtiContainerType::query()->find($id);

        if ($type === null) {
            throw RtiRuleViolation::because('TYPE_NOT_FOUND', [], 404);
        }

        if ($type->tracking_mode !== TrackingMode::Serialized) {
            throw RtiRuleViolation::because('TYPE_NOT_SERIALIZED', ['container_type' => $type->code]);
        }

        return $type;
    }

    private function assertFree(string $serial, ?string $qr, ?string $rfid, ?string $ignoreId = null): void
    {
        $query = RtiSerializedUnit::withTrashed()->when($ignoreId, fn ($q) => $q->where('id', '!=', $ignoreId));

        if ((clone $query)->where('serial_number', $serial)->exists()) {
            throw RtiRuleViolation::because('SERIAL_EXISTS', ['serial_number' => $serial], 409);
        }

        if ($qr !== null && $qr !== '' && (clone $query)->where('qr_code', $qr)->exists()) {
            throw RtiRuleViolation::because('QR_EXISTS', ['qr_code' => $qr], 409);
        }

        if ($rfid !== null && $rfid !== '' && (clone $query)->where('rfid_epc', strtoupper($rfid))->exists()) {
            throw RtiRuleViolation::because('RFID_EXISTS', ['rfid_epc' => strtoupper($rfid)], 409);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(RtiContainerType $type, array $data): array
    {
        $serial = (string) $data['serial_number'];
        $last = isset($data['last_inspection_at']) ? Carbon::parse((string) $data['last_inspection_at']) : null;
        $next = isset($data['next_inspection_due_at']) ? Carbon::parse((string) $data['next_inspection_due_at']) : ($last !== null && $type->inspection_interval_months !== null ? $last->copy()->addMonthsNoOverflow($type->inspection_interval_months) : null);
        $expired = $type->requires_periodic_inspection && ($next === null || $next->toDateString() < now()->toDateString());

        return [
            'rti_container_type_id' => $type->getKey(),
            'serial_number' => $serial,
            'qr_code' => ($data['qr_code'] ?? null) ?: $serial,
            'rfid_epc' => isset($data['rfid_epc']) && $data['rfid_epc'] !== '' ? strtoupper((string) $data['rfid_epc']) : null,
            'status' => $expired ? UnitStatus::InspectionExpired : UnitStatus::AvailableClean,
            'current_holder_type' => HolderType::Warehouse,
            'current_warehouse_id' => $data['warehouse_id'] ?? $data['current_warehouse_id'] ?? null,
            'last_inspection_at' => $last,
            'next_inspection_due_at' => $next?->toDateString(),
            'notes' => $data['notes'] ?? null,
        ];
    }
}
