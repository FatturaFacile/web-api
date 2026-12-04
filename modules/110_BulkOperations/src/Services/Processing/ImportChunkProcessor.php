<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\BulkOperations\Domain\Enums\BulkRowStatus;
use Modules\BulkOperations\Domain\Enums\DedupeStrategy;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Models\BulkDuplicateReview;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationSnapshot;
use Modules\BulkOperations\Services\Quality\FieldNormalizer;
use Modules\BulkOperations\Services\Quality\QualityRuleSet;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;
use Throwable;

/**
 * Validates and (unless it is a dry-run) writes one chunk of an import inside a single database transaction. Every row runs in its own
 * savepoint, so a row the database refuses is reported in the error report instead of losing the chunk. Snapshots of what was created
 * or changed are stored for the rollback.
 */
final class ImportChunkProcessor
{
    public function __construct(
        private readonly BulkEntityRegistry $registry,
        private readonly FieldNormalizer $normalizer,
        private readonly FieldValueParser $parser,
        private readonly DedupeMatcher $matcher,
        private readonly RecordWriter $writer,
    ) {}

    /**
     * @param  list<string>  $headers
     * @param  array<int, list<string|null>>  $rows  row number => cells
     * @return array{processed: int, success: int, errors: int, duplicates: int, warnings: int, created: int, updated: int, skipped: int, flagged: int, unchanged: int, valid: int, warning_only: int}
     */
    public function process(BulkOperation $operation, ImportOptions $options, array $headers, array $rows, bool $dryRun): array
    {
        $entity = $this->registry->get($options->entity);
        $rules = QualityRuleSet::forEntity($entity);
        $normalizers = $options->normalizations ?? $rules->enabledNormalizers();
        $processor = new RowProcessor($entity, $headers, $options->mapping, $normalizers, $rules, $this->normalizer, $this->parser, new LookupResolver);

        $stats = ['processed' => 0, 'success' => 0, 'errors' => 0, 'duplicates' => 0, 'warnings' => 0, 'created' => 0, 'updated' => 0, 'skipped' => 0, 'flagged' => 0, 'unchanged' => 0, 'valid' => 0, 'warning_only' => 0];
        $processed = [];

        foreach ($rows as $rowNumber => $cells) {
            $processed[] = $processor->process($rowNumber, $cells);
        }

        /** @var array<int, string> $matches */
        $matches = [];

        if ($options->dedupeKey !== null) {
            $clean = array_values(array_filter($processed, static fn (ProcessedRow $row): bool => ! $row->hasErrors()));
            $matches = $this->matcher->match($entity, $options->dedupeKey, $clean);
        }

        $columns = $options->dedupeKey !== null ? $entity->dedupeColumns($options->dedupeKey) : [];
        /** @var list<ProcessedRow> $errorRows */
        $errorRows = [];
        /** @var list<array<string, mixed>> $snapshots */
        $snapshots = [];
        /** @var array<string, string> $createdInChunk */
        $createdInChunk = [];

        $work = function () use ($operation, $options, $entity, $processed, $matches, $columns, $dryRun, &$stats, &$errorRows, &$snapshots, &$createdInChunk): void {
            foreach ($processed as $row) {
                $stats['processed']++;

                if ($row->hasWarnings()) {
                    $stats['warnings']++;
                }

                if ($row->hasErrors()) {
                    $stats['errors']++;
                    $errorRows[] = $row;

                    continue;
                }

                $signature = $columns === [] ? null : $this->matcher->signature($columns, $this->matcher->effectiveValues($row));
                $matchedId = $matches[$row->rowNumber] ?? ($signature !== null ? ($createdInChunk[$signature] ?? null) : null);

                try {
                    $outcome = DB::transaction(fn (): string => $this->apply($operation, $options, $entity, $row, $matchedId, $signature, $dryRun, $stats, $snapshots, $createdInChunk));
                } catch (Throwable $exception) {
                    $row->issues[] = ['column' => null, 'field' => null, 'code' => 'write_failed', 'severity' => 'error', 'params' => ['reason' => mb_substr($exception->getMessage(), 0, 160)]];
                    $stats['errors']++;
                    $errorRows[] = $row;

                    continue;
                }

                if ($outcome === 'duplicate') {
                    $stats['duplicates']++;
                }
            }

            foreach ($processed as $row) {
                $status = $row->status();
                $stats['valid'] += $status === BulkRowStatus::Valid ? 1 : 0;
                $stats['warning_only'] += $status === BulkRowStatus::Warning ? 1 : 0;
            }

            $this->storeErrors($operation, $errorRows);

            if (! $dryRun) {
                foreach (array_chunk($snapshots, 500) as $chunk) {
                    DB::table('bulk_operation_snapshots')->insert($chunk);
                }
            }
        };

        if ($dryRun) {
            $work();
        } else {
            DB::transaction($work);
        }

        return $stats;
    }

