<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Fee regime: Italian ISEE-U brackets with PagoPA, or Swiss semester fees with CIU/FHV and QR-bill.
 */
enum TuitionRegime: string
{
    use HasValues;

    private const string LABEL_GROUP = 'TUITION_REGIME';

    case ItIseeU = 'IT_ISEE_U';
    case ChCiuFhv = 'CH_CIU_FHV';
}
