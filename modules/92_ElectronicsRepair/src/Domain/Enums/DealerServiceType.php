<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Level 3 board repair a partner shop sends in.
 */
enum DealerServiceType: string
{
    use ListsValues;

    case CPU_REBALLING = 'CPU_REBALLING';
    case TRISTAR_HYDRA_IC = 'TRISTAR_HYDRA_IC';
    case NAND_DATA_RECOVERY = 'NAND_DATA_RECOVERY';
    case BGA_MICROSOLDERING = 'BGA_MICROSOLDERING';
    case OTHER = 'OTHER';
}
