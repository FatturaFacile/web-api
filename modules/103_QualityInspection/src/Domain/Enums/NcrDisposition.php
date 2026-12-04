<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Technical decision taken on the non-conforming goods.
 */
enum NcrDisposition: string
{
    use HasValues;

    case PENDING = 'pending';
    case USE_AS_IS = 'use_as_is';
    case REWORK = 'rework';
    case SCRAP = 'scrap';
    case RETURN_TO_VENDOR = 'return_to_vendor';
}
