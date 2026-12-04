<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\MultiEchelonInventory\Jobs\OptimizeMultiEchelonInventoryJob;
use Modules\MultiEchelonInventory\Services\InventoryOptimizationRunner;
use Throwable;

/**
 * Recalculates the inventory optimization (ABC x XYZ, seasonal indices, safety stock / ROP / EOQ, transfer suggestions) of every active company,
 * or of one with --tenant. The jobs are queued unless --sync runs them here.
 */
final class OptimizeMultiEchelonInventoryCommand extends Command
{
    protected $signature = 'inventory:optimize-multi-echelon {--tenant= : Recalculate one company only} {--sync : Run here instead of queueing one job per company}';

    protected $description = 'Recalculate the multi-echelon inventory optimization (ABC x XYZ, safety stock, transfer vs. buy) of every active company';

    public function handle(InventoryOptimizationRunner $runner, TenantContext $context): int
    {
        $tenants = Tenant::query()
            ->where('status', 'active')
            ->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))
            ->get();

        $failed = 0;
        foreach ($tenants as $tenant) {
            if (! $this->option('sync')) {
                OptimizeMultiEchelonInventoryJob::dispatch((string) $tenant->id);

                continue;
            }

            try {
                $summary = $context->runWithTenant($tenant, static fn (): array => $runner->run());
                $this->info($tenant->id.': '.$summary['classified'].' classification(s), '.$summary['calculated'].' parameter(s), '.$summary['transfer_suggestions'].' transfer suggestion(s).');
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($tenants->count().' company(ies) '.($this->option('sync') ? 'processed.' : 'queued.'));

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
