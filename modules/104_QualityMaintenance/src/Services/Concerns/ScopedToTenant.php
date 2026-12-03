<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;

/**
 * Active company and id helpers of the quality-maintenance services.
 */
trait ScopedToTenant
{
    private function tenantId(): string
    {
        $tenantId = app(TenantContext::class)->getTenantId();
        abort_if($tenantId === null, 403, 'Missing or unresolvable tenant context');

        return (string) $tenantId;
    }

    private function uuidOrNull(?string $id): ?string
    {
        return $id !== null && Str::isUuid($id) ? $id : null;
    }
}
