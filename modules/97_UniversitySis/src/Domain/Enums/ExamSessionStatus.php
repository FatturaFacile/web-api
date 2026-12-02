<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Status of an exam session (appello).
 */
enum ExamSessionStatus: string
{
    use HasValues;

    private const string LABEL_GROUP = 'SESSION_STATUS';

    case OpenBooking = 'open_booking';
    case ClosedBooking = 'closed_booking';
    case GradesPublished = 'grades_published';
    case MinutesClosedFeq = 'minutes_closed_feq';
}
