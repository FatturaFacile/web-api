<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * How a parameter of a control plan is verified.
 */
enum CheckType: string
{
    use HasValues;

    case PASS_FAIL_VISUAL = 'pass_fail_visual';
    case QUANTITATIVE_MEASUREMENT = 'quantitative_measurement';
    case PHOTO_EVIDENCE = 'photo_evidence';
    case DOCUMENT_UPLOAD = 'document_upload';
}
