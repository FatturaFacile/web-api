<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\IndustrialEam\Application\Commands\EvaluateCountersAndTriggerPreventiveMaintenanceCommand;
use Modules\IndustrialEam\Application\Commands\EvaluateCountersAndTriggerPreventiveMaintenanceHandler;

/**
 * Daily evaluation of the preventive plans of every company: calendar plans that reached their date, and any counter or IoT plan that the counter ingestion
 * did not catch. Work orders are generated once per plan cycle.
 */
final class EvaluatePreventiveMaintenanceCommand extends Command
{
    protected $signature = 'eam:evaluate-preventive-maintenance {--tenant= : Evaluate one company only}';

    protected $description = 'Opens the preventive work orders of the industrial EAM plans that are due (calendar, running hours, strokes, IoT threshold)';

    public function handle(TenantContext $context, EvaluateCountersAndTriggerPreventiveMaintenanceHandler $handler): int
    {
        $generated = 0;

        $tenants = Tenant::query()->when($this->option('tenant'), fn ($query, $id) => $query->whereKey($id))->get();

        foreach ($tenants as $tenant) {
            $context->runWithTenant($tenant, function () use ($handler, &$generated): void {
                $generated += count($handler->handle(new EvaluateCountersAndTriggerPreventiveMaintenanceCommand)['generated']);
            });
        }

        $this->info("Preventive work orders generated: {$generated}");

        return self::SUCCESS;
    }
}
