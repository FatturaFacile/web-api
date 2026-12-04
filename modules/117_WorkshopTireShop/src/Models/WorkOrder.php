<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;

/**
 * WorkshopWorkOrder: intake, schedule on a bay, labour and part lines, courtesy car and the link to the stored tire set of a vehicle.
 *
 * @property string $order_number
 * @property string $vehicle_id
 * @property string|null $customer_id
 * @property string|null $bay_id
 * @property BayType $service_kind
 * @property CarbonInterface|null $scheduled_start
 * @property CarbonInterface|null $scheduled_end
 * @property int|null $intake_mileage_km
 * @property int|null $fuel_level_percentage
 * @property list<array<string, mixed>>|null $walkaround_damage_json
 * @property string|null $courtesy_car_vehicle_id
 * @property list<array<string, mixed>>|null $technician_time_logs_json
 * @property string|null $linked_tire_deposit_id
 * @property WorkOrderStatus $status
 * @property string $country_code
 * @property string $currency
 * @property string|null $invoice_id
 * @property string|null $invoice_number
 * @property CarbonInterface|null $invoiced_at
 * @property string|null $notes
 * @property string|null $created_by
 */
final class WorkOrder extends BaseEnterpriseModel
{
    protected $table = 'wts_work_orders';

    protected function casts(): array
    {
        return [
            'service_kind' => BayType::class,
            'status' => WorkOrderStatus::class,
            'scheduled_start' => 'datetime',
            'scheduled_end' => 'datetime',
            'invoiced_at' => 'datetime',
            'walkaround_damage_json' => 'array',
            'technician_time_logs_json' => 'array',
            'intake_mileage_km' => 'integer',
            'fuel_level_percentage' => 'integer',
        ];
    }

    /** @return BelongsTo<Vehicle, $this> */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(Vehicle::class, 'vehicle_id');
    }

    /** @return BelongsTo<Vehicle, $this> */
    public function courtesyCar(): BelongsTo
    {
        return $this->belongsTo(Vehicle::class, 'courtesy_car_vehicle_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return BelongsTo<TireDeposit, $this> */
    public function tireDeposit(): BelongsTo
    {
        return $this->belongsTo(TireDeposit::class, 'linked_tire_deposit_id');
    }

    /** @return HasMany<WorkOrderLaborLine, $this> */
    public function laborLines(): HasMany
    {
        return $this->hasMany(WorkOrderLaborLine::class, 'work_order_id')->orderBy('position');
    }

    /** @return HasMany<WorkOrderPartLine, $this> */
    public function partLines(): HasMany
    {
        return $this->hasMany(WorkOrderPartLine::class, 'work_order_id')->orderBy('position');
    }
}
