<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use App\Models\Tenant;
use Illuminate\Contracts\Events\ShouldHandleEventsAfterCommit;
use Illuminate\Database\Eloquent\Model;

/**
 * Deterministic, event driven invalidation: every committed write on a watched model (create, update, soft delete, restore, force delete) makes the cache
 * groups it feeds stale for the tenant that owns the row, or for everybody when the row is global. It runs after the transaction commits, so a rolled back
 * write never invalidates and a committed one is never served stale.
 */
final class CacheInvalidationObserver implements ShouldHandleEventsAfterCommit
{
    /**
     * @param  list<string>  $groups
     */
    public function __construct(private readonly TenantCache $cache, private readonly array $groups) {}

    public function saved(Model $model): void
    {
        $this->invalidate($model);
    }

    public function deleted(Model $model): void
    {
        $this->invalidate($model);
    }

    public function restored(Model $model): void
    {
        $this->invalidate($model);
    }

    public function forceDeleted(Model $model): void
    {
        $this->invalidate($model);
    }

    private function invalidate(Model $model): void
    {
        $tenantId = $model instanceof Tenant ? (string) $model->getKey() : $model->getAttribute('tenant_id');

        $this->cache->invalidateGroups(is_string($tenantId) && $tenantId !== '' ? $tenantId : null, $this->groups);
    }
}
