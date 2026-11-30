<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum Direction: string
{
    case Inbound = 'inbound';
    case Outbound = 'outbound';
}
