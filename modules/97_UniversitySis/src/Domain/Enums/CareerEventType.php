<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Event of the career life cycle kept in the audit trail.
 */
enum CareerEventType: string
{
    use HasValues;

    private const string LABEL_GROUP = 'CAREER_EVENT';

    case PreEnrollment = 'pre_enrollment';
    case AdmissionRanked = 'admission_ranked';
    case Matriculation = 'matriculation';
    case AnnualRenewal = 'annual_renewal';
    case CourseSwitch = 'course_switch';
    case IncomingTransfer = 'incoming_transfer';
    case OutgoingTransfer = 'outgoing_transfer';
    case Suspension = 'suspension';
    case Resumption = 'resumption';
    case Withdrawal = 'withdrawal';
    case Graduation = 'graduation';
    case StatusChange = 'status_change';
}
