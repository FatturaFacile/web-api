<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a country file dossier.
 */
enum DossierStatus: string
{
    use HasValues;

    case GENERATED = 'GENERATED';
    case VERIFIED = 'VERIFIED';
    case LOCKED = 'LOCKED';
}
