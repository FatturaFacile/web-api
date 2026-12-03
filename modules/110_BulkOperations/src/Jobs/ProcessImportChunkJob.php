<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Jobs;

use Illuminate\Bus\Batchable;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Support\Facades\Cache;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Services\Processing\ImportChunkProcessor;
use Modules\BulkOperations\Services\Processing\ImportOptions;
use Modules\BulkOperations\Support\BulkStorage;
use Modules\BulkOperations\Support\RunsInTenant;

/**
 * Processes one chunk of an import. Chunks of one operation are serialised with a cache lock so the duplicate detection of a chunk sees
 * the records the previous chunks created; the chunk itself runs in one database transaction and the counters are updated atomically.
 */
final class ProcessImportChunkJob implements ShouldQueue
{
    use Batchable, Dispatchable, InteractsWithQueue, Queueable, RunsInTenant;

    public int $tries = 1;

    public int $timeout = 900;

    public function __construct(
        public readonly string $operationId,
        public readonly string $tenantId,
        public readonly int $chunk,
        public readonly bool $dryRun = false,
    ) {}

    public function handle(ImportChunkProcessor $processor, BulkStorage $storage): void
    {
        if ($this->batch()?->cancelled()) {
            return;
        }

        $this->inTenant($this->tenantId, function () use ($processor, $storage): void {
            $operation = BulkOperation::query()->find($this->operationId);

            if ($operation === null) {
                return;
            }

            $path = $storage->directory($operation).'/chunks/'.$this->chunk.'.json';

            if (! $storage->exists($path)) {
                return;
            }

            /** @var array<int|string, list<string|null>> $decoded */
            $decoded = json_decode((string) $storage->disk()->get($path), true, 512, JSON_THROW_ON_ERROR);
            $rows = [];

            foreach ($decoded as $number => $cells) {
                $rows[(int) $number] = $cells;
            }

            $options = ImportOptions::fromArray((array) $operation->meta('options', []));
            /** @var list<string> $headers */
            $headers = (array) $operation->meta('file.headers', []);

            Cache::lock('bulk-import:'.$operation->id, 900)->block(900, function () use ($processor, $operation, $options, $headers, $rows): void {
                $stats = $processor->process($operation, $options, $headers, $rows, $this->dryRun);
                $this->record($operation->id, $stats);
            });
        });
    }

    /**
     * @param  array<string, int>  $stats
     */
    private function record(string $operationId, array $stats): void
    {
        $operation = BulkOperation::query()->findOrFail($operationId);

        if ($this->dryRun) {
            $accumulated = (array) $operation->meta('dry_run_acc', []);

            foreach (['valid', 'warning_only', 'errors', 'duplicates'] as $key) {
                $accumulated[$key] = (int) ($accumulated[$key] ?? 0) + $stats[$key];
            }

            $operation->mergeMetadata(['dry_run_acc' => $accumulated]);
            $operation->processed_rows += $stats['processed'];
            $operation->save();

            return;
        }

        $summary = (array) $operation->meta('summary', []);

        foreach (['created', 'updated', 'skipped', 'flagged', 'unchanged', 'warnings'] as $key) {
            $summary[$key] = (int) ($summary[$key] ?? 0) + $stats[$key];
        }

        $operation->mergeMetadata(['summary' => $summary]);
        $operation->processed_rows += $stats['processed'];
        $operation->success_rows += $stats['success'];
        $operation->error_rows += $stats['errors'];
        $operation->duplicate_rows += $stats['duplicates'];
        $operation->save();
    }
}
