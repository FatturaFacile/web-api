<?php

declare(strict_types=1);

namespace Modules\Procurement\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Console\Command;
use Modules\Procurement\Models\GrIrClosingRun;
use Modules\Procurement\Services\GrIrPeriodClosingService;
use Throwable;

/**
 * Month-end GR/IR closing, tenant by tenant: accrues the goods received not invoiced of the period (by default the month
 * that just ended) and posts the pending reversals whose date has come. Running it again for a closed period changes
 * nothing.
 */
final class GrIrCloseCommand extends Command
{
    protected $signature = 'procurement:grir-close {--period= : Month to close (YYYY-MM), default the previous month} {--tenant= : Only this tenant id}';

    protected $description = 'Accrue the goods received not invoiced (GR/IR) of a month and reverse the accruals that are due';

    public function handle(GrIrPeriodClosingService $closing, TenantContext $context): int
    {
        $option = $this->option('period');

        try {
            $period = is_string($option) && $option !== ''
                ? CarbonImmutable::createFromFormat('!Y-m', $option)
                : CarbonImmutable::today()->subMonthNoOverflow();
        } catch (Throwable) {
            $period = false;
        }

        if (! $period instanceof CarbonImmutable) {
            $this->error('The period must be a month in the format YYYY-MM.');

            return self::INVALID;
        }

        $only = $this->option('tenant');
        $closed = 0;
        $reversed = 0;
        $failed = 0;

        Tenant::query()
            ->when(is_string($only) && $only !== '', static fn ($query) => $query->whereKey($only))
            ->each(function (Tenant $tenant) use ($closing, $context, $period, &$closed, &$reversed, &$failed): void {
                try {
                    $context->runWithTenant($tenant, function () use ($closing, $tenant, $period, &$closed, &$reversed): void {
                        $result = $closing->run((string) $tenant->id, $period);
                        $closed += $result['created'] ? 1 : 0;
                        // A closing run on the first day of the next period is reversed at once.
                        $reversed += $result['created'] && $result['run']->reversal_status === GrIrClosingRun::ReversalPosted ? 1 : 0;
                        $reversed += $closing->reverseAllDue((string) $tenant->id, CarbonImmutable::today());
                    });
                } catch (Throwable $exception) {
                    $failed++;
                    $this->error(sprintf('Tenant %s: %s', $tenant->id, $exception->getMessage()));
                }
            });

        $this->info(sprintf('Periods closed: %d, reversals posted: %d, tenants failed: %d', $closed, $reversed, $failed));

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
