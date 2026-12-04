<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Handlers;

use Modules\Fleet\Application\Commands\BookPoolVehicleCommand;
use Modules\Fleet\Models\FleetPoolBooking;
use Modules\Fleet\Services\PoolBookingService;

/**
 * Books a pool vehicle (no double booking of overlapping periods).
 */
final readonly class BookPoolVehicleHandler
{
    public function __construct(private PoolBookingService $bookings) {}

    public function handle(BookPoolVehicleCommand $command): FleetPoolBooking
    {
        return $this->bookings->book($command->tenantId, [
            'vehicle_id' => $command->vehicleId,
            'employee_id' => $command->employeeId,
            'start_datetime' => $command->startDatetime,
            'end_datetime' => $command->endDatetime,
            'purpose' => $command->purpose,
        ]);
    }
}
