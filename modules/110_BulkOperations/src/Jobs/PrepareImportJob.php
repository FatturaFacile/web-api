<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Jobs;

use Illuminate\Bus\Batch;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Support\Facades\Bus;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationError;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Processing\ImportOptions;
use Modules\BulkOperations\Support\BulkStorage;
use Modules\BulkOperations\Support\RunsInTenant;
use Throwable;

/**
 * First stage of an import (or of its full dry-run): streams the uploaded file once, writes it as chunk files of {@see self::ChunkSize}
 * rows and fans the chunks out as a batch of {@see ProcessImportChunkJob}. The HTTP request never reads the file, and memory stays bounded
 * by one chunk however many rows the file holds.
 */
final class PrepareImportJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, RunsInTenant;

    public const int ChunkSize = 1000;

    public int $tries = 1;

    public int $timeout = 3600;

    public function __construct(public readonly string $operationId, public readonly string $tenantId, public readonly bool $dryRun = false)
    {
        $this->afterCommit();
    }

    public function handle(SpreadsheetReader $reader, BulkStorage $storage): void
    {
        $this->inTenant($this->tenantId, function () use ($reader, $storage): void {
            $operation = BulkOperation::query()->find($this->operationId);

            if ($operation === null) {
                return;
            }

            try {
                $this->prepare($operation, $reader, $storage);
            } catch (Throwable $exception) {
                $operation->status = BulkOperationStatus::Failed;
                $operation->failure_reason = mb_substr($exception->getMessage(), 0, 500);
                $operation->completed_at = now();
                $operation->save();
            }
        });
    }

    private function prepare(BulkOperation $operation, SpreadsheetReader $reader, BulkStorage $storage): void
    {
        $options = ImportOptions::fromArray((array) $operation->meta('options', []));
        $operation->status = $this->dryRun ? BulkOperationStatus::Validating : BulkOperationStatus::Processing;
        $operation->started_at = now();
        $operation->completed_at = null;
        $operation->failure_reason = null;
        $operation->processed_rows = 0;
        $operation->success_rows = 0;
        $operation->error_rows = 0;
        $operation->duplicate_rows = 0;
        $operation->mergeMetadata($this->dryRun ? ['dry_run' => null, 'dry_run_acc' => null] : ['summary' => null]);
        $operation->save();

        BulkOperationError::query()->where('bulk_operation_id', $operation->id)->delete();

        $directory = $storage->directory($operation).'/chunks';
        $storage->deleteDirectory($directory);
        $extension = (string) $operation->meta('file.extension', 'csv');
        $headers = null;
        $rows = [];
        $chunks = 0;
        $total = 0;

        foreach ($reader->rows($storage->absolute((string) $operation->file_path), $extension, $options->delimiter, $options->encoding) as $number => $cells) {
            if ($headers === null) {
                $headers = array_map(static fn (?string $cell): string => trim((string) $cell), $cells);

                continue;
            }

            $rows[$number] = $cells;
            $total++;

            if (count($rows) >= self::ChunkSize) {
                $storage->put($directory.'/'.$chunks.'.json', (string) json_encode($rows, JSON_INVALID_UTF8_SUBSTITUTE));
                $chunks++;
                $rows = [];
            }
        }

        if ($rows !== []) {
            $storage->put($directory.'/'.$chunks.'.json', (string) json_encode($rows, JSON_INVALID_UTF8_SUBSTITUTE));
            $chunks++;
        }

        $operation->total_rows = $total;
        $operation->mergeMetadata(['file' => array_merge((array) $operation->meta('file', []), ['headers' => $headers ?? []]), 'chunks' => $chunks]);
        $operation->save();

        $operationId = $this->operationId;
        $tenantId = $this->tenantId;
        $dryRun = $this->dryRun;

        if ($chunks === 0) {
            FinalizeImportJob::dispatchSync($operationId, $tenantId, $dryRun);

            return;
        }

        $jobs = [];

        for ($index = 0; $index < $chunks; $index++) {
            $jobs[] = new ProcessImportChunkJob($operationId, $tenantId, $index, $dryRun);
        }

        Bus::batch($jobs)
            ->name('bulk-import-'.$operationId)
            ->allowFailures()
            ->finally(static function (Batch $batch) use ($operationId, $tenantId, $dryRun): void {
                FinalizeImportJob::dispatch($operationId, $tenantId, $dryRun);
            })
            ->dispatch();
    }
}
