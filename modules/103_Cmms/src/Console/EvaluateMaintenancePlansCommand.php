<?php

declare(strict_types=1);

namespace Modules\Cmms\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\Cmms\Application\Services\PlanEvaluator;

/**
 * Daily evaluation of the preventive maintenance plans, company by company: calendar and hybrid plans whose due date (less the advance notice) has come, and
 * usage plans whose meter is past the threshold, get their preventive work order. Safe to run any number of times: a cycle is generated once.
 */
final class EvaluateMaintenancePlansCommand extends Command
{
    protected $signature = 'cmms:evaluate-maintenance-plans {--tenant= : Only this tenant id}';

    protected $description = 'Generate the preventive work orders of the maintenance plans that are due';

    public function handle(PlanEvaluator $evaluator, TenantContext $context): int
    {
        $only = $this->option('tenant');
        $generated = 0;

        Tenant::query()
            ->when(is_string($only) && $only !== '', static fn ($query) => $query->whereKey($only))
            ->each(function (Tenant $tenant) use ($evaluator, $context, &$generated): void {
                $context->runWithTenant($tenant, function () use ($evaluator, &$generated): void {
                    $generated += count($evaluator->evaluateAll());
                });
            });

        $this->info(sprintf('Preventive work orders generated: %d', $generated));

        return self::SUCCESS;
    }
}
