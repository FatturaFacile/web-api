<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Queries;

use Illuminate\Support\Collection;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

/**
 * The staging sandboxes cloned from one production tenant, newest first (purged ones included, so the administrator sees what expired).
 */
final class ListSandboxEnvironmentsQuery
{
    /**
     * @return Collection<int, SandboxEnvironment>
     */
    public function handle(string $sourceTenantId): Collection
    {
        return SandboxEnvironment::query()
            ->where('source_production_tenant_id', $sourceTenantId)
            ->where('environment_type', EnvironmentType::ClonedProductionSandbox->value)
            ->latest('created_at')
            ->limit(100)
            ->get();
    }
}
