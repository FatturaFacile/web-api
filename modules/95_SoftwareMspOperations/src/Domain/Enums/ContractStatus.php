<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a prepaid-hours (Monte Ore) service contract.
 */
enum ContractStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case ACTIVE = 'active';
    case DEPLETED = 'depleted';
    case EXPIRED = 'expired';
    case CANCELLED = 'cancelled';
}
