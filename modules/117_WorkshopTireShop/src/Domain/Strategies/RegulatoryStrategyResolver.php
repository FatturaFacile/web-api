<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Strategies;

use LogicException;
use Modules\WorkshopTireShop\Domain\Contracts\VehicleRegulatoryStrategy;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;

/**
 * Picks the regulatory strategy by country. Inspections follow the country of the vehicle; the invoice lines follow the country of the customer (the
 * regime of the sale), then the country of the company. An unknown country falls back to the company country, then to the default country.
 */
final class RegulatoryStrategyResolver
{
    /** @var array<string, VehicleRegulatoryStrategy> */
    private array $byCountry = [];

    /**
     * @param  iterable<VehicleRegulatoryStrategy>  $strategies
     */
    public function __construct(iterable $strategies, private readonly CountryCode $defaultCountry = CountryCode::CH)
    {
        foreach ($strategies as $strategy) {
            $this->byCountry[$strategy->country()->value] = $strategy;
        }
    }

    public function forCountry(?string $country, ?string $companyCountry = null): VehicleRegulatoryStrategy
    {
        foreach ([$country, $companyCountry, $this->defaultCountry->value] as $candidate) {
            $code = strtoupper(trim((string) $candidate));

            if ($code !== '' && isset($this->byCountry[$code])) {
                return $this->byCountry[$code];
            }
        }

        return $this->byCountry[$this->defaultCountry->value]
            ?? ($this->byCountry === [] ? throw new LogicException('No regulatory strategy is registered.') : array_values($this->byCountry)[0]);
    }

    public function forInspection(?string $vehicleCountry, ?string $companyCountry = null): VehicleRegulatoryStrategy
    {
        return $this->forCountry($vehicleCountry, $companyCountry);
    }

    public function forInvoicing(?string $customerCountry, ?string $companyCountry = null): VehicleRegulatoryStrategy
    {
        return $this->forCountry($customerCountry, $companyCountry);
    }
}
