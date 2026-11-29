<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Bank account a movement goes through.
 */
enum LedgerAccount: string
{
    use HasValues;

    case DEDICATED_L147 = 'dedicated_l147';
    case KLIENTENGELD = 'klientengeld';
    case ORDINARY = 'ordinary';
}
