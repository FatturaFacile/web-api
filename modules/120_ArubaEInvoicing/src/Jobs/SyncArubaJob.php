<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Illuminate\Contracts\Queue\ShouldBeUnique;
use Modules\ArubaEInvoicing\Application\Services\ArubaSyncService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Reconciles the sent and/or received invoices of a tenant with Aruba (fallback of the callbacks). One run per tenant at a time.
 */
final class SyncArubaJob extends ArubaTenantJob implements ShouldBeUnique
{
    public int $uniqueFor = 900;

    /**
     * @param  'out'|'in'|'all'  $scope
     */
    public function __construct(string $tenantId, public readonly string $scope = 'all')
    {
        parent::__construct($tenantId);
    }

    public function uniqueId(): string
    {
        return $this->tenantId.':'.$this->scope;
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $sync = app(ArubaSyncService::class);

        if (in_array($this->scope, ['out', 'all'], true)) {
            $sync->syncOut($configuration);
        }

        if (in_array($this->scope, ['in', 'all'], true)) {
            $sync->syncIn($configuration, $tenant);
        }
    }
}
