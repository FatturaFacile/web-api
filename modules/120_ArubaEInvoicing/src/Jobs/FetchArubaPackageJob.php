<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Modules\ArubaEInvoicing\Application\Services\ArubaDocumentService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Downloads and stores the ZIP or the PDD package of an invoice, so that the user opens it from the application without another call to Aruba.
 */
final class FetchArubaPackageJob extends ArubaTenantJob
{
    /**
     * @param  'zip'|'pdd'  $kind
     */
    public function __construct(string $tenantId, public readonly string $transmissionId, public readonly string $kind)
    {
        parent::__construct($tenantId);
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $transmission = ArubaTransmission::query()->find($this->transmissionId);

        if ($transmission === null) {
            return;
        }

        $documents = app(ArubaDocumentService::class);

        if ($this->kind === 'pdd') {
            $documents->pdd($configuration, $transmission);
        } else {
            $documents->zip($configuration, $transmission);
        }
    }
}
