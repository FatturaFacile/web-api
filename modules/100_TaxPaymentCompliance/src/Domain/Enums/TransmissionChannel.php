<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Enums;

use Modules\TaxPaymentCompliance\Domain\Enums\Concerns\HasValues;

enum TransmissionChannel: string
{
    use HasValues;

    case CbiHomeBanking = 'cbi_home_banking';
    case AdeF24Entratel = 'ade_f24_entratel';
}
