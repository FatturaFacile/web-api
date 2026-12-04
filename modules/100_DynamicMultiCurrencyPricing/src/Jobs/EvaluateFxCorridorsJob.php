<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\DynamicMultiCurrencyPricing\Application\Services\FxCorridorMonitorService;

/**
 * Evaluates the FX corridors of one company (or of every company when no tenant is given). Scheduled daily after the ECB / SNB rate ingestion; a
 * company that fails does not stop the others.
 */
final class EvaluateFxCorridorsJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public function __construct(public readonly ?string $tenantId = null)
    {
        $this->afterCommit();
    }

    public function handle(FxCorridorMonitorService $monitor, TenantContext $context): void
    {
        $tenants = Tenant::query()->when($this->tenantId, fn ($query, string $id) => $query->whereKey($id))->get();

        foreach ($tenants as $tenant) {
            try {
                $context->runWithTenant($tenant, static fn (): array => $monitor->evaluateAll());
            } catch (\Throwable $exception) {
                report($exception);
            }
        }
    }
}
