<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * 6M categories of the Ishikawa diagram.
 */
enum FishboneCategory: string
{
    use HasValues;

    case MAN = 'man';
    case MACHINE = 'machine';
    case MATERIAL = 'material';
    case METHOD = 'method';
    case MEASUREMENT = 'measurement';
    case MOTHER_NATURE = 'mother_nature';
}
