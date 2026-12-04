<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Enums;

/**
 * Where a fiscal receipt stands towards the device: `Simulated` when nothing reached a real printer, `Pending` when
 * the payload was handed to the local bridge and the printer has not confirmed it yet.
 */
enum EmissionTransmissionStatus: string
{
    case Pending = 'Pending';
    case Sent = 'Sent';
    case Simulated = 'Simulated';
    case Failed = 'Failed';

    public function isIssued(): bool
    {
        return in_array($this, [self::Sent, self::Simulated], true);
    }
}
