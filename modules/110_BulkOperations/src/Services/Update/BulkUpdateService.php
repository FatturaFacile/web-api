<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Update;

use App\Models\User;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;
use Modules\BulkOperations\Domain\Enums\BulkUpdateMode;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;
use Modules\BulkOperations\Jobs\RunBulkUpdateJob;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationSnapshot;
use Modules\BulkOperations\Services\BulkMessages;
use Modules\BulkOperations\Services\Io\ErrorReportBuilder;
use Modules\BulkOperations\Services\Processing\FieldValueParser;
use Modules\BulkOperations\Services\Processing\LookupResolver;
use Modules\BulkOperations\Services\Processing\RecordWriter;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;
use Modules\BulkOperations\Support\BulkStorage;
use Throwable;

/**
 * Mass edits of an entity: set / clear a field, adjust a numeric field by a percentage or a fixed amount, on a selection made of ids
 * and/or filters. A preview shows the affected records before and after; the execution is queued, snapshots the previous values of every
 * changed record (see RollbackService) and never touches a record whose new value would break the field rules.
 */
final class BulkUpdateService
{
    public const int Page = 500;

    private const int PreviewSample = 10;

    public function __construct(
        private readonly BulkEntityRegistry $registry,
        private readonly RecordSelector $selector,
        private readonly FieldValueParser $parser,
        private readonly RecordWriter $writer,
        private readonly BulkMessages $messages,
        private readonly ErrorReportBuilder $report,
        private readonly BulkStorage $storage,
    ) {}

    /**
     * @param  array<string, mixed>  $input  entity, ids, filters, search, changes
     * @return array{affected_count: int, sample: list<array{id: string, label: string, before: array<string, mixed>, after: array<string, mixed>}>}
     */
    public function preview(array $input): array
    {
        $entity = $this->entity($input);
        $changes = $this->changes($entity, (array) ($input['changes'] ?? []));
        $query = $this->selection($entity, $input);
        $count = (clone $query)->count();
        $lookups = new LookupResolver;
        $sample = [];

        foreach ($query->orderBy($query->getModel()->getQualifiedKeyName())->limit(self::PreviewSample)->get() as $record) {
            $before = [];
            $after = [];

            foreach ($changes as $change) {
                $field = $change['field'];
                $before[$field->name] = $this->displayValue($field, $record, $lookups);
                $computed = $this->compute($field, $change, $record);
                $after[$field->name] = $computed['ok'] ? $this->displayNew($field, $computed['value'], $lookups) : null;
            }

            $sample[] = ['id' => (string) $record->getKey(), 'label' => $this->label($entity, $record), 'before' => $before, 'after' => $after];
        }

        return ['affected_count' => $count, 'sample' => $sample];
    }

    /**
     * @param  array<string, mixed>  $input
     */
    public function create(?User $user, array $input): BulkOperation
    {
        $entity = $this->entity($input);
        $changes = $this->changes($entity, (array) ($input['changes'] ?? []));
        $total = $this->selection($entity, $input)->count();

        if ($total === 0) {
            throw ValidationException::withMessages(['ids' => [$this->messages->issue('empty_selection')]]);
        }

        $operation = new BulkOperation;
        $operation->forceFill([
            'user_id' => $user?->getKey(),
            'type' => BulkOperationType::BulkUpdate,
            'entity_type' => $entity->key,
            'status' => BulkOperationStatus::Pending,
            'total_rows' => $total,
            'metadata' => [
                'locale' => app()->getLocale(),
                'selection' => [
                    'ids' => array_values(array_map('strval', (array) ($input['ids'] ?? []))),
                    'filters' => (array) ($input['filters'] ?? []),
                    'search' => isset($input['search']) ? (string) $input['search'] : null,
                ],
                'changes' => array_map(static fn (array $change): array => ['field' => $change['field']->name, 'mode' => $change['mode']->value, 'value' => $change['raw']], $changes),
            ],
        ]);
        $operation->save();

        RunBulkUpdateJob::dispatch($operation->id, (string) $operation->tenant_id);

        return $operation->refresh();
    }

