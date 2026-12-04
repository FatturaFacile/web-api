<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Modules\ArubaEInvoicing\Application\Services\ArubaWebhookService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaWebhookLog;

/**
 * Applies a callback of Aruba that was logged by the webhook endpoint. Errors are kept on the log and the job is retried.
 */
final class ProcessArubaWebhookJob extends ArubaTenantJob
{
    public function __construct(public readonly string $logId, string $tenantId)
    {
        parent::__construct($tenantId);
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $log = ArubaWebhookLog::query()->find($this->logId);

        if ($log !== null) {
            app(ArubaWebhookService::class)->process($log);
        }
    }
}
