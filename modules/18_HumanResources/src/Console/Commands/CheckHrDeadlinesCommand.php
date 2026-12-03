<?php

declare(strict_types=1);

namespace Modules\HumanResources\Console\Commands;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Console\Command;
use Modules\HumanResources\Services\HrDeadlineScanner;

/**
 * Daily scan of the HR deadlines: alerts HR and the line manager at 60, 30 and 7 days before the end of a fixed-term
 * contract, the end of a probation and the expiry of a residence permit.
 */
final class CheckHrDeadlinesCommand extends Command
{
    protected $signature = 'hr:check-contract-deadlines {--tenant= : Only this tenant id} {--date= : Run as of this day (Y-m-d), default today}';

    protected $description = 'Send the 60/30/7 day alerts of fixed-term contracts, probations and residence permits';

    public function handle(HrDeadlineScanner $scanner, TenantContext $tenants): int
    {
        $today = $this->option('date') !== null ? CarbonImmutable::parse((string) $this->option('date')) : CarbonImmutable::today();
        $sent = 0;

        Tenant::query()->when($this->option('tenant') !== null, fn ($query) => $query->whereKey((string) $this->option('tenant')))
            ->each(function (Tenant $tenant) use ($scanner, $tenants, $today, &$sent): void {
                $sent += (int) $tenants->runWithTenant($tenant, fn (): int => $scanner->scan((string) $tenant->id, $today));
            });

        $this->info("HR deadline alerts sent: {$sent}");

        return self::SUCCESS;
    }
}
