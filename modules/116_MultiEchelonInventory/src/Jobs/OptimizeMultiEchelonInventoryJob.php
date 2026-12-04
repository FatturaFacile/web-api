<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\MultiEchelonInventory\Services\InventoryOptimizationRunner;

/**
 * Monthly recalculation of the inventory optimization of one company (scheduled for every active company, see routes/console.php).
 */
final class OptimizeMultiEchelonInventoryJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $timeout = 1800;

    public function __construct(public readonly string $tenantId, public readonly ?string $warehouseId = null)
    {
        $this->afterCommit();
    }

    public function handle(InventoryOptimizationRunner $runner, TenantContext $context): void
    {
        $tenant = Tenant::query()->whereKey($this->tenantId)->first();

        if ($tenant === null) {
            return;
        }

        $context->runWithTenant($tenant, fn (): array => $runner->run($this->warehouseId));
    }
}
