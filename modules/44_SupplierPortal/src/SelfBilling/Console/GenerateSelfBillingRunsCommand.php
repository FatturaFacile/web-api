<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Console;

use App\Exceptions\BusinessRuleException;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Console\Command;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingAgreementService;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingRunService;

/**
 * Daily self-billing: expires the agreements whose validity ended, then generates the run of every active recurring
 * agreement that is due. Runs are generated (numbered, artefacts stored), never issued: a person issues them. With
 * --dry-run nothing is written and the totals of what would be billed are printed.
 */
final class GenerateSelfBillingRunsCommand extends Command
{
    protected $signature = 'self-billing:generate-runs {--tenant= : Only this tenant id} {--agreement= : Only this agreement id} {--date= : Run as of this date (Y-m-d), default today} {--dry-run : Show what would be billed without writing}';

    protected $description = 'Expire ended self-billing agreements and generate the runs of the recurring agreements that are due';

    public function handle(TenantContext $tenantContext, SelfBillingAgreementService $agreements, SelfBillingRunService $runs): int
    {
        $date = $this->option('date') !== null ? CarbonImmutable::parse((string) $this->option('date')) : CarbonImmutable::today();
        $totals = ['expired' => 0, 'generated' => 0, 'empty' => 0, 'failed' => 0];

        Tenant::query()
            ->when($this->option('tenant') !== null, fn ($query) => $query->whereKey((string) $this->option('tenant')))
            ->each(function (Tenant $tenant) use ($tenantContext, $agreements, $runs, $date, &$totals): void {
                $tenantContext->runWithTenant($tenant, function () use ($agreements, $runs, $date, &$totals): void {
                    if (! $this->option('dry-run')) {
                        $totals['expired'] += $agreements->expireDue($date);
                    }

                    foreach ($agreements->dueForRun($date) as $agreement) {
                        if ($this->option('agreement') !== null && (string) $agreement->id !== (string) $this->option('agreement')) {
                            continue;
                        }

                        try {
                            if ($this->option('dry-run')) {
                                $preview = $runs->preview($agreement, CarbonImmutable::parse($agreement->effective_from->toDateString()), $date);
                                $this->line("{$agreement->agreement_number}: {$preview['line_count']} lines, {$preview['total_gross']} {$preview['currency']}");

                                continue;
                            }

                            $run = $runs->runScheduled($agreement, $date);
                            $run === null ? $totals['empty']++ : $totals['generated']++;
                        } catch (BusinessRuleException $exception) {
                            if ($exception->getMessage() === __('self_billing.errors.no_billable_sources')) {
                                $totals['empty']++;

                                continue;
                            }

                            $totals['failed']++;
                            $this->warn("{$agreement->agreement_number}: {$exception->getMessage()}");
                        }
                    }
                });
            });

        $this->info("Agreements expired: {$totals['expired']}, runs generated: {$totals['generated']}, nothing to bill: {$totals['empty']}, failed: {$totals['failed']}");

        return $totals['failed'] > 0 ? self::FAILURE : self::SUCCESS;
    }
}
