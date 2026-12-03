<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Support;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;

/**
 * Queue jobs run outside a request: this runs a callback under the tenant of the operation so every query and model write is scoped.
 */
trait RunsInTenant
{
    /**
     * @template TReturn
     *
     * @param  callable(): TReturn  $callback
     * @return TReturn|null
     */
    protected function inTenant(string $tenantId, callable $callback): mixed
    {
        $tenant = Tenant::query()->find($tenantId);

        if ($tenant === null) {
            return null;
        }

        return app(TenantContext::class)->runWithTenant($tenant, $callback);
    }
}
