<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum ConnectionStatus: string
{
    case Never = 'never';
    case Ok = 'ok';
    case Failed = 'failed';
}
