<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Commands;

/**
 * Closes a pool booking with the odometer at the return and the damage check; a booking that was never started needs the odometer at
 * the start as well.
 */
final readonly class CompletePoolVehicleBookingCommand
{
    public function __construct(
        public string $bookingId,
        public int $endOdometerKm,
        public ?int $startOdometerKm = null,
        public ?string $damageCheckNotes = null,
    ) {}
}
