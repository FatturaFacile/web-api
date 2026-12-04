<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Enums;

enum DeviceStatus: string
{
    case Online = 'Online';
    case Offline = 'Offline';
    case PaperOut = 'PaperOut';
    case FiscalMemoryNearFull = 'FiscalMemoryNearFull';
    case ZClosureRequired = 'ZClosureRequired';
    case Error = 'Error';

    /**
     * A device that can print a receipt right now.
     */
    public function canEmit(): bool
    {
        return in_array($this, [self::Online, self::FiscalMemoryNearFull], true);
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
