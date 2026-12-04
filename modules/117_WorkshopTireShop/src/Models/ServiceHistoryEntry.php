<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\WorkshopTireShop\Domain\Enums\ServiceEntryType;

/**
 * VehicleServiceHistoryEntry: one entry of the digital service book (work done, installed spare parts, batch and lot numbers, recalls and next deadlines).
 *
 * @property string $vehicle_id
 * @property CarbonInterface $entry_date
 * @property int|null $mileage_km
 * @property ServiceEntryType $entry_type
 * @property string|null $work_order_id
 * @property list<array<string, mixed>>|null $parts_json
 * @property list<array<string, mixed>>|null $batch_lots_json
 * @property string|null $technician_notes
 * @property array<string, mixed>|null $next_deadlines_json
 * @property string|null $created_by
 */
final class ServiceHistoryEntry extends BaseEnterpriseModel
{
    protected $table = 'wts_service_history';

    protected function casts(): array
    {
        return [
            'entry_date' => 'date',
            'entry_type' => ServiceEntryType::class,
            'parts_json' => 'array',
            'batch_lots_json' => 'array',
            'next_deadlines_json' => 'array',
            'mileage_km' => 'integer',
        ];
    }

    /** @return BelongsTo<Vehicle, $this> */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(Vehicle::class, 'vehicle_id');
    }
}
