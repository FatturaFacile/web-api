<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\DebtAndLeasing\Application\Services\InstallmentStatusService;
use Throwable;

/**
 * Daily: loan and lease installments past their due date and still not posted become overdue.
 */
final class FlagOverdueInstallmentsCommand extends Command
{
    protected $signature = 'debt-leasing:flag-overdue {--as-of= : Flag as of this date (Y-m-d, default today)} {--tenant= : One company only}';

    protected $description = 'Flag the loan and lease installments that are overdue';

    public function handle(InstallmentStatusService $service, TenantContext $context): int
    {
        $asOf = (string) ($this->option('as-of') ?: now()->toDateString());
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $flagged = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $flagged += $context->runWithTenant($tenant, static fn (): int => $service->flagOverdue($asOf));
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($flagged.' installment(s) flagged overdue.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
