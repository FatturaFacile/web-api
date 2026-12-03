<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Support;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;

/**
 * Runs a callback inside the given company, whatever the active one is, so services that take a tenant id (contracts used
 * by listeners, queues and other modules) always read and write the right records.
 */
final class InTenant
{
    /**
     * @template TReturn
     *
     * @param  callable(): TReturn  $callback
     * @return TReturn
     */
    public static function run(string $tenantId, callable $callback): mixed
    {
        $context = app(TenantContext::class);

        if ($context->getTenantId() === $tenantId) {
            return $callback();
        }

        return $context->runWithTenant(Tenant::query()->findOrFail($tenantId), $callback);
    }
}
