<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Country regime of the program: Italy (CFU, 30/110, ISEE-U, ANS-MUR) or Switzerland (ECTS, 1-6, CIU/FHV, SIUS).
 */
enum Jurisdiction: string
{
    use HasValues;

    private const string LABEL_GROUP = 'JURISDICTION';

    case It = 'IT';
    case Ch = 'CH';
}
