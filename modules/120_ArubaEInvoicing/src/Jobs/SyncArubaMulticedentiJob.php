<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Illuminate\Contracts\Queue\ShouldBeUnique;
use Modules\ArubaEInvoicing\Application\Services\ArubaMulticedentiService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Reads the companies linked to the Aruba account and, when Aruba has prepared it, the usage report.
 */
final class SyncArubaMulticedentiJob extends ArubaTenantJob implements ShouldBeUnique
{
    public int $uniqueFor = 600;

    public function uniqueId(): string
    {
        return $this->tenantId;
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $service = app(ArubaMulticedentiService::class);
        $service->sync($configuration);

        $report = $service->report($configuration);

        if (! $report['ready']) {
            // Aruba prepares the report in the background: ask again after the delay it gave.
            self::dispatch($this->tenantId)->delay(now()->addSeconds(max(60, $report['retry_after'])));
        }
    }
}
