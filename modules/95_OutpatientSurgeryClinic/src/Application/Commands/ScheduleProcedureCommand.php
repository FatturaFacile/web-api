<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Book a surgical procedure: room, recovery bed, team and kit in one integrated booking.
 */
final readonly class ScheduleProcedureCommand
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public array $data,
        public ?string $userId,
    ) {}
}
