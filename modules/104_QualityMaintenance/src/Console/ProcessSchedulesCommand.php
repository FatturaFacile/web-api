<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\QualityMaintenance\Services\ScheduleProcessor;
use Throwable;

/**
 * Opens, for every company, the preventive and predictive work orders that are due (by date or meter) and reports the overdue calibrations. A company that
 * fails does not stop the others. Scheduled daily.
 */
final class ProcessSchedulesCommand extends Command
{
    protected $signature = 'qmc:process-schedules {--tenant= : Process one company only} {--dry-run : Report what would be created without writing anything}';

    protected $description = 'Open the due maintenance work orders and report the overdue calibrations';

    public function handle(ScheduleProcessor $processor, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $failures = 0;

        foreach ($tenants as $tenant) {
            $context->setTenant($tenant);

            try {
                $result = $processor->process((bool) $this->option('dry-run'));

                if ($result['plans_due'] === 0 && $result['calibrations_overdue'] === 0) {
                    continue;
                }

                $this->info(sprintf(
                    '%s: %d plans due (%d by meter), %d work orders %s, %d skipped (already open), %d failed, %d calibrations overdue.',
                    $tenant->name,
                    $result['plans_due'],
                    $result['meter_triggered'],
                    $result['work_orders_created'],
                    $result['dry_run'] ? 'to create' : 'created',
                    $result['skipped_open_work_order'],
                    $result['failed'],
                    $result['calibrations_overdue'],
                ));
            } catch (Throwable $exception) {
                $failures++;
                $this->error("{$tenant->name}: {$exception->getMessage()}");
                report($exception);
            }
        }

        return $failures === 0 ? self::SUCCESS : self::FAILURE;
    }
}
