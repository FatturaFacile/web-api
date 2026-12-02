<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Status of the thesis and graduation workflow.
 */
enum ThesisStatus: string
{
    use HasValues;

    private const string LABEL_GROUP = 'THESIS_STATUS';

    case Requested = 'requested';
    case SupervisorApproved = 'supervisor_approved';
    case Deposited = 'deposited';
    case Scheduled = 'scheduled';
    case Graduated = 'graduated';
}
