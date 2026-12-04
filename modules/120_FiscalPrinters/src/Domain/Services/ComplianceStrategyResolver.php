<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Services;

use Modules\FiscalPrinters\Domain\Contracts\PosFiscalComplianceStrategy;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * Picks the compliance strategy of the country of a device (the country of its store): IT for the Registratore Telematico, CH for the Swiss till.
 */
final class ComplianceStrategyResolver
{
    /** @var array<string, PosFiscalComplianceStrategy> */
    private array $strategies = [];

    /**
     * @param  iterable<PosFiscalComplianceStrategy>  $strategies
     */
    public function __construct(iterable $strategies)
    {
        foreach ($strategies as $strategy) {
            $this->strategies[$strategy->countryCode()] = $strategy;
        }
    }

    /**
     * @throws FiscalComplianceException
     */
    public function forCountry(string $countryCode): PosFiscalComplianceStrategy
    {
        return $this->strategies[strtoupper($countryCode)]
            ?? throw FiscalComplianceException::invalid('country_code', 'country_unsupported', ['country' => $countryCode]);
    }

    public function forDevice(FiscalPrinterDevice $device): PosFiscalComplianceStrategy
    {
        return $this->forCountry($device->country_code);
    }
}
