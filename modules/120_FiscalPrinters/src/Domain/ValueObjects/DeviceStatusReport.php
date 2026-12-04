<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;

/**
 * The state a device reported: its operating status, the firmware, how full the fiscal memory is and whether a Z closure is due.
 */
final readonly class DeviceStatusReport
{
    public function __construct(
        public DeviceStatus $status,
        public ?string $firmwareVersion,
        public int $fiscalMemoryUsedPercent,
        public bool $paperOk,
        public bool $zClosureRequired,
    ) {}
}
