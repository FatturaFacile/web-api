<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Commands;

/**
 * A machine stopped at the line: reported by scanning the QR tag of the asset or from the shop floor terminal.
 */
final readonly class ReportMachineBreakdownAndDispatchTechCommand
{
    public function __construct(
        public ?string $assetId,
        public ?string $assetTag,
        public ?string $failureDescription,
        public ?string $failureCode = null,
        public ?string $priority = null,
        public ?string $technicianId = null,
        public ?string $vendorId = null,
        public ?string $reporterId = null,
        public string $via = 'terminal',
    ) {}
}
