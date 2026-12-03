<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services;

use App\Models\User;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use InvalidArgumentException;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;
use Modules\BulkOperations\Domain\Enums\DedupeStrategy;
use Modules\BulkOperations\Domain\Enums\UpdateMode;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Jobs\PrepareImportJob;
use Modules\BulkOperations\Models\BulkDuplicateReview;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationSnapshot;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Processing\ColumnMapper;
use Modules\BulkOperations\Services\Processing\DedupeMatcher;
use Modules\BulkOperations\Services\Processing\FieldValueParser;
use Modules\BulkOperations\Services\Processing\ImportOptions;
use Modules\BulkOperations\Services\Processing\LookupResolver;
use Modules\BulkOperations\Services\Processing\ProcessedRow;
use Modules\BulkOperations\Services\Processing\RecordWriter;
use Modules\BulkOperations\Services\Processing\RowProcessor;
use Modules\BulkOperations\Services\Quality\FieldNormalizer;
use Modules\BulkOperations\Services\Quality\QualityRuleSet;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;
use Modules\BulkOperations\Support\BulkStorage;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;
use Throwable;

/**
 * The synchronous half of the import pipeline: accepting the upload, suggesting the column mapping, the instant preview of the first
 * rows, starting the asynchronous import or full dry-run, and resolving the duplicates parked for review.
 */
final class ImportService
{
    public const int DefaultSample = 20;

    public const int MaxSample = 100;

    public function __construct(
        private readonly BulkEntityRegistry $registry,
        private readonly SpreadsheetReader $reader,
        private readonly BulkStorage $storage,
        private readonly ColumnMapper $mapper,
        private readonly FieldNormalizer $normalizer,
        private readonly FieldValueParser $parser,
        private readonly DedupeMatcher $matcher,
        private readonly RecordWriter $writer,
        private readonly BulkMessages $messages,
    ) {}

    /**
     * Stores the file, detects delimiter and encoding, reads the header and suggests the mapping.
     *
     * @return array{operation: BulkOperation, file: array<string, mixed>, suggested_mapping: array<string, string|null>}
     */
    public function createImport(?User $user, string $entityKey, UploadedFile $file, ?string $delimiter = null, ?string $encoding = null): array
    {
        $entity = $this->registry->get($entityKey);

        if (! $entity->importable) {
            throw ValidationException::withMessages(['entity' => [$this->messages->issue('entity_not_importable')]]);
        }

        try {
            $extension = $this->reader->extension($file->getClientOriginalName());
        } catch (InvalidArgumentException) {
            throw ValidationException::withMessages(['file' => [$this->messages->issue('unsupported_file')]]);
        }

        $operation = new BulkOperation;
        $operation->forceFill([
            'user_id' => $user?->getKey(),
            'type' => BulkOperationType::Import,
            'entity_type' => $entityKey,
            'status' => BulkOperationStatus::Pending,
            'file_disk' => BulkStorage::Disk,
            'file_name' => mb_substr($file->getClientOriginalName(), 0, 255),
        ]);
        $operation->save();

        $path = $this->storage->storeUpload($operation, $file);
        $absolute = $this->storage->absolute($path);
        $encoding = $encoding !== null && in_array($encoding, SpreadsheetReader::ENCODINGS, true) ? $encoding : $this->reader->detectEncoding($absolute);
        $delimiter = $delimiter !== null && in_array($delimiter, SpreadsheetReader::DELIMITERS, true) ? $delimiter : ($extension === 'csv' ? $this->reader->detectDelimiter($absolute, $encoding) : ',');

        try {
            $inspection = $this->reader->inspect($absolute, $extension, $delimiter, $encoding);
        } catch (Throwable) {
            $this->storage->deleteDirectory($this->storage->directory($operation));
            $operation->forceDelete();

            throw ValidationException::withMessages(['file' => [$this->messages->issue('unreadable_file')]]);
        }

        if ($inspection['headers'] === [] || $inspection['total_rows'] === 0) {
            $this->storage->deleteDirectory($this->storage->directory($operation));
            $operation->forceDelete();

            throw ValidationException::withMessages(['file' => [$this->messages->issue('empty_file')]]);
        }

        $suggested = $this->mapper->suggest($entity, $inspection['headers']);
        $file = [
            'name' => $operation->file_name,
            'size' => $file->getSize(),
            'extension' => $extension,
            'delimiter' => $delimiter,
            'encoding' => $encoding,
            'headers' => $inspection['headers'],
            'total_rows' => $inspection['total_rows'],
        ];

        $operation->file_path = $path;
        $operation->total_rows = $inspection['total_rows'];
        $operation->mergeMetadata([
            'locale' => app()->getLocale(),
            'file' => $file,
            'options' => (new ImportOptions($entityKey, $suggested, null, DedupeStrategy::Skip, UpdateMode::MergeNonEmpty, null, $delimiter, $encoding))->toArray(),
        ]);
        $operation->save();

        return ['operation' => $operation, 'file' => $file, 'suggested_mapping' => $suggested];
    }

