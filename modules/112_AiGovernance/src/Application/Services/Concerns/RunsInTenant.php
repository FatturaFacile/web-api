<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services\Concerns;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;

/**
 * Runs a piece of work with the tenant context of a company (queue workers, seeders and the gateway have no HTTP middleware that sets it).
 */
trait RunsInTenant
{
    /**
     * @template TReturn
     *
     * @param  callable(): TReturn  $callback
     * @return TReturn
     */
    protected function inTenant(string $tenantId, callable $callback): mixed
    {
        $context = app(TenantContext::class);

        if ($context->isExplicit() && $context->getTenantId() === $tenantId) {
            return $callback();
        }

        return $context->runWithTenant(Tenant::query()->findOrFail($tenantId), $callback);
    }
}
