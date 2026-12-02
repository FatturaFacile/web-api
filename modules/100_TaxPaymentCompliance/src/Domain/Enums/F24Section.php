<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Enums;

use Modules\TaxPaymentCompliance\Domain\Enums\Concerns\HasValues;

enum F24Section: string
{
    use HasValues;

    case Erario = 'erario';
    case Inps = 'inps';
    case Regioni = 'regioni';
    case ImuAndLocalTaxes = 'imu_local';
    case Inail = 'inail';
}
