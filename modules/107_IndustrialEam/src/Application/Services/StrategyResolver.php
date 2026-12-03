<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Strategies\ChSuvaEkAsPrSGMacchineStrategy;
use Modules\IndustrialEam\Domain\Strategies\IndustrialSafetyMaintenanceStrategy;
use Modules\IndustrialEam\Domain\Strategies\ItDlgs81AllegatoVIMacchineInailStrategy;

/**
 * Picks the safety strategy of a jurisdiction; the default jurisdiction of a new asset follows the country of the company (Switzerland: SUVA / EKAS,
 * otherwise Italy: D.Lgs. 81/08).
 */
final class StrategyResolver
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    public function for(Jurisdiction $jurisdiction): IndustrialSafetyMaintenanceStrategy
    {
        return match ($jurisdiction) {
            Jurisdiction::ChSuva => new ChSuvaEkAsPrSGMacchineStrategy,
            Jurisdiction::ItDlgs81 => new ItDlgs81AllegatoVIMacchineInailStrategy,
        };
    }

    /**
     * @return list<IndustrialSafetyMaintenanceStrategy>
     */
    public function all(): array
    {
        return array_map($this->for(...), Jurisdiction::cases());
    }

    public function defaultJurisdiction(): Jurisdiction
    {
        return Jurisdiction::forCountry($this->tenantContext->getTenant()?->country);
    }
}
