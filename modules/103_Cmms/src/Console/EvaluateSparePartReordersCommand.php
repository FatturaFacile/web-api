<?php

declare(strict_types=1);

namespace Modules\Cmms\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\Cmms\Application\Services\ReorderService;

/**
 * Daily check of the stock of the critical spare parts against their reorder points, company by company: one pending reorder request per product under its
 * threshold, with a notification to the maintenance and purchasing managers.
 */
final class EvaluateSparePartReordersCommand extends Command
{
    protected $signature = 'cmms:evaluate-spare-part-reorders {--tenant= : Only this tenant id}';

    protected $description = 'Raise the reorder requests of the spare parts that are under their reorder point';

    public function handle(ReorderService $reorders, TenantContext $context): int
    {
        $only = $this->option('tenant');
        $created = 0;

        Tenant::query()
            ->when(is_string($only) && $only !== '', static fn ($query) => $query->whereKey($only))
            ->each(function (Tenant $tenant) use ($reorders, $context, &$created): void {
                $context->runWithTenant($tenant, function () use ($reorders, &$created): void {
                    $created += count($reorders->evaluate());
                });
            });

        $this->info(sprintf('Reorder requests raised: %d', $created));

        return self::SUCCESS;
    }
}
