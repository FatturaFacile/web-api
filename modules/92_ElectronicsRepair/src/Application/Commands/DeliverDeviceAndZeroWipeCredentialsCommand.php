<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Commands;

/**
 * Hands the device back: irreversibly wipes the PIN and the pattern, returns the loaner and closes the ticket.
 */
final readonly class DeliverDeviceAndZeroWipeCredentialsCommand
{
    public function __construct(
        public string $ticketId,
        public ?string $invoiceId,
        public ?string $actorId,
    ) {}
}
