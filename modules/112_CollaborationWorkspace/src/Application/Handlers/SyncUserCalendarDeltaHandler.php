<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\CollaborationWorkspace\Application\Calendar\CalendarSyncEngine;
use Modules\CollaborationWorkspace\Application\Commands\SyncUserCalendarDeltaCommand;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;

/**
 * Synchronises one binding inside the tenant of the company, so the queries of the sources and the mappings are all scoped to it.
 */
final class SyncUserCalendarDeltaHandler
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly CalendarSyncEngine $engine,
    ) {}

    /**
     * @return array{pushed: int, removed: int, pulled: int, echoes: int, failed: int, error: string|null}|null null when the binding or the company no longer exists
     */
    public function handle(SyncUserCalendarDeltaCommand $command): ?array
    {
        $tenant = Tenant::query()->find($command->tenantId);

        if ($tenant === null) {
            return null;
        }

        /** @var array{pushed: int, removed: int, pulled: int, echoes: int, failed: int, error: string|null}|null */
        return $this->tenants->runWithTenant($tenant, function () use ($command): ?array {
            $binding = CalendarSyncBinding::query()->find($command->bindingId);

            return $binding === null ? null : $this->engine->sync($binding);
        });
    }
}
