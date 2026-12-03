<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Status of a learning agreement.
 */
enum MobilityStatus: string
{
    use HasValues;

    private const string LABEL_GROUP = 'MOBILITY_STATUS';

    case Draft = 'draft';
    case Submitted = 'submitted';
    case Approved = 'approved';
    case Rejected = 'rejected';
    case Ongoing = 'ongoing';
    case Completed = 'completed';
}
