<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

/**
 * Store ECB euro reference rates (units of the currency per euro) for the conversion of the OSS and mail-order volumes.
 */
final readonly class ImportExchangeRatesCommand
{
    /**
     * @param  list<array{rate_date: string, currency: string, rate_per_eur: string}>  $rates
     */
    public function __construct(public array $rates, public ?string $actorUserId = null) {}
}
