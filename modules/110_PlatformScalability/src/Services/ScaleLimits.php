<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

use App\Models\Tenant;
use Modules\PlatformScalability\Models\ScalePlan;
use Modules\PlatformScalability\Support\TenantCache;

/**
 * The limits of a tenant: its own override row, else the global row of its plan code, else the built-in plan of config/scalability.php.
 * Resolved limits are cached per tenant (group "settings"); the ScalePlan and Tenant observers drop them on every change.
 */
final class ScaleLimits
{
    public const KEYS = ['api_requests_per_minute', 'api_requests_per_user_per_minute', 'concurrent_heavy_jobs', 'max_batch_rows', 'max_payload_kb', 'max_export_rows'];

    public function __construct(private readonly TenantCache $cache) {}

    /**
     * @return array{plan_code: string, api_requests_per_minute: int, api_requests_per_user_per_minute: int, concurrent_heavy_jobs: int, max_batch_rows: int, max_payload_kb: int, max_export_rows: int}
     */
    public function forTenant(string $tenantId): array
    {
        /** @var array{plan_code: string, api_requests_per_minute: int, api_requests_per_user_per_minute: int, concurrent_heavy_jobs: int, max_batch_rows: int, max_payload_kb: int, max_export_rows: int} */
        return $this->cache->remember($tenantId, 'settings', 'scale-limits', fn (): array => $this->resolve($tenantId));
    }

    /**
     * @return array{plan_code: string, api_requests_per_minute: int, api_requests_per_user_per_minute: int, concurrent_heavy_jobs: int, max_batch_rows: int, max_payload_kb: int, max_export_rows: int}
     */
    private function resolve(string $tenantId): array
    {
        $tenant = Tenant::query()->withoutGlobalScopes()->find($tenantId);
        $planCode = strtolower((string) ($tenant?->plan_code ?: 'default'));
        $plans = (array) config('scalability.plans', []);
        $limits = (array) ($plans[$planCode] ?? $plans['default'] ?? []);

        $global = ScalePlan::query()->withoutGlobalScopes()->whereNull('tenant_id')->where('plan_code', $planCode)->first();
        $own = ScalePlan::query()->withoutGlobalScopes()->where('tenant_id', $tenantId)->where('plan_code', $planCode)->first();

        foreach ([$global, $own] as $row) {
            if ($row instanceof ScalePlan) {
                foreach (self::KEYS as $key) {
                    $limits[$key] = (int) $row->getAttribute($key);
                }
            }
        }

        $resolved = ['plan_code' => $planCode];

        foreach (self::KEYS as $key) {
            $resolved[$key] = max(1, (int) ($limits[$key] ?? 1));
        }

        /** @var array{plan_code: string, api_requests_per_minute: int, api_requests_per_user_per_minute: int, concurrent_heavy_jobs: int, max_batch_rows: int, max_payload_kb: int, max_export_rows: int} $resolved */
        return $resolved;
    }
}
