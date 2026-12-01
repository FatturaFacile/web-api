<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Settle (liquidate) the collected fees of a doctor.
 */
final readonly class SettleDoctorFeesCommand
{
    public function __construct(
        public string $staffMemberId,
        public ?string $userId,
    ) {}
}
