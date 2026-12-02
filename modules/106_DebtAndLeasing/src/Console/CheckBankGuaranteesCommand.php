<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\DebtAndLeasing\Application\Commands\CheckBankGuaranteeExpiriesAndReleaseAlertsCommand;
use Modules\DebtAndLeasing\Application\Commands\CheckBankGuaranteeExpiriesAndReleaseAlertsHandler;
use Throwable;

/**
 * Daily check of the bank guarantees of every company (expiry, renewal notice, release requests, facility utilization).
 * A company that fails does not stop the others.
 */
final class CheckBankGuaranteesCommand extends Command
{
    protected $signature = 'debt-leasing:check-guarantees {--as-of= : Check as of this date (Y-m-d, default today)} {--tenant= : Check one company only}';

    protected $description = 'Raise the expiry, renewal and release alerts of the bank guarantees';

    public function handle(CheckBankGuaranteeExpiriesAndReleaseAlertsHandler $handler, TenantContext $context): int
    {
        $asOf = (string) ($this->option('as-of') ?: now()->toDateString());
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $alerts = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $summary = $context->runWithTenant($tenant, static fn (): array => $handler->handle(new CheckBankGuaranteeExpiriesAndReleaseAlertsCommand($asOf)));
                $alerts += $summary['alerts_created'];
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($alerts.' alert(s) raised.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