    /**
     * Instant preview of the first rows with the given options (nothing is written).
     *
     * @param  array<string, mixed>  $input
     * @return array<string, mixed>
     */
    public function preview(BulkOperation $operation, array $input): array
    {
        $this->assertImport($operation);
        $options = $this->optionsFrom($operation, $input);
        $entity = $this->registry->get($options->entity);
        $sample = max(1, min(self::MaxSample, (int) ($input['sample_size'] ?? self::DefaultSample)));
        $extension = (string) $operation->meta('file.extension', 'csv');

        $headers = null;
        $rows = [];

        foreach ($this->reader->rows($this->storage->absolute((string) $operation->file_path), $extension, $options->delimiter, $options->encoding) as $number => $cells) {
            if ($headers === null) {
                $headers = array_map(static fn (?string $cell): string => trim((string) $cell), $cells);

                continue;
            }

            $rows[$number] = $cells;

            if (count($rows) >= $sample) {
                break;
            }
        }

        $headers ??= [];
        $rules = QualityRuleSet::forEntity($entity);
        $processor = new RowProcessor($entity, $headers, $options->mapping, $options->normalizations ?? $rules->enabledNormalizers(), $rules, $this->normalizer, $this->parser, new LookupResolver);
        $processed = [];

        foreach ($rows as $number => $cells) {
            $processed[] = $processor->process($number, $cells);
        }

        $this->markDuplicates($entity, $options, $processed);

        $locale = app()->getLocale();
        $summary = ['checked' => count($processed), 'valid' => 0, 'warnings' => 0, 'errors' => 0, 'duplicates' => 0];
        $previewRows = [];

        foreach ($processed as $row) {
            $status = $row->status();
            $summary[match ($status->value) {
                'valid' => 'valid',
                'warning' => 'warnings',
                'error' => 'errors',
                default => 'duplicates',
            }]++;

            $previewRows[] = [
                'row_number' => $row->rowNumber,
                'status' => $status->value,
                'raw' => $row->raw,
                'normalized' => $row->display,
                'issues' => array_map(fn (array $issue): array => [
                    'column' => $issue['column'],
                    'field' => $issue['field'],
                    'code' => $issue['code'],
                    'severity' => $issue['severity'],
                    'message' => $this->messages->issue($issue['code'], $issue['params'], $locale),
                ], $row->issues),
                'duplicate_of' => $row->duplicateOf === '' ? null : $row->duplicateOf,
            ];
        }

        $operation->mergeMetadata(['options' => $options->toArray()]);
        $operation->save();

        return [
            'columns' => array_map(static fn (string $header): array => ['column' => $header, 'field' => $options->mapping[$header] ?? null], $headers),
            'rows' => $previewRows,
            'summary' => $summary,
            'dry_run' => $operation->meta('dry_run'),
            'operation' => $operation,
        ];
    }

    /**
     * Queues the full dry-run: the same validation as the import, nothing written.
     *
     * @param  array<string, mixed>  $input
     */
    public function startDryRun(BulkOperation $operation, array $input): BulkOperation
    {
        $this->assertImport($operation);
        $options = $this->optionsFrom($operation, $input);
        $this->assertMapping($options);
        $operation->mergeMetadata(['options' => $options->toArray(), 'dry_run' => null]);
        $operation->status = BulkOperationStatus::Validating;
        $operation->save();

        PrepareImportJob::dispatch($operation->id, (string) $operation->tenant_id, true);

        return $operation->refresh();
    }

    /**
     * Queues the import of the whole file.
     *
     * @param  array<string, mixed>  $input
     */
    public function startImport(BulkOperation $operation, array $input): BulkOperation
    {
        $this->assertImport($operation);
        $options = $this->optionsFrom($operation, $input);
        $this->assertMapping($options);

        $operation->mergeMetadata(['options' => $options->toArray(), 'locale' => app()->getLocale()]);
        $operation->status = BulkOperationStatus::Processing;
        $operation->save();

        PrepareImportJob::dispatch($operation->id, (string) $operation->tenant_id, false);

        return $operation->refresh();
    }

