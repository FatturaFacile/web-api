<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * How a prerequisite course gates another: the exam must be passed, or the course only has to be attended.
 */
enum PrerequisiteRule: string
{
    use HasValues;

    private const string LABEL_GROUP = 'PREREQ_RULE';

    case BlockingPass = 'blocking_pass';
    case AttendanceOnly = 'attendance_only';
}
