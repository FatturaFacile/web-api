<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\PagoPaEbillHub\Application\Services\DebtPositionService;
use Modules\PagoPaEbillHub\Application\Services\EbillHubSyncService;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * Daily upkeep of the hub for every company that uses it: the published debt positions whose validity is over expire, and the in-flight eBills are polled
 * (the fallback of the stalled ones runs). Safe to repeat.
 */
final class MaintainPagoPaEbillHubCommand extends Command
{
    protected $signature = 'pagopa-ebill:maintain {--tenant=* : Limit to these tenants}';

    protected $description = 'Expires the overdue pagoPA debt positions and synchronises the in-flight Swiss eBills';

    public function handle(TenantContext $tenantContext, DebtPositionService $positions, EbillHubSyncService $sync): int
    {
        $used = PagoPaIntermediaryConfig::withoutGlobalScopes()->whereNull('deleted_at')->pluck('tenant_id')
            ->merge(EbillBillerProfile::withoutGlobalScopes()->whereNull('deleted_at')->pluck('tenant_id'))
            ->filter()->unique()->all();

        $tenants = Tenant::query()
            ->where('status', 'active')
            ->where('is_maintenance', false)
            ->whereIn('id', $used)
            ->when($this->option('tenant'), fn ($query, $ids) => $query->whereIn('id', $ids))
            ->get();

        foreach ($tenants as $tenant) {
            $result = $tenantContext->runWithTenant($tenant, fn (): array => ['expired' => $positions->expireOverdue()] + $sync->syncCurrentTenant());
            $this->line("{$tenant->id}: {$result['expired']} expired, {$result['polled']} polled, {$result['applied']} applied, {$result['fallbacks']} fallbacks");
        }

        return self::SUCCESS;
    }
}
