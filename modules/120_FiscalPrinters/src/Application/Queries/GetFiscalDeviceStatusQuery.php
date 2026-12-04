<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Queries;

/**
 * Ask the device (or the cloud service) for its status and refresh what is stored.
 */
final readonly class GetFiscalDeviceStatusQuery
{
    public function __construct(public string $fiscalDeviceId) {}
}
