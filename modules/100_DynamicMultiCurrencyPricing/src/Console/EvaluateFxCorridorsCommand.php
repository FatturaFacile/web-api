<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\DynamicMultiCurrencyPricing\Application\Services\FxCorridorMonitorService;
use Throwable;

/**
 * Evaluates the FX corridors of every company (or one): the daily breach streak, the repricing proposals and their notifications. A company that
 * fails does not stop the others.
 */
final class EvaluateFxCorridorsCommand extends Command
{
    protected $signature = 'fx-pricing:evaluate-corridors {--tenant= : Evaluate one company only}';

    protected $description = 'Evaluate the FX pegging corridors of the currency price lists against the latest spot rates';

    public function handle(FxCorridorMonitorService $monitor, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $evaluated = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $evaluated += count($context->runWithTenant($tenant, static fn (): array => $monitor->evaluateAll()));
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($evaluated.' corridor(s) evaluated.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
