<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Console\Command;
use Modules\IntellectualProperty\Application\Services\AgreementService;
use Modules\IntellectualProperty\Application\Services\DeadlineService;
use Throwable;

/**
 * Daily statutory deadline scan of every company: refreshes the status of the annuities and renewals (grace period, lapsed), raises the 90 / 60 / 30 day
 * alerts and expires the licensing agreements past their end date. A company that fails does not stop the others.
 */
final class CheckStatutoryDeadlinesCommand extends Command
{
    protected $signature = 'ip:check-statutory-deadlines {--tenant= : Scan one company only} {--date= : Run as of this day (Y-m-d), default today}';

    protected $description = 'Flag the 90/60/30 day IP deadline alerts and move overdue annuities into the grace period or to lapsed';

    public function handle(DeadlineService $deadlines, AgreementService $agreements, TenantContext $context): int
    {
        $today = $this->option('date') !== null ? CarbonImmutable::parse((string) $this->option('date')) : CarbonImmutable::today();
        $totals = ['refreshed' => 0, 'grace' => 0, 'lapsed' => 0, 'alerts' => 0, 'expired' => 0];
        $failed = 0;

        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();

        foreach ($tenants as $tenant) {
            try {
                $stats = $context->runWithTenant($tenant, static fn (): array => $deadlines->runDaily((string) $tenant->id, $today) + ['expired' => $agreements->expireDue($today)]);

                foreach ($totals as $key => $value) {
                    $totals[$key] = $value + (int) $stats[$key];
                }
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info(sprintf('%d status change(s), %d in grace period, %d lapsed, %d alert(s), %d agreement(s) expired.', $totals['refreshed'], $totals['grace'], $totals['lapsed'], $totals['alerts'], $totals['expired']));

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
