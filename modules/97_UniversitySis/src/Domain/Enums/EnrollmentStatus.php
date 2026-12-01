<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Status of a student career.
 */
enum EnrollmentStatus: string
{
    use HasValues;

    private const string LABEL_GROUP = 'ENROLLMENT';

    case PreEnrolled = 'pre_enrolled';
    case AdmissionRanked = 'admission_ranked';
    case ActiveInCourse = 'active_in_course';
    case OutOfCourse = 'out_of_course';
    case Repeating = 'repeating';
    case Transferred = 'transferred';
    case Suspended = 'suspended';
    case Withdrawn = 'withdrawn';
    case Graduated = 'graduated';
}
