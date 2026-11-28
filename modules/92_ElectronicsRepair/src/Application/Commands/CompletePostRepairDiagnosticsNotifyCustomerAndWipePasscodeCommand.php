<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Commands;

/**
 * Closes the bench work of a ticket: post repair checklist, stock deduction of the fitted parts and the "ready for pickup" message. The
 * credentials stay on the ticket until pickup: the technician may still need them for the last checks, the wipe is the delivery command.
 */
final readonly class CompletePostRepairDiagnosticsNotifyCustomerAndWipePasscodeCommand
{
    /**
     * @param  array<string, mixed>  $results
     */
    public function __construct(
        public string $ticketId,
        public array $results,
        public ?int $batteryHealthPercent,
        public ?string $cosmeticNotes,
        public ?string $overrideReason,
        public ?string $actorId,
    ) {}
}
