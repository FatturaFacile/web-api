<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Services\Update\BulkUpdateService;
use Modules\BulkOperations\Support\RunsInTenant;

/**
 * Applies a bulk update under the tenant of the operation, page by page, snapshotting every changed record for the rollback.
 */
final class RunBulkUpdateJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, RunsInTenant;

    public int $tries = 1;

    public int $timeout = 3600;

    public function __construct(public readonly string $operationId, public readonly string $tenantId)
    {
        $this->afterCommit();
    }

    public function handle(BulkUpdateService $service): void
    {
        $this->inTenant($this->tenantId, function () use ($service): void {
            $operation = BulkOperation::query()->find($this->operationId);

            if ($operation !== null) {
                $service->run($operation);
            }
        });
    }
}
