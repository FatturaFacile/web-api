<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Decision of the student on a published grade.
 */
enum StudentDecision: string
{
    use HasValues;

    private const string LABEL_GROUP = 'STUDENT_DECISION';

    case Pending = 'pending';
    case Accepted = 'accepted';
    case Rejected = 'rejected';
    case AutoAcceptedSilentConsent = 'auto_accepted_silent_consent';
}
