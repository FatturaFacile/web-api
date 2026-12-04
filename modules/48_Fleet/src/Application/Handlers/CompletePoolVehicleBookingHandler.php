<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Handlers;

use Modules\Fleet\Application\Commands\CompletePoolVehicleBookingCommand;
use Modules\Fleet\Models\FleetPoolBooking;
use Modules\Fleet\Services\PoolBookingService;

/**
 * Completes a pool booking with the odometer at the return and the damage check.
 */
final readonly class CompletePoolVehicleBookingHandler
{
    public function __construct(private PoolBookingService $bookings) {}

    public function handle(CompletePoolVehicleBookingCommand $command): FleetPoolBooking
    {
        $booking = FleetPoolBooking::query()->findOrFail($command->bookingId);

        return $this->bookings->complete($booking, [
            'end_odometer_km' => $command->endOdometerKm,
            'start_odometer_km' => $command->startOdometerKm,
            'damage_check_notes' => $command->damageCheckNotes,
        ]);
    }
}
