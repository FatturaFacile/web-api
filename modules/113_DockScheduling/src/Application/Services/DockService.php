<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\DockScheduling\Domain\Enums\AppointmentStatus;
use Modules\DockScheduling\Exceptions\DockSchedulingException;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\LoadingDock;
use Modules\Inventory\Models\Warehouse;

/**
 * Loading docks of the warehouses: type, capacity, equipment, weekly operating hours and the rules of the slot calculation.
 */
final class DockService
{
    /**
     * @param  array{warehouse_id?: string|null, is_active?: bool|null}  $filters
     * @return Collection<int, LoadingDock>
     */
    public function all(array $filters = []): Collection
    {
        return LoadingDock::query()
            ->with('warehouse:id,name')
            ->when(! empty($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
            ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
            ->orderBy('warehouse_id')
            ->orderBy('code')
            ->get();
    }

    /**
     * Warehouses of the company a dock can be created in.
     *
     * @return list<array{id: string, name: string}>
     */
    public function warehouses(): array
    {
        return Warehouse::query()->orderBy('name')->get(['id', 'name'])->map(static fn (Warehouse $warehouse): array => ['id' => (string) $warehouse->id, 'name' => (string) $warehouse->name])->all();
    }

    public function find(string $id): LoadingDock
    {
        return LoadingDock::query()->with('warehouse:id,name')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): LoadingDock
    {
        $this->assertUniqueCode((string) $data['warehouse_id'], (string) $data['code'], null);

        $dock = new LoadingDock($this->attributes($data) + [
            'operating_hours' => (array) config('dock_scheduling.default_operating_hours'),
            'slot_calculation_rules' => (array) config('dock_scheduling.default_slot_rules'),
            'required_equipment' => [],
            'is_active' => true,
        ]);
        $dock->created_by = $userId;
        $dock->updated_by = $userId;
        $dock->save();

        return $this->find((string) $dock->id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(LoadingDock $dock, array $data, ?string $userId): LoadingDock
    {
        $warehouseId = (string) ($data['warehouse_id'] ?? $dock->warehouse_id);
        $code = (string) ($data['code'] ?? $dock->code);
        $this->assertUniqueCode($warehouseId, $code, (string) $dock->id);

        $dock->fill($this->attributes($data));
        $dock->updated_by = $userId;
        $dock->save();

        return $this->find((string) $dock->id);
    }

    public function delete(LoadingDock $dock, ?string $userId): void
    {
        $open = DockAppointment::query()
            ->where('loading_dock_id', $dock->id)
            ->whereIn('status', AppointmentStatus::slotHolding())
            ->where('scheduled_end_at', '>=', now())
            ->exists();

        if ($open) {
            throw DockSchedulingException::refuse('dock_has_open_appointments', 'The dock has appointments that are not completed yet.', ['code' => $dock->code], 409);
        }

        DB::transaction(function () use ($dock, $userId): void {
            $dock->deleted_by = $userId;
            $dock->save();
            $dock->delete();
        });
    }

    /**
     * Rules of the slot calculation of a dock over the defaults of the module.
     *
     * @return array<string, mixed>
     */
    public function rulesOf(?LoadingDock $dock): array
    {
        return array_replace((array) config('dock_scheduling.default_slot_rules'), array_filter((array) ($dock->slot_calculation_rules ?? []), static fn (mixed $value): bool => $value !== null));
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'warehouse_id', 'code', 'name', 'dock_type', 'hourly_capacity_pallets', 'max_vehicle_length_m', 'required_equipment', 'operating_hours',
            'slot_calculation_rules', 'is_active',
        ]));
    }

    private function assertUniqueCode(string $warehouseId, string $code, ?string $ignoreId): void
    {
        $exists = LoadingDock::query()
            ->where('warehouse_id', $warehouseId)
            ->where('code', $code)
            ->when($ignoreId !== null, static fn ($query) => $query->where('id', '!=', $ignoreId))
            ->exists();

        if ($exists) {
            throw DockSchedulingException::refuse('dock_code_taken', 'A dock with this code already exists in the warehouse.', ['code' => $code], 422);
        }
    }
}
