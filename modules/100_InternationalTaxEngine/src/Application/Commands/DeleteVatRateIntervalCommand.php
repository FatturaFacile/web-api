<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

/**
 * Delete a rate interval of a company's own VAT code.
 */
final readonly class DeleteVatRateIntervalCommand
{
    public function __construct(public string $intervalId) {}
}
