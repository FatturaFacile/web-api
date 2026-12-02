<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Approval status of an individual study plan.
 */
enum StudyPlanStatus: string
{
    use HasValues;

    private const string LABEL_GROUP = 'PLAN_STATUS';

    case Draft = 'draft';
    case Submitted = 'submitted';
    case Approved = 'approved';
    case Rejected = 'rejected';
}
