<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\DangerousGoods\Application\Services\ReachOpchimSdsDispatchService;
use Modules\DangerousGoods\Models\SdsDocumentRevision;

/**
 * Sends a newly published safety data sheet revision to the customers that bought the product in the last twelve months.
 */
final class RedispatchSdsRevisionJob implements ShouldQueue
{
    use Dispatchable;
    use InteractsWithQueue;
    use Queueable;
    use SerializesModels;

    public int $tries = 3;

    public function __construct(public readonly string $revisionId, public readonly string $tenantId)
    {
        $this->afterCommit = true;
    }

    public function handle(ReachOpchimSdsDispatchService $dispatcher, TenantContext $context): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $context->runFor($tenant, function () use ($dispatcher): void {
            $revision = SdsDocumentRevision::query()->find($this->revisionId);

            if ($revision !== null) {
                $dispatcher->redispatchRevision($revision);
            }
        });
    }
}
