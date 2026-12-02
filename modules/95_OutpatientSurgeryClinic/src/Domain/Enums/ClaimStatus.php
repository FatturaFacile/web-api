<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of an insurance claim.
 */
enum ClaimStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case INVOICED = 'invoiced';
    case TRANSMITTED = 'transmitted';
    case ACCEPTED = 'accepted';
    case REJECTED = 'rejected';
}
