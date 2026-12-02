<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

/**
 * The personnel office approves or rejects a correction request. An approval writes the manual punch.
 */
final readonly class ReviewAttendanceCorrectionCommand
{
    public function __construct(
        public string $correctionId,
        public bool $approve,
        public string $reviewerUserId,
        public ?string $rejectionReason = null,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
    ) {}
}