    /**
     * Applies the update of an operation, page by page, one transaction per page.
     */
    public function run(BulkOperation $operation): void
    {
        $operation->status = BulkOperationStatus::Processing;
        $operation->started_at = now();
        $operation->save();

        try {
            $entity = $this->registry->get($operation->entity_type);
            $selection = (array) $operation->meta('selection', []);
            $changes = $this->changes($entity, (array) $operation->meta('changes', []));
            $query = $this->selector->query($entity, (array) ($selection['ids'] ?? []), (array) ($selection['filters'] ?? []), isset($selection['search']) ? (string) $selection['search'] : null);
            $counters = ['processed' => 0, 'success' => 0, 'errors' => 0, 'unchanged' => 0];
            $position = 0;

            $query->chunkById(self::Page, function ($records) use ($operation, $entity, $changes, &$counters, &$position): void {
                DB::transaction(function () use ($records, $operation, $entity, $changes, &$counters, &$position): void {
                    $snapshots = [];
                    $errors = [];

                    /** @var Model $record */
                    foreach ($records as $record) {
                        $position++;
                        $counters['processed']++;
                        $update = [];
                        $issues = [];

                        foreach ($changes as $change) {
                            $computed = $this->compute($change['field'], $change, $record);

                            if (! $computed['ok']) {
                                $issues[] = ['column' => $change['field']->name, 'field' => $change['field']->name, 'code' => $computed['code'], 'severity' => 'error', 'params' => $computed['params']];

                                continue;
                            }

                            $column = $change['field']->column();

                            if (! $this->same($record->getAttribute($column), $computed['value'])) {
                                $update[$column] = $computed['value'];
                            }
                        }

                        if ($issues !== []) {
                            $counters['errors']++;
                            $errors[] = $this->errorRow($operation, $position, $record, $entity, $issues);

                            continue;
                        }

                        if ($update === []) {
                            $counters['unchanged']++;

                            continue;
                        }

                        $before = $this->writer->snapshot($record, array_keys($update));
                        $record->forceFill($update);
                        $record->save();
                        $counters['success']++;
                        $snapshots[] = [
                            'id' => (string) Str::uuid7(),
                            'tenant_id' => $operation->tenant_id,
                            'bulk_operation_id' => $operation->id,
                            'entity_type' => $entity->key,
                            'record_id' => (string) $record->getKey(),
                            'action' => BulkOperationSnapshot::UPDATED,
                            'before' => json_encode($before, JSON_THROW_ON_ERROR),
                            'after' => json_encode($update, JSON_THROW_ON_ERROR),
                            'created_at' => now(),
                            'updated_at' => now(),
                        ];
                    }

                    foreach (array_chunk($snapshots, 500) as $chunk) {
                        DB::table('bulk_operation_snapshots')->insert($chunk);
                    }

                    foreach (array_chunk($errors, 500) as $chunk) {
                        DB::table('bulk_operation_errors')->insert($chunk);
                    }
                });

                $operation->processed_rows = $counters['processed'];
                $operation->success_rows = $counters['success'];
                $operation->error_rows = $counters['errors'];
                $operation->save();
            }, $query->getModel()->getKeyName());

            $operation->total_rows = $counters['processed'];
            $operation->mergeMetadata(['summary' => ['updated' => $counters['success'], 'unchanged' => $counters['unchanged'], 'failed' => $counters['errors']]]);
            $operation->status = BulkOperationStatus::Completed;

            if ($counters['errors'] > 0) {
                // The error rows of a bulk update carry the id and label of the record; the report lists them with the reason
                $operation->mergeMetadata(['file' => ['headers' => ['id', 'label']]]);
                $temporary = $this->storage->temporaryPath('.csv');
                $this->report->build($operation, $temporary, 'csv');
                $operation->error_report_path = $this->storage->adopt($operation, $temporary, 'error-report.csv');
            }
        } catch (Throwable $exception) {
            $operation->status = BulkOperationStatus::Failed;
            $operation->failure_reason = mb_substr($exception->getMessage(), 0, 500);
        }

        $operation->completed_at = now();
        $operation->save();
    }

