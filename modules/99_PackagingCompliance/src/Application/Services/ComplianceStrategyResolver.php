<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\PackagingCompliance\Domain\Contracts\IEnvironmentalPackagingComplianceStrategy;
use Modules\PackagingCompliance\Domain\Services\ChVrgTarSwicoSensInobatLeergutStrategy;
use Modules\PackagingCompliance\Domain\Services\ItConaiContributoAmbientaleArt15CauzioniStrategy;
use Modules\PackagingCompliance\Domain\Services\PackagingWeightCalculator;

/**
 * Picks the compliance strategy of the fiscal country of the company (IT: CONAI and art. 15 deposits, CH: SWICO / SENS / INOBAT / VetroSwiss and art. 18 LIVA).
 */
final class ComplianceStrategyResolver
{
    public function __construct(private readonly TenantContext $tenantContext, private readonly PackagingWeightCalculator $calculator) {}

    public function forCountry(string $country): ?IEnvironmentalPackagingComplianceStrategy
    {
        return match (strtoupper($country)) {
            'IT' => new ItConaiContributoAmbientaleArt15CauzioniStrategy($this->calculator, (string) config('packaging_compliance.vat.IT', '22')),
            'CH' => new ChVrgTarSwicoSensInobatLeergutStrategy((string) config('packaging_compliance.vat.CH', '8.1')),
            default => null,
        };
    }

    /** The strategy of the active company, null when its country has no packaging rules (the module then adds nothing). */
    public function forTenant(?Tenant $tenant = null): ?IEnvironmentalPackagingComplianceStrategy
    {
        $tenant ??= $this->tenantContext->getTenant();

        return $tenant === null ? null : $this->forCountry((string) $tenant->country);
    }

    public function countryOf(?Tenant $tenant = null): string
    {
        $tenant ??= $this->tenantContext->getTenant();

        return strtoupper((string) ($tenant->country ?? 'IT'));
    }
}
