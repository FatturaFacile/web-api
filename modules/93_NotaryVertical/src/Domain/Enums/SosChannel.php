<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Authority an AML suspicious transaction report goes to.
 */
enum SosChannel: string
{
    use HasValues;

    case NONE = 'none';
    case UIF = 'uif';
    case MROS = 'mros';
}
