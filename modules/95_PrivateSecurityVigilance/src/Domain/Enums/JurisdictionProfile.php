<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Regulatory profile of a guard: Italy (DM 269/2010) or Switzerland (VSSU / CCL).
 */
enum JurisdictionProfile: string
{
    use HasValues;

    case IT_DM_269_2010 = 'IT_DM_269_2010';
    case CH_VSSU_CCL = 'CH_VSSU_CCL';
}