    /**
     * Resolves a duplicate parked by the `flag_for_review` strategy: merge the row into the existing record, keep both, or dismiss it.
     */
    public function resolveDuplicate(BulkOperation $operation, BulkDuplicateReview $review, string $action, ?User $user): BulkDuplicateReview
    {
        if ($review->status !== BulkDuplicateReview::PENDING) {
            throw new ConflictHttpException($this->messages->issue('review_already_resolved'));
        }

        if ($operation->status !== BulkOperationStatus::Completed) {
            throw new ConflictHttpException($this->messages->issue('operation_not_completed'));
        }

        $entity = $this->registry->get($review->entity_type);
        $payload = (array) $review->payload;
        $row = new ProcessedRow($review->row_number, [], (array) ($payload['attributes'] ?? []), (array) ($payload['defaults'] ?? []));

        DB::transaction(function () use ($operation, $review, $entity, $row, $action, $user): void {
            if ($action === 'merge' && $review->matched_record_id !== null) {
                $change = $this->writer->update($entity, $review->matched_record_id, $row, UpdateMode::MergeNonEmpty);

                if ($change !== null) {
                    $this->snapshot($operation, $entity, $review->matched_record_id, BulkOperationSnapshot::UPDATED, $change['before'], $change['after']);
                }

                $operation->success_rows++;
                $review->status = BulkDuplicateReview::MERGED;
            } elseif ($action === 'keep_both') {
                $id = $this->writer->create($entity, $row);
                $this->snapshot($operation, $entity, $id, BulkOperationSnapshot::CREATED, null, null);
                $operation->success_rows++;
                $review->status = BulkDuplicateReview::KEPT;
            } else {
                $review->status = BulkDuplicateReview::DISMISSED;
            }

            $review->resolved_at = now();
            $review->resolved_by = $user?->getKey();
            $review->save();
            $operation->save();
        });

        return $review->refresh();
    }

    /**
     * @param  array<string, mixed>  $input
     */
    public function optionsFrom(BulkOperation $operation, array $input): ImportOptions
    {
        $stored = (array) $operation->meta('options', []);
        $stored['entity'] = $operation->entity_type;
        $merged = $stored;

        foreach (['mapping', 'dedupe_key', 'dedupe_strategy', 'update_mode', 'normalizations', 'delimiter', 'encoding'] as $key) {
            if (array_key_exists($key, $input)) {
                $merged[$key] = $input[$key];
            }
        }

        $entity = $this->registry->get($operation->entity_type);

        if (! empty($merged['dedupe_key']) && ! isset($entity->dedupeKeys[$merged['dedupe_key']])) {
            throw ValidationException::withMessages(['dedupe_key' => [$this->messages->issue('unknown_dedupe_key')]]);
        }

        return ImportOptions::fromArray($merged);
    }

    private function assertImport(BulkOperation $operation): void
    {
        if ($operation->type !== BulkOperationType::Import) {
            throw new ConflictHttpException($this->messages->issue('not_an_import'));
        }

        if ($operation->status !== BulkOperationStatus::Pending) {
            throw new ConflictHttpException($this->messages->issue('import_not_pending'));
        }
    }

    private function assertMapping(ImportOptions $options): void
    {
        $entity = $this->registry->get($options->entity);
        $mapped = array_filter($options->mapping);
        $missing = [];

        foreach ($entity->fields as $field) {
            if ($field->required && ! in_array($field->name, $mapped, true)) {
                $missing[] = $field->name;
            }
        }

        if ($entity->atLeastOne !== [] && array_intersect($entity->atLeastOne, $mapped) === []) {
            $missing[] = implode('|', $entity->atLeastOne);
        }

        foreach ($mapped as $field) {
            if ($entity->field($field) === null) {
                throw ValidationException::withMessages(['mapping' => [$this->messages->issue('unknown_field', ['field' => $field])]]);
            }
        }

        if (count($mapped) !== count(array_unique($mapped))) {
            throw ValidationException::withMessages(['mapping' => [$this->messages->issue('duplicate_mapping')]]);
        }

        if ($missing !== []) {
            throw ValidationException::withMessages(['mapping' => [$this->messages->issue('mapping_incomplete', ['fields' => implode(', ', $missing)])]]);
        }
    }

    /**
     * Marks the rows of the sample that duplicate an existing record or an earlier row of the sample.
     *
     * @param  list<ProcessedRow>  $rows
     */
    private function markDuplicates(BulkEntityDefinition $entity, ImportOptions $options, array $rows): void
    {
        if ($options->dedupeKey === null) {
            return;
        }

        $clean = array_values(array_filter($rows, static fn (ProcessedRow $row): bool => ! $row->hasErrors()));
        $matches = $this->matcher->match($entity, $options->dedupeKey, $clean);
        $columns = $entity->dedupeColumns($options->dedupeKey);
        $seen = [];

        foreach ($clean as $row) {
            $signature = $this->matcher->signature($columns, $this->matcher->effectiveValues($row));
            $row->matchKey = $options->dedupeKey;

            if (isset($matches[$row->rowNumber])) {
                $row->duplicateOf = $matches[$row->rowNumber];
            } elseif ($signature !== null && isset($seen[$signature])) {
                $row->duplicateOf = '';
            }

            if ($signature !== null) {
                $seen[$signature] = true;
            }
        }
    }

    /**
     * @param  array<string, mixed>|null  $before
     * @param  array<string, mixed>|null  $after
     */
    private function snapshot(BulkOperation $operation, BulkEntityDefinition $entity, string $recordId, string $action, ?array $before, ?array $after): void
    {
        BulkOperationSnapshot::query()->create([
            'bulk_operation_id' => $operation->id,
            'entity_type' => $entity->key,
            'record_id' => $recordId,
            'action' => $action,
            'before' => $before,
            'after' => $after,
        ]);
    }
}
