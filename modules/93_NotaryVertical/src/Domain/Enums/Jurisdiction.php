<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Legal system of the office: Italian notary (L. 89/1913) or Swiss Latin-canton notary.
 */
enum Jurisdiction: string
{
    use HasValues;

    case IT = 'IT';
    case CH = 'CH';
}
