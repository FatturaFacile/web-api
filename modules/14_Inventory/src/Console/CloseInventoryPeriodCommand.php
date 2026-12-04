<?php

declare(strict_types=1);

namespace Modules\Inventory\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Services\InventoryPeriodClosingService;
use Throwable;

/**
 * Closes the inventory of a month for every tenant: every active warehouse not closed yet gets its valuation frozen and,
 * when the last one is closed, the closing journal is reconciled with the general ledger. Scheduled monthly for the
 * month just ended; idempotent (a warehouse already closed for the period is skipped).
 */
final class CloseInventoryPeriodCommand extends Command
{
    protected $signature = 'inventory:close-period
        {period? : Month to close as YYYY-MM (default: the previous month)}
        {--tenant=* : Limit to these tenants}
        {--warehouse=* : Limit to these warehouses}';

    protected $description = 'Closes the monthly inventory valuation of every warehouse and reconciles it with the general ledger';

    public function handle(TenantContext $tenantContext, InventoryPeriodClosingService $closings): int
    {
        $period = (string) ($this->argument('period') ?: InventoryPeriodClosingService::previousPeriod());
        $failed = false;

        try {
            InventoryPeriodClosingService::bounds($period);
        } catch (StockRuleViolation $violation) {
            $this->error($violation->getMessage());

            return self::INVALID;
        }

        $tenants = Tenant::query()->when($this->option('tenant'), fn ($query, $ids) => $query->whereIn('id', $ids))->get();

        foreach ($tenants as $tenant) {
            $tenantContext->runWithTenant($tenant, function () use ($tenant, $closings, $period, &$failed): void {
                try {
                    $warehouses = (array) $this->option('warehouse');
                    $made = $warehouses === []
                        ? $closings->closeAll($period, null)
                        : array_map(static fn (string $id) => $closings->close($id, $period, null), $warehouses);

                    $this->line("{$tenant->id}: {$period} closed for ".count($made).' warehouse(s)');
                } catch (Throwable $exception) {
                    $failed = true;
                    $this->error("{$tenant->id}: {$exception->getMessage()}");
                }
            });
        }

        return $failed ? self::FAILURE : self::SUCCESS;
    }
}
