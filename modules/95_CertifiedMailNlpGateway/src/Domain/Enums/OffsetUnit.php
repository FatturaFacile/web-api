<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum OffsetUnit: string
{
    case Days = 'days';
    case Months = 'months';
}
