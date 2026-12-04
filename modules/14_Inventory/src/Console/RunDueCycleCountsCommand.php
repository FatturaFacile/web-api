<?php

declare(strict_types=1);

namespace Modules\Inventory\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\Inventory\Services\CycleCountPlanService;

/**
 * Opens the count session of every active cycle count plan that is due, for every tenant (FatturaFacile#159).
 * Idempotent: a plan whose previous session is still open, or that is not due, is skipped.
 */
final class RunDueCycleCountsCommand extends Command
{
    protected $signature = 'inventory:run-due-cycle-counts {--tenant=* : Limit to these tenants}';

    protected $description = 'Opens the scheduled cycle count sessions that are due, for every tenant';

    public function handle(TenantContext $tenantContext, CycleCountPlanService $plans): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), fn ($query, $ids) => $query->whereIn('id', $ids))->get();

        foreach ($tenants as $tenant) {
            $tenantContext->runWithTenant($tenant, function () use ($tenant, $plans): void {
                $this->line("{$tenant->id}: {$plans->runDue()} cycle count sessions opened");
            });
        }

        return self::SUCCESS;
    }
}
