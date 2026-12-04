<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Queries;

/**
 * The ledger of the daily closures: filterable by date range, device and transmission status, paginated.
 */
final readonly class GetDailyCorrispettiviLedgerQuery
{
    public function __construct(
        public ?string $from = null,
        public ?string $to = null,
        public ?string $fiscalDeviceId = null,
        public ?string $transmissionStatus = null,
        public int $perPage = 25,
    ) {}
}
