<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Queries;

use App\Models\Tenant;
use Modules\SandboxProvisioning\Application\Services\SandboxContext;
use Modules\SandboxProvisioning\Application\Services\SandboxStatusPresenter;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

/**
 * Answers GetSandboxProvisioningStatusQuery: the status payload of an environment, or of the environment that owns a tenant (null when the tenant is not a sandbox).
 */
final class GetSandboxProvisioningStatusHandler
{
    public function __construct(private readonly SandboxStatusPresenter $presenter, private readonly SandboxContext $sandbox) {}

    /**
     * @return array<string, mixed>|null
     */
    public function handle(GetSandboxProvisioningStatusQuery $query): ?array
    {
        $environment = $this->find($query);

        return $environment === null ? null : $this->presenter->present($environment, $query->locale, $query->activePersona, $query->withTexts);
    }

    public function find(GetSandboxProvisioningStatusQuery $query): ?SandboxEnvironment
    {
        if ($query->environmentId !== null) {
            return SandboxEnvironment::query()->find($query->environmentId);
        }

        $tenant = $query->tenantId === null ? null : Tenant::query()->find($query->tenantId);

        return $tenant === null || ! SandboxContext::isSandboxTenant($tenant) ? null : $this->sandbox->environmentOf($tenant);
    }
}