    /**
     * @param  array<string, mixed>  $input
     */
    private function entity(array $input): BulkEntityDefinition
    {
        $entity = $this->registry->get((string) $input['entity']);

        if (! $entity->isBulkUpdatable()) {
            throw ValidationException::withMessages(['entity' => [$this->messages->issue('entity_not_updatable')]]);
        }

        return $entity;
    }

    /**
     * @param  array<string, mixed>  $input
     * @return Builder<Model>
     */
    private function selection(BulkEntityDefinition $entity, array $input): Builder
    {
        $ids = array_values(array_map('strval', (array) ($input['ids'] ?? [])));
        $filters = (array) ($input['filters'] ?? []);
        $search = isset($input['search']) ? (string) $input['search'] : null;

        if ($ids === [] && $filters === [] && ($search === null || trim($search) === '')) {
            throw ValidationException::withMessages(['ids' => [$this->messages->issue('empty_selection')]]);
        }

        return $this->selector->query($entity, $ids, $filters, $search);
    }

    /**
     * Validates the requested changes against the field rules.
     *
     * @param  array<int, array<string, mixed>>  $raw
     * @return list<array{field: BulkFieldDefinition, mode: BulkUpdateMode, value: mixed, raw: mixed}>
     */
    private function changes(BulkEntityDefinition $entity, array $raw): array
    {
        if ($raw === []) {
            throw ValidationException::withMessages(['changes' => [$this->messages->issue('no_changes')]]);
        }

        $changes = [];
        $lookups = new LookupResolver;

        foreach ($raw as $index => $item) {
            $field = $entity->field((string) ($item['field'] ?? ''));
            $mode = BulkUpdateMode::tryFrom((string) ($item['mode'] ?? ''));
            $key = "changes.{$index}";

            if ($field === null || ! $field->bulkUpdatable) {
                throw ValidationException::withMessages([$key.'.field' => [$this->messages->issue('field_not_updatable', ['field' => (string) ($item['field'] ?? '')])]]);
            }

            if ($mode === null || ($mode->isArithmetic() && ! $field->type->isNumeric())) {
                throw ValidationException::withMessages([$key.'.mode' => [$this->messages->issue('invalid_mode', ['field' => $field->name])]]);
            }

            if ($mode === BulkUpdateMode::Clear && $field->required) {
                throw ValidationException::withMessages([$key.'.mode' => [$this->messages->issue('cannot_clear_required', ['field' => $field->name])]]);
            }

            $value = $item['value'] ?? null;
            $parsed = null;

            if ($mode !== BulkUpdateMode::Clear) {
                if ($value === null || (is_string($value) && trim($value) === '')) {
                    throw ValidationException::withMessages([$key.'.value' => [$this->messages->issue('required', ['field' => $field->name])]]);
                }

                if ($field->isLookup()) {
                    $parsed = $lookups->resolve($field, (string) $value);

                    if ($parsed === null) {
                        throw ValidationException::withMessages([$key.'.value' => [$this->messages->issue('orphan_reference', ['value' => (string) $value])]]);
                    }
                } elseif ($mode->isArithmetic()) {
                    $number = $this->parser->decimalString((string) $value);

                    if ($number === null) {
                        throw ValidationException::withMessages([$key.'.value' => [$this->messages->issue('invalid_number')]]);
                    }

                    $parsed = $number;
                } else {
                    $result = $this->parser->parse($field, trim((string) (is_bool($value) ? ($value ? 'true' : 'false') : $value)));

                    if (! $result['ok']) {
                        throw ValidationException::withMessages([$key.'.value' => [$this->messages->issue($result['code'], $result['params'])]]);
                    }

                    $parsed = $result['value'];
                }
            }

            $changes[] = ['field' => $field, 'mode' => $mode, 'value' => $parsed, 'raw' => $value];
        }

        return $changes;
    }

