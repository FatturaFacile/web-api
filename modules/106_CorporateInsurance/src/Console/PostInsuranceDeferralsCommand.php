<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Console\Command;
use Modules\CorporateInsurance\Application\Services\DeferralService;
use Throwable;

/**
 * Monthly or year-end closing batch of the premium competence plans: posts the pending months up to the date for every company (or one), one journal
 * entry per month, each month once. A company that fails does not stop the others. It is a command to run from the scheduler of the installation
 * (monthly, at the year end) or by hand; the API endpoint POST /api/v1/corporate-insurance/deferrals/post-accounting-entries does the same on demand.
 */
final class PostInsuranceDeferralsCommand extends Command
{
    protected $signature = 'insurance:post-deferrals {--as-of= : Post up to this date (Y-m-d, default the end of the previous month)} {--tenant= : Post one company only}';

    protected $description = 'Post the pending months of the insurance premium competence plans (risconti attivi) to the General Ledger';

    public function handle(DeferralService $service, TenantContext $context): int
    {
        $asOf = $this->option('as-of') ? CarbonImmutable::parse((string) $this->option('as-of')) : CarbonImmutable::today()->subMonthNoOverflow()->endOfMonth();
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $months = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $summary = $context->runWithTenant($tenant, static fn (): array => $service->post(null, $asOf, null, null));
                $months += $summary['posted'];
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info("Posted {$months} months up to {$asOf->toDateString()}".($failed > 0 ? ", {$failed} companies failed" : '').'.');

        return $failed > 0 ? self::FAILURE : self::SUCCESS;
    }
}
