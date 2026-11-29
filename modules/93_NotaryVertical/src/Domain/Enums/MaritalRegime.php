<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Marital property regime of an appearing party.
 */
enum MaritalRegime: string
{
    use HasValues;

    case COMUNIONE = 'comunione';
    case SEPARAZIONE = 'separazione';
    case NOT_APPLICABLE = 'not_applicable';
}
