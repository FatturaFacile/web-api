<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Log an implanted device from its UDI barcode and deduct the stock.
 */
final readonly class LogImplantCommand
{
    public function __construct(
        public string $procedureId,
        public string $barcode,
        public int $quantity,
        public ?string $deviceName,
        public ?string $manufacturer,
        public ?string $userId,
    ) {}
}
