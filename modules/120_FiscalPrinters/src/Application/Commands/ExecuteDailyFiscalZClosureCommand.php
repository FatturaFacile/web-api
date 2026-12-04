<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Commands;

/**
 * Close the fiscal day of a device (Z report). Without a date the day is today on the wall clock of the company.
 */
final readonly class ExecuteDailyFiscalZClosureCommand
{
    public function __construct(
        public string $fiscalDeviceId,
        public ?string $closureDate = null,
        public ?string $userId = null,
    ) {}
}
