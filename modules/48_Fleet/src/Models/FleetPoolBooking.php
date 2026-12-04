<?php

declare(strict_types=1);

namespace Modules\Fleet\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\HumanResources\Models\Employee;

/**
 * A booking of a pool vehicle by an employee: the vehicle cannot be booked twice for overlapping periods, and the odometer at
 * start and at return follows the odometer timeline of the vehicle.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $vehicle_id
 * @property string $employee_id
 * @property Carbon $start_datetime
 * @property Carbon $end_datetime
 * @property int|null $start_odometer_km
 * @property int|null $end_odometer_km
 * @property string|null $purpose
 * @property string|null $damage_check_notes
 * @property string $status
 * @property Carbon|null $started_at
 * @property Carbon|null $completed_at
 */
final class FleetPoolBooking extends BaseEnterpriseModel
{
    protected $table = 'fleet_pool_bookings';

    protected function casts(): array
    {
        return [
            'start_datetime' => 'datetime',
            'end_datetime' => 'datetime',
            'start_odometer_km' => 'integer',
            'end_odometer_km' => 'integer',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<FleetVehicle, $this>
     */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(FleetVehicle::class, 'vehicle_id');
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
