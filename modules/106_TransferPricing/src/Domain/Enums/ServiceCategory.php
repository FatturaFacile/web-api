<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Category of the intercompany service.
 */
enum ServiceCategory: string
{
    use HasValues;

    case MANAGEMENT_FEES = 'MANAGEMENT_FEES';
    case IT = 'IT';
    case HR = 'HR';
    case R_AND_D = 'R_AND_D';
    case ROYALTIES = 'ROYALTIES';
    case LOGISTICS = 'LOGISTICS';
    case COMMERCIAL = 'COMMERCIAL';
}
