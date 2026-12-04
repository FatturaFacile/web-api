<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Models\Tenant;
use Illuminate\Database\QueryException;
use Illuminate\Support\Facades\DB;
use Laravel\Sanctum\PersonalAccessToken;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Throwable;

/**
 * Removes what an environment holds: the rows of its tenants (every table), the tenants, the memberships, the persona users with their tokens and
 * sessions. The environment record stays, as `expired_purged`, with the counters of its life. Reset uses wipeData(), which empties only the tables a clone
 * fills and keeps the tenants, the memberships and the sink-hole log.
 */
final class SandboxTeardown
{
    public function __construct(private readonly SandboxDataPurger $purger, private readonly TenantTableCatalog $catalog, private readonly SandboxContext $sandbox) {}

    /**
     * Empties the tables a clone fills, for every tenant of the environment.
     *
     * @return int rows deleted
     */
    public function wipeData(SandboxEnvironment $environment): int
    {
        $environment->validateNotProduction();
        $keep = array_values(array_diff(
            array_column($this->catalog->tables(), 'name'),
            array_column($this->catalog->cloneable(), 'name'),
        ));
        $rows = 0;

        foreach ($environment->tenantIds() as $tenantId) {
            $rows += $this->purger->purge($tenantId, $keep)['rows'];
        }

        return $rows;
    }

    /**
     * Deletes the environment for good: data, tenants, persona users. Idempotent.
     */
    public function teardown(SandboxEnvironment $environment): void
    {
        $environment->validateNotProduction();
        $tenantIds = $environment->tenantIds();
        $retained = [];
        $intercepted = (int) DB::table('sandbox_outbound_sinkhole_logs')->whereIn('tenant_id', $tenantIds)->count();

        foreach ($tenantIds as $tenantId) {
            $this->purger->purge($tenantId);
            DB::table('tenant_user')->where('tenant_id', $tenantId)->delete();
            foreach (Tenant::withTrashed()->whereKey($tenantId)->get() as $tenant) {
                if (! SandboxContext::isSandboxTenant($tenant)) {
                    continue;
                }

                try {
                    DB::transaction(static fn () => $tenant->forceDelete());
                } catch (QueryException) {
                    // The tamper evident audit trail keeps rows that point to the tenant and cannot be deleted: the tenant row stays, soft deleted and inactive, with no data and no member.
                    // A fresh instance: the failed forceDelete() left the flag of the first one set.
                    $retainedTenant = Tenant::withTrashed()->findOrFail($tenantId);
                    $retainedTenant->forceFill(['status' => 'inactive'])->save();
                    $retainedTenant->delete();
                    $retained[] = $tenantId;
                }
            }
        }

        $this->deletePersonas($environment);

        $environment->forceFill(['metadata' => [...(array) $environment->metadata, 'intercepted_total' => $intercepted, 'personas' => [], 'tenants_retained_for_audit' => $retained]]);
        $environment->markExpiredPurged();
        $this->sandbox->forget();
    }

    private function deletePersonas(SandboxEnvironment $environment): void
    {
        $userIds = array_values(array_filter(array_column((array) ($environment->metadata['personas'] ?? []), 'user_id'), 'is_string'));

        if ($userIds === []) {
            return;
        }

        try {
            PersonalAccessToken::query()->where('tokenable_type', 'App\\Models\\User')->whereIn('tokenable_id', $userIds)->delete();
            DB::table('sessions')->whereIn('user_id', $userIds)->delete();
        } catch (Throwable) {
            // The session table is optional (cookie or array drivers).
        }

        DB::table('users')->whereIn('id', $userIds)->where('email', 'like', '%@'.config('sandbox_demo.persona_email_domain'))->delete();
    }
}
