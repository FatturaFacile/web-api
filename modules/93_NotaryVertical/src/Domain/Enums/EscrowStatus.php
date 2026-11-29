<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * State of a price escrow deposit.
 */
enum EscrowStatus: string
{
    use HasValues;

    case HELD = 'held';
    case RELEASE_AUTHORIZED = 'release_authorized';
    case RELEASED = 'released';
}