    /**
     * @param  array<string, int>  $stats
     * @param  list<array<string, mixed>>  $snapshots
     * @param  array<string, string>  $createdInChunk
     */
    private function apply(
        BulkOperation $operation,
        ImportOptions $options,
        BulkEntityDefinition $entity,
        ProcessedRow $row,
        ?string $matchedId,
        ?string $signature,
        bool $dryRun,
        array &$stats,
        array &$snapshots,
        array &$createdInChunk,
    ): string {
        if ($matchedId === null) {
            $id = $dryRun ? '' : $this->writer->create($entity, $row);
            $this->afterCreate($operation, $entity->key, $id, $dryRun, $stats, $snapshots);

            if ($signature !== null) {
                $createdInChunk[$signature] = $id;
            }

            return 'created';
        }

        $row->duplicateOf = $matchedId;

        switch ($options->strategy) {
            case DedupeStrategy::Skip:
                $stats['skipped']++;
                break;
            case DedupeStrategy::UpdateExisting:
                $change = $dryRun ? ['before' => [], 'after' => []] : $this->writer->update($entity, $matchedId, $row, $options->updateMode);

                if ($change === null) {
                    $stats['unchanged']++;
                    $stats['success']++;
                    break;
                }

                $stats['updated']++;
                $stats['success']++;

                if (! $dryRun) {
                    $snapshots[] = $this->snapshotRow($operation, $entity->key, $matchedId, BulkOperationSnapshot::UPDATED, $change['before'], $change['after']);
                }
                break;
            case DedupeStrategy::CreateDuplicate:
                $id = $dryRun ? '' : $this->writer->create($entity, $row);
                $this->afterCreate($operation, $entity->key, $id, $dryRun, $stats, $snapshots);
                break;
            case DedupeStrategy::FlagForReview:
                $stats['flagged']++;

                if (! $dryRun) {
                    BulkDuplicateReview::query()->create([
                        'bulk_operation_id' => $operation->id,
                        'entity_type' => $entity->key,
                        'row_number' => $row->rowNumber,
                        'matched_record_id' => $matchedId,
                        'match_key' => (string) $options->dedupeKey,
                        'payload' => ['attributes' => $row->attributes, 'defaults' => $row->defaults],
                        'status' => BulkDuplicateReview::PENDING,
                    ]);
                }
                break;
        }

        return 'duplicate';
    }

    /**
     * @param  array<string, int>  $stats
     * @param  list<array<string, mixed>>  $snapshots
     */
    private function afterCreate(BulkOperation $operation, string $entityKey, string $id, bool $dryRun, array &$stats, array &$snapshots): void
    {
        $stats['created']++;
        $stats['success']++;

        if (! $dryRun) {
            $snapshots[] = $this->snapshotRow($operation, $entityKey, $id, BulkOperationSnapshot::CREATED, null, null);
        }
    }

    /**
     * @param  array<string, mixed>|null  $before
     * @param  array<string, mixed>|null  $after
     * @return array<string, mixed>
     */
    private function snapshotRow(BulkOperation $operation, string $entityKey, string $recordId, string $action, ?array $before, ?array $after): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'tenant_id' => $operation->tenant_id,
            'bulk_operation_id' => $operation->id,
            'entity_type' => $entityKey,
            'record_id' => $recordId,
            'action' => $action,
            'before' => $before === null ? null : json_encode($before, JSON_THROW_ON_ERROR),
            'after' => $after === null ? null : json_encode($after, JSON_THROW_ON_ERROR),
            'created_at' => now(),
            'updated_at' => now(),
        ];
    }

    /**
     * @param  list<ProcessedRow>  $errorRows
     */
    private function storeErrors(BulkOperation $operation, array $errorRows): void
    {
        $records = [];

        foreach ($errorRows as $row) {
            $records[] = [
                'id' => (string) Str::uuid7(),
                'tenant_id' => $operation->tenant_id,
                'bulk_operation_id' => $operation->id,
                'row_number' => $row->rowNumber,
                'raw_values' => json_encode($row->raw, JSON_THROW_ON_ERROR | JSON_INVALID_UTF8_SUBSTITUTE),
                'issues' => json_encode(array_values(array_filter($row->issues, static fn (array $issue): bool => $issue['severity'] === 'error')), JSON_THROW_ON_ERROR | JSON_INVALID_UTF8_SUBSTITUTE),
                'created_at' => now(),
                'updated_at' => now(),
            ];
        }

        foreach (array_chunk($records, 500) as $chunk) {
            DB::table('bulk_operation_errors')->insert($chunk);
        }
    }
}
