<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Kind of clinical visit.
 */
enum VisitType: string
{
    use HasValues;

    case AMBULATORY_VISIT = 'AMBULATORY_VISIT';
    case HOSPITALIZATION_COLIC_SURGERY = 'HOSPITALIZATION_COLIC_SURGERY';
    case LAMENESS_EXAM = 'LAMENESS_EXAM';
    case DENTISTRY = 'DENTISTRY';
    case PRE_PURCHASE_EXAM_PPE = 'PRE_PURCHASE_EXAM_PPE';
}
