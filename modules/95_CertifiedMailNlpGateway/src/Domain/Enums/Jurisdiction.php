<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum Jurisdiction: string
{
    case Italy = 'IT';
    case Switzerland = 'CH';
}
