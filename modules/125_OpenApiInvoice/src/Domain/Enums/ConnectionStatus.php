<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Enums;

enum ConnectionStatus: string
{
    case Unknown = 'unknown';
    case Connected = 'connected';
    case Failed = 'failed';
}
