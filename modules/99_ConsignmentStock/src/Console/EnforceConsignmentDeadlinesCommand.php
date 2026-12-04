<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\ConsignmentStock\Application\Commands\EnforceStatutory365DaysConsignmentDeadlineCommand;
use Modules\ConsignmentStock\Application\Handlers\EnforceStatutoryDeadlineHandler;

/**
 * Daily run of the statutory deadline of the consignment stock (365 days, Art. 6 co. 2 lett. d DPR 633/1972, Art. 41-bis DL 331/1993), company by company.
 */
final class EnforceConsignmentDeadlinesCommand extends Command
{
    protected $signature = 'consignment-stock:enforce-deadlines {--tenant= : Only this tenant id}';

    protected $description = 'Alert 30 and 7 days before the consignment deadline and invoice the lots whose deadline has passed';

    public function handle(EnforceStatutoryDeadlineHandler $handler, TenantContext $context): int
    {
        $only = $this->option('tenant');
        $alerts = 0;
        $invoiced = 0;
        $failures = 0;

        Tenant::query()
            ->when(is_string($only) && $only !== '', static fn ($query) => $query->whereKey($only))
            ->each(function (Tenant $tenant) use ($handler, $context, &$alerts, &$invoiced, &$failures): void {
                $context->runWithTenant($tenant, function () use ($handler, &$alerts, &$invoiced, &$failures): void {
                    $summary = $handler->handle(new EnforceStatutory365DaysConsignmentDeadlineCommand);
                    $alerts += $summary['alerted_30'] + $summary['alerted_7'];
                    $invoiced += $summary['invoiced_lots'];
                    $failures += $summary['failures'];
                });
            });

        $this->info(sprintf('Alerts sent: %d, lots invoiced at the deadline: %d, failures: %d', $alerts, $invoiced, $failures));

        return $failures > 0 ? self::FAILURE : self::SUCCESS;
    }
}
