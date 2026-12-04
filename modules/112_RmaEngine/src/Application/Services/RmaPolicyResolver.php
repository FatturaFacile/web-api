<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use Modules\RmaEngine\Domain\Enums\FiscalCountry;
use Modules\RmaEngine\Models\RmaPolicy;

/**
 * The return policy that applies to a legal entity: its own policy, else the company wide one (no legal entity), else the built-in defaults.
 */
final class RmaPolicyResolver
{
    public function for(string $tenantId, ?string $legalEntityId): RmaPolicy
    {
        $policies = RmaPolicy::query()->where('tenant_id', $tenantId)->where('is_active', true)->get();
        $own = $legalEntityId === null ? null : $policies->firstWhere('legal_entity_id', $legalEntityId);
        $shared = $policies->first(static fn (RmaPolicy $policy): bool => $policy->legal_entity_id === null);

        return $own ?? $shared ?? $this->defaults($tenantId);
    }

    private function defaults(string $tenantId): RmaPolicy
    {
        return new RmaPolicy([
            'tenant_id' => $tenantId,
            'fiscal_country' => FiscalCountry::IT,
            'return_window_days' => 30,
            'warranty_months' => 24,
            'restocking_fee_percent' => '0.00',
            'default_carrier_code' => null,
            'require_lot_match' => true,
            'is_active' => true,
        ]);
    }
}
