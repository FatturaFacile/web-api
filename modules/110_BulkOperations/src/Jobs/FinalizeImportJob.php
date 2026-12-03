<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Services\Io\ErrorReportBuilder;
use Modules\BulkOperations\Support\BulkStorage;
use Modules\BulkOperations\Support\RunsInTenant;

/**
 * Last stage of an import or dry-run: settles the final status (a run whose chunks did not all complete is failed), writes the error
 * report of the rejected rows and removes the chunk files.
 */
final class FinalizeImportJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, RunsInTenant;

    public int $tries = 1;

    public function __construct(public readonly string $operationId, public readonly string $tenantId, public readonly bool $dryRun = false) {}

    public function handle(ErrorReportBuilder $report, BulkStorage $storage): void
    {
        $this->inTenant($this->tenantId, function () use ($report, $storage): void {
            $operation = BulkOperation::query()->find($this->operationId);

            if ($operation === null) {
                return;
            }

            $storage->deleteDirectory($storage->directory($operation).'/chunks');
            $complete = $operation->processed_rows >= $operation->total_rows;
            $errors = $this->dryRun ? (int) $operation->meta('dry_run_acc.errors', 0) : $operation->error_rows;

            if ($errors > 0) {
                $temporary = $storage->temporaryPath('.csv');
                $report->build($operation, $temporary, 'csv');
                $operation->error_report_path = $storage->adopt($operation, $temporary, 'error-report.csv');
            } else {
                $operation->error_report_path = null;
            }

            if ($this->dryRun) {
                $operation->status = $complete ? BulkOperationStatus::Pending : BulkOperationStatus::Failed;
                $operation->mergeMetadata(['dry_run' => $complete ? [
                    'total_rows' => $operation->total_rows,
                    'valid' => (int) $operation->meta('dry_run_acc.valid', 0),
                    'warnings' => (int) $operation->meta('dry_run_acc.warning_only', 0),
                    'errors' => $errors,
                    'duplicates' => (int) $operation->meta('dry_run_acc.duplicates', 0),
                ] : null]);
                $operation->processed_rows = 0;
            } else {
                $operation->status = $complete ? BulkOperationStatus::Completed : BulkOperationStatus::Failed;
                $operation->failure_reason = $complete ? null : 'chunks_failed';
            }

            $operation->completed_at = $this->dryRun ? null : now();
            $operation->failure_reason ??= ($this->dryRun && ! $complete) ? 'chunks_failed' : null;
            $operation->save();
        });
    }
}
