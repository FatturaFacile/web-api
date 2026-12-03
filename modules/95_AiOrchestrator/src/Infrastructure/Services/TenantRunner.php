<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;

/**
 * Runs a call inside the tenant context so the tenant scope of every model applies, also for the jobs and modules that call the
 * orchestrator without an HTTP request. Inside a request of the same tenant it only calls through.
 */
final readonly class TenantRunner
{
    public function __construct(private TenantContext $tenantContext) {}

    /**
     * @template TReturn
     *
     * @param  callable(): TReturn  $callback
     * @return TReturn
     */
    public function run(string $tenantId, callable $callback): mixed
    {
        if ($this->tenantContext->getTenantId() === $tenantId) {
            return $callback();
        }

        $tenant = Tenant::query()->find($tenantId);

        if (! $tenant instanceof Tenant) {
            throw AiOrchestratorException::because('tenant_not_found', [], 404);
        }

        return $this->tenantContext->runFor($tenant, $callback);
    }
}
