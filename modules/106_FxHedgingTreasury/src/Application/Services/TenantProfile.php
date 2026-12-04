<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;

/**
 * The active company seen by the treasury: its id, its reporting currency and its jurisdiction (CH or IT, from the country of the company).
 */
final readonly class TenantProfile
{
    public function __construct(private TenantContext $context) {}

    /**
     * @throws FxHedgingException tenant_missing
     */
    public function tenant(): Tenant
    {
        return $this->context->getTenant() ?? throw FxHedgingException::because('tenant_missing', [], 403);
    }

    public function tenantId(): string
    {
        return (string) $this->tenant()->getKey();
    }

    public function reportingCurrency(): string
    {
        $currency = (string) ($this->tenant()->default_currency ?? '');

        return $currency === '' ? 'EUR' : strtoupper($currency);
    }

    public function jurisdiction(): string
    {
        return strtoupper((string) ($this->tenant()->country ?? 'IT'));
    }
}
