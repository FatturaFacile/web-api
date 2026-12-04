<?php

declare(strict_types=1);

namespace Modules\Fleet\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\Fleet\Services\DeadlineAlertService;
use Throwable;

/**
 * Evaluates the compliance deadlines (60 / 30 / 7 days and overdue) and the lease mileage caps of every company and sends the alerts.
 * A company that fails does not stop the others; a stage of a deadline is alerted once.
 */
final class EvaluateFleetDeadlinesCommand extends Command
{
    protected $signature = 'fleet:evaluate-deadlines {--tenant= : Evaluate one company only}';

    protected $description = 'Alert the fleet compliance deadlines at 60, 30 and 7 days and when overdue, and the lease mileage caps that are exceeded';

    public function handle(DeadlineAlertService $alerts, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $sent = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $result = $context->runWithTenant($tenant, static fn (): array => $alerts->evaluate((string) $tenant->id));
                $sent += $result['deadline_alerts'] + $result['lease_cap_alerts'];
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($sent.' fleet alert(s) sent.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
