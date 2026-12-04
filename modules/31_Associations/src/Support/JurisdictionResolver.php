<?php

declare(strict_types=1);

namespace Modules\Associations\Support;

use App\Services\Tenancy\TenantContext;
use Modules\Associations\Enums\NonProfitJurisdiction;
use Modules\Associations\Models\AssociationSetting;

/**
 * The jurisdiction of the association: the one set in its settings, otherwise the country of the company (Switzerland for CH, Italy for anything else).
 */
final class JurisdictionResolver
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    public function current(): NonProfitJurisdiction
    {
        $configured = AssociationSetting::current()->jurisdiction;

        if (is_string($configured) && $configured !== '') {
            return NonProfitJurisdiction::from(strtoupper($configured));
        }

        return strtoupper((string) $this->tenantContext->getTenant()?->country) === 'CH' ? NonProfitJurisdiction::Switzerland : NonProfitJurisdiction::Italy;
    }
}
