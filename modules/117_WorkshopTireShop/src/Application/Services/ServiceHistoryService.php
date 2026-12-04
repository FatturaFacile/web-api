<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\WorkshopTireShop\Models\ServiceHistoryEntry;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * The digital service book of a vehicle: a timeline of the work done, the installed parts with their batch and lot numbers, the recalls and the next
 * deadlines. Entries are appended by hand and by the invoice conversion of a work order.
 */
final class ServiceHistoryService
{
    /**
     * @return LengthAwarePaginator<int, ServiceHistoryEntry>
     */
    public function paginate(string $vehicleId, int $perPage): LengthAwarePaginator
    {
        Vehicle::query()->findOrFail($vehicleId);

        return ServiceHistoryEntry::query()->where('vehicle_id', $vehicleId)->orderByDesc('entry_date')->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function add(string $vehicleId, array $data, ?string $userId): ServiceHistoryEntry
    {
        return DB::transaction(function () use ($vehicleId, $data, $userId): ServiceHistoryEntry {
            $vehicle = Vehicle::query()->lockForUpdate()->findOrFail($vehicleId);

            if (isset($data['work_order_id'])) {
                WorkOrder::query()->where('vehicle_id', $vehicle->id)->findOrFail((string) $data['work_order_id']);
            }

            $entry = new ServiceHistoryEntry;
            $entry->fill([
                'vehicle_id' => (string) $vehicle->id,
                'entry_date' => $data['entry_date'] ?? CarbonImmutable::today()->toDateString(),
                'mileage_km' => $data['mileage_km'] ?? null,
                'entry_type' => $data['entry_type'] ?? 'service',
                'work_order_id' => $data['work_order_id'] ?? null,
                'parts_json' => $data['parts'] ?? null,
                'batch_lots_json' => $data['batch_lots'] ?? null,
                'technician_notes' => $data['technician_notes'] ?? null,
                'next_deadlines_json' => $data['next_deadlines'] ?? null,
                'created_by' => $userId,
            ]);
            $entry->save();

            if ($entry->mileage_km !== null && $entry->mileage_km > (int) $vehicle->current_mileage_km) {
                $vehicle->current_mileage_km = $entry->mileage_km;
                $vehicle->save();
            }

            return $entry->refresh();
        });
    }
}
