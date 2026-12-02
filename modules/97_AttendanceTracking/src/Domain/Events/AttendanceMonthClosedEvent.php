<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Events;

/**
 * An employee's month was closed for payroll. The payroll modules (Mod 076 / 077) listen to it; the payload is also kept on the closure.
 */
final readonly class AttendanceMonthClosedEvent
{
    /**
     * @param  array<string, mixed>  $payload
     */
    public function __construct(
        public string $tenantId,
        public string $employeeId,
        public int $year,
        public int $month,
        public string $closureId,
        public array $payload,
    ) {}
}
