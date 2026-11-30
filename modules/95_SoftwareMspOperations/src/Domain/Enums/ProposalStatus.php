<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * State of a renewal proposal of a prepaid-hours contract.
 */
enum ProposalStatus: string
{
    use HasValues;

    case PROPOSED = 'proposed';
    case ACCEPTED = 'accepted';
    case DISMISSED = 'dismissed';
}