    /**
     * New value of a field for a record.
     *
     * @param  array{field: BulkFieldDefinition, mode: BulkUpdateMode, value: mixed, raw: mixed}  $change
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function compute(BulkFieldDefinition $field, array $change, Model $record): array
    {
        $mode = $change['mode'];

        if ($mode === BulkUpdateMode::Clear) {
            return ['ok' => true, 'value' => null];
        }

        if (! $mode->isArithmetic()) {
            return ['ok' => true, 'value' => $change['value']];
        }

        $current = $record->getAttribute($field->column());
        $amount = (float) $change['value'];
        $base = $current === null ? 0.0 : (float) $current;
        $new = match ($mode) {
            BulkUpdateMode::IncreasePercent => $base * (1 + $amount / 100),
            BulkUpdateMode::DecreasePercent => $base * (1 - $amount / 100),
            BulkUpdateMode::IncreaseAmount => $base + $amount,
            default => $base - $amount,
        };
        $new = $field->type === BulkFieldType::Integer ? (float) round($new) : round($new, 2);

        if (($field->min !== null && $new < $field->min) || ($field->max !== null && $new > $field->max)) {
            return ['ok' => false, 'code' => 'out_of_range', 'params' => ['min' => $field->min, 'max' => $field->max]];
        }

        return ['ok' => true, 'value' => $field->type === BulkFieldType::Integer ? (int) $new : number_format($new, 2, '.', '')];
    }

    private function displayValue(BulkFieldDefinition $field, Model $record, LookupResolver $lookups): mixed
    {
        $value = $record->getAttribute($field->column());

        if ($field->isLookup()) {
            return $value === null ? null : ($lookups->labels($field, [(string) $value])[(string) $value] ?? null);
        }

        return $value;
    }

    private function displayNew(BulkFieldDefinition $field, mixed $value, LookupResolver $lookups): mixed
    {
        if ($field->isLookup() && $value !== null) {
            return $lookups->labels($field, [(string) $value])[(string) $value] ?? null;
        }

        return $value;
    }

    private function label(BulkEntityDefinition $entity, Model $record): string
    {
        $parts = [];

        foreach ($entity->labelFields as $name) {
            $value = $record->getAttribute($entity->requireField($name)->column());

            if ($value !== null && $value !== '') {
                $parts[] = (string) $value;
            }
        }

        return $parts === [] ? (string) $record->getKey() : implode(' ', $parts);
    }

    /**
     * @param  list<array{column: string|null, field: string|null, code: string, severity: string, params: array<string, scalar|null>}>  $issues
     * @return array<string, mixed>
     */
    private function errorRow(BulkOperation $operation, int $position, Model $record, BulkEntityDefinition $entity, array $issues): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'tenant_id' => $operation->tenant_id,
            'bulk_operation_id' => $operation->id,
            'row_number' => $position,
            'raw_values' => json_encode(['id' => (string) $record->getKey(), 'label' => $this->label($entity, $record)], JSON_THROW_ON_ERROR | JSON_INVALID_UTF8_SUBSTITUTE),
            'issues' => json_encode($issues, JSON_THROW_ON_ERROR | JSON_INVALID_UTF8_SUBSTITUTE),
            'created_at' => now(),
            'updated_at' => now(),
        ];
    }

    private function same(mixed $current, mixed $new): bool
    {
        if (is_bool($current)) {
            $current = (int) $current;
        }

        if (is_bool($new)) {
            $new = (int) $new;
        }

        if (is_numeric($current) && is_numeric($new)) {
            return abs((float) $current - (float) $new) < 0.0000001;
        }

        return (string) $current === (string) $new;
    }
}
