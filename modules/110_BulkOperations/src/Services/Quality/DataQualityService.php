<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Quality;

use App\Models\User;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletes;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Models\BulkDataQualityRule;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationSnapshot;
use Modules\BulkOperations\Services\BulkMessages;
use Modules\BulkOperations\Services\Processing\FieldValueParser;
use Modules\BulkOperations\Services\Processing\LookupResolver;
use Modules\BulkOperations\Services\Processing\RecordWriter;
use Modules\BulkOperations\Services\Processing\RowProcessor;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;
use Modules\BulkOperations\Services\Snapshot\ReferenceInspector;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;
use Throwable;

/**
 * Data quality audit of the records already stored (integrity issues and duplicate groups with a quality score), the tenant rule
 * configuration, and the safe merge of duplicate records (field choices, references repointed, duplicates removed).
 */
final class DataQualityService
{
    public const int MaxScan = 100000;

    private const int Page = 1000;

    private const int MaxSampleIds = 5;

    private const int MaxGroups = 2000;

    private const int GroupRecordLimit = 10;

    public function __construct(
        private readonly BulkEntityRegistry $registry,
        private readonly FieldNormalizer $normalizer,
        private readonly FieldValueParser $parser,
        private readonly ReferenceInspector $references,
        private readonly RecordWriter $writer,
        private readonly BulkMessages $messages,
    ) {}

    /**
     * @return list<array{entity_type: string, rule_type: string, rule_code: string, is_enabled: bool, severity: string, config: array<string, mixed>|null}>
     */
    public function rules(string $entityKey): array
    {
        $entity = $this->registry->get($entityKey);
        $set = QualityRuleSet::forEntity($entity);
        $rules = [];

        foreach ($set->all() as $key => $rule) {
            [$type, $code] = explode(':', $key, 2);
            $rules[] = ['entity_type' => $entity->key, 'rule_type' => $type, 'rule_code' => $code, 'is_enabled' => $rule['enabled'], 'severity' => $rule['severity'], 'config' => $rule['config']];
        }

        return $rules;
    }

    /**
     * @param  list<array<string, mixed>>  $rules
     * @return list<array{entity_type: string, rule_type: string, rule_code: string, is_enabled: bool, severity: string, config: array<string, mixed>|null}>
     */
    public function saveRules(string $entityKey, array $rules): array
    {
        $entity = $this->registry->get($entityKey);
        $known = QualityRuleSet::forEntity($entity)->all();

        foreach ($rules as $index => $rule) {
            $key = ($rule['rule_type'] ?? '').':'.($rule['rule_code'] ?? '');

            if (! isset($known[$key])) {
                throw ValidationException::withMessages(["rules.{$index}.rule_code" => [$this->messages->issue('unknown_rule', ['rule' => $key])]]);
            }

            $severity = (string) ($rule['severity'] ?? $known[$key]['severity']);
            $severity = in_array($severity, ['error', 'warning', 'info'], true) ? $severity : $known[$key]['severity'];

            BulkDataQualityRule::query()->updateOrCreate(
                ['entity_type' => $entity->key, 'rule_type' => (string) $rule['rule_type'], 'rule_code' => (string) $rule['rule_code']],
                ['is_enabled' => (bool) ($rule['is_enabled'] ?? true), 'severity' => $severity, 'config' => isset($rule['config']) ? (array) $rule['config'] : null],
            );
        }

        return $this->rules($entity->key);
    }

    /**
     * Scans the stored records (up to {@see self::MaxScan}) with the integrity rules of the tenant and counts the duplicate groups.
     *
     * @return array<string, mixed>
     */
    public function audit(string $entityKey): array
    {
        $entity = $this->registry->get($entityKey);
        $rules = QualityRuleSet::forEntity($entity);
        $total = $entity->query()->count();
        $scanFields = array_values(array_filter($entity->fields, static fn ($field): bool => ! $field->isLookup()));
        $headers = array_map(static fn ($field): string => $field->name, $scanFields);
        $mapping = array_combine($headers, $headers);
        $processor = new RowProcessor($entity, $headers, $mapping, [], $rules, $this->normalizer, $this->parser, new LookupResolver);

        $issues = [];
        $flagged = [];
        $scanned = 0;
        $lookups = new LookupResolver;

        $query = $entity->query();

        $query->chunkById(self::Page, function ($records) use ($entity, $scanFields, $processor, $rules, $lookups, &$issues, &$flagged, &$scanned): bool {
            /** @var Model $record */
            foreach ($records as $record) {
                $scanned++;
                $cells = array_map(static function ($field) use ($record): ?string {
                    $value = $record->getAttribute($field->column());

                    return $value === null ? null : (is_bool($value) ? ($value ? 'true' : 'false') : (string) $value);
                }, $scanFields);
                $row = $processor->process($scanned, $cells);

                foreach ($row->issues as $issue) {
                    // Importing-only checks (required text of a file) are not data problems of a stored record
                    $this->collect($issues, $flagged, (string) $issue['code'], (string) $issue['severity'], (string) $record->getKey());
                }
            }

            foreach ($entity->fields as $field) {
                if (! $field->isLookup() || ! $rules->isEnabled('integrity', 'orphan_reference')) {
                    continue;
                }

                $this->orphans($entity, $field->name, $records->all(), $lookups, $rules, $issues, $flagged);
            }

            return $scanned < self::MaxScan;
        }, $entity->query()->getModel()->getKeyName());

        $duplicates = [];
        $duplicateRecords = 0;

        foreach ($entity->dedupeKeys as $code => $fields) {
            if (! $rules->isEnabled(QualityCatalog::Deduplication, 'dedupe_'.$code)) {
                continue;
            }

            $groups = $this->groups($entity, $code);
            $records = array_sum(array_map(static fn (array $group): int => $group['count'], $groups));
            $duplicates[] = ['key_code' => $code, 'groups' => count($groups), 'records' => $records];
            $duplicateRecords += $records;
        }

        $affected = min($scanned, count($flagged) + $duplicateRecords);
        $score = $scanned === 0 ? 100.0 : round(100 * (1 - $affected / $scanned), 1);

        $result = [];

        foreach ($issues as $code => $data) {
            $result[] = ['rule_code' => $code, 'severity' => $data['severity'], 'affected_count' => count($data['ids']), 'sample_ids' => array_slice(array_keys($data['ids']), 0, self::MaxSampleIds)];
        }

        usort($result, static fn (array $a, array $b): int => $b['affected_count'] <=> $a['affected_count']);

        return [
            'entity' => $entity->key,
            'total_records' => $total,
            'scanned_records' => $scanned,
            'score' => max(0.0, $score),
            'issues' => $result,
            'duplicate_groups' => $duplicates,
        ];
    }

    /**
     * Duplicate groups of a dedupe key with the records of each group.
     *
     * @return array{groups: list<array<string, mixed>>, total: int, page: int, per_page: int}
     */
    public function duplicates(string $entityKey, string $keyCode, int $page = 1, int $perPage = 20): array
    {
        $entity = $this->registry->get($entityKey);

        if (! isset($entity->dedupeKeys[$keyCode])) {
            throw ValidationException::withMessages(['key' => [$this->messages->issue('unknown_dedupe_key')]]);
        }

        $groups = $this->groups($entity, $keyCode);
        $columns = $entity->dedupeColumns($keyCode);
        $slice = array_slice($groups, ($page - 1) * $perPage, $perPage);
        $result = [];

        foreach ($slice as $group) {
            $query = $entity->query();

            foreach ($columns as $position => $column) {
                $query->whereRaw('LOWER('.$column.') = ?', [$group['values'][$position]]);
            }

            $records = $query->orderBy('created_at')->limit(self::GroupRecordLimit)->get()->map(function (Model $record) use ($entity): array {
                $data = ['id' => (string) $record->getKey()];

                foreach ($entity->fields as $field) {
                    $value = $record->getAttribute($field->column());
                    $data[$field->name] = $field->isLookup() ? null : ($value instanceof \DateTimeInterface ? $value->format('Y-m-d') : $value);
                }

                $data['updated_at'] = $record->getAttribute('updated_at')?->toIso8601String();

                return $data;
            })->all();

            $result[] = ['key_code' => $keyCode, 'key_value' => implode(' / ', $group['values']), 'records' => $records];
        }

        return ['groups' => $result, 'total' => count($groups), 'page' => $page, 'per_page' => $perPage];
    }

    /**
     * Merges duplicate records into a survivor: field choices (field => id of the record whose value wins) are applied, empty fields of the
     * survivor are filled from the duplicates, every foreign key reference moves to the survivor and the duplicates are removed.
     *
     * @param  list<string>  $duplicateIds
     * @param  array<string, string>  $fieldChoices
     */
    public function merge(?User $user, string $entityKey, string $survivorId, array $duplicateIds, array $fieldChoices = []): BulkOperation
    {
        $entity = $this->registry->get($entityKey);
        $duplicateIds = array_values(array_unique(array_filter($duplicateIds, static fn (string $id): bool => $id !== $survivorId)));

        if ($duplicateIds === []) {
            throw ValidationException::withMessages(['duplicate_ids' => [$this->messages->issue('no_duplicates_selected')]]);
        }

        $records = $entity->query()->whereIn('id', array_merge([$survivorId], $duplicateIds))->get()->keyBy(static fn (Model $record): string => (string) $record->getKey());

        if ($records->count() !== count($duplicateIds) + 1 || ! $records->has($survivorId)) {
            throw ValidationException::withMessages(['survivor_id' => [$this->messages->issue('records_not_found')]]);
        }

        foreach ($fieldChoices as $field => $recordId) {
            if ($entity->field($field) === null || ! $records->has($recordId)) {
                throw ValidationException::withMessages(['field_choices' => [$this->messages->issue('unknown_field', ['field' => $field])]]);
            }
        }

        $operation = new BulkOperation;
        $operation->forceFill([
            'user_id' => $user?->getKey(),
            'type' => BulkOperationType::Merge,
            'entity_type' => $entity->key,
            'status' => BulkOperationStatus::Processing,
            'total_rows' => count($duplicateIds),
            'started_at' => now(),
            'metadata' => ['locale' => app()->getLocale(), 'survivor_id' => $survivorId, 'duplicate_ids' => $duplicateIds, 'field_choices' => $fieldChoices],
        ]);
        $operation->save();

        try {
            DB::transaction(function () use ($operation, $entity, $records, $survivorId, $duplicateIds, $fieldChoices): void {
                $survivor = $records->get($survivorId);
                $table = $survivor->getTable();
                $changes = $this->mergedValues($entity, $survivor, $records->except([$survivorId])->all(), $fieldChoices);

                if ($changes !== []) {
                    $before = $this->writer->snapshot($survivor, array_keys($changes));
                    $survivor->forceFill($changes);
                    $survivor->save();
                    $this->snapshot($operation, $entity->key, $survivorId, BulkOperationSnapshot::UPDATED, $before, $changes);
                }

                $repointed = $this->references->repoint($table, $duplicateIds, $survivorId);
                $softDeletes = in_array(SoftDeletes::class, class_uses_recursive($survivor), true);

                foreach ($duplicateIds as $id) {
                    $duplicate = $records->get($id);
                    $this->snapshot($operation, $entity->key, $id, BulkOperationSnapshot::DELETED, null, null);
                    $softDeletes ? $duplicate->delete() : $duplicate->forceDelete();
                }

                $operation->mergeMetadata(['repointed' => $repointed]);
                $operation->processed_rows = count($duplicateIds);
                $operation->success_rows = count($duplicateIds);
                $operation->status = BulkOperationStatus::Completed;
                $operation->completed_at = now();
                $operation->save();
            });
        } catch (Throwable $exception) {
            $operation->status = BulkOperationStatus::Failed;
            $operation->failure_reason = mb_substr($exception->getMessage(), 0, 500);
            $operation->completed_at = now();
            $operation->save();

            throw new ConflictHttpException($this->messages->issue('merge_failed'), $exception);
        }

        return $operation->refresh();
    }

    /**
     * @param  array<string, array{severity: string, ids: array<string, true>}>  $issues
     * @param  array<string, true>  $flagged
     */
    private function collect(array &$issues, array &$flagged, string $code, string $severity, string $id): void
    {
        if ($code === 'required' || $code === 'missing_identity') {
            // A stored record always satisfies the import-only presence rules of its own table
            return;
        }

        $issues[$code] ??= ['severity' => $severity, 'ids' => []];
        $issues[$code]['severity'] = $severity;
        $issues[$code]['ids'][$id] = true;

        if ($severity !== 'info') {
            $flagged[$id] = true;
        }
    }

    /**
     * @param  list<Model>  $records
     * @param  array<string, array{severity: string, ids: array<string, true>}>  $issues
     * @param  array<string, true>  $flagged
     */
    private function orphans(BulkEntityDefinition $entity, string $fieldName, array $records, LookupResolver $lookups, QualityRuleSet $rules, array &$issues, array &$flagged): void
    {
        $field = $entity->requireField($fieldName);
        $ids = [];

        foreach ($records as $record) {
            $value = $record->getAttribute($field->column());

            if ($value !== null) {
                $ids[(string) $record->getKey()] = (string) $value;
            }
        }

        $existing = $lookups->labels($field, array_values($ids));

        foreach ($ids as $recordId => $foreignId) {
            if (! isset($existing[$foreignId])) {
                $this->collect($issues, $flagged, 'orphan_reference', $rules->severity('orphan_reference'), $recordId);
            }
        }
    }

    /**
     * Groups of records sharing the (case-insensitive) values of a dedupe key: [values, count].
     *
     * @return list<array{values: list<string>, count: int}>
     */
    private function groups(BulkEntityDefinition $entity, string $keyCode): array
    {
        $columns = $entity->dedupeColumns($keyCode);
        $query = $entity->query();
        $selects = [];
        $groupBy = [];

        foreach ($columns as $position => $column) {
            $query->whereNotNull($column)->where($column, '<>', '');
            $selects[] = 'LOWER('.$column.') as k'.$position;
            $groupBy[] = 'LOWER('.$column.')';
        }

        $rows = $query
            ->selectRaw(implode(', ', $selects).', COUNT(*) as n')
            ->groupByRaw(implode(', ', $groupBy))
            ->havingRaw('COUNT(*) > 1')
            ->orderByRaw('COUNT(*) DESC')
            ->limit(self::MaxGroups)
            ->toBase()
            ->get();

        $groups = [];

        foreach ($rows as $row) {
            $values = [];

            foreach (array_keys($columns) as $position) {
                $values[] = (string) $row->{'k'.$position};
            }

            $groups[] = ['values' => $values, 'count' => (int) $row->n];
        }

        return $groups;
    }

    /**
     * @param  array<string, Model>  $duplicates
     * @param  array<string, string>  $choices
     * @return array<string, mixed> column => new value for the survivor
     */
    private function mergedValues(BulkEntityDefinition $entity, Model $survivor, array $duplicates, array $choices): array
    {
        $changes = [];

        foreach ($entity->fields as $field) {
            $column = $field->column();
            $current = $survivor->getAttribute($column);

            if (isset($choices[$field->name])) {
                $source = $choices[$field->name] === (string) $survivor->getKey() ? $survivor : ($duplicates[$choices[$field->name]] ?? $survivor);
                $value = $source->getAttribute($column);

                if ($value !== $current) {
                    $changes[$column] = $value;
                }

                continue;
            }

            if ($current !== null && $current !== '') {
                continue;
            }

            foreach ($duplicates as $duplicate) {
                $value = $duplicate->getAttribute($column);

                if ($value !== null && $value !== '') {
                    $changes[$column] = $value;
                    break;
                }
            }
        }

        // Dates come back as Carbon instances: store them as plain strings
        foreach ($changes as $column => $value) {
            if ($value instanceof \DateTimeInterface) {
                $changes[$column] = $value->format('Y-m-d');
            }
        }

        return $changes;
    }

    /**
     * @param  array<string, mixed>|null  $before
     * @param  array<string, mixed>|null  $after
     */
    private function snapshot(BulkOperation $operation, string $entityKey, string $recordId, string $action, ?array $before, ?array $after): void
    {
        BulkOperationSnapshot::query()->create([
            'id' => (string) Str::uuid7(),
            'bulk_operation_id' => $operation->id,
            'entity_type' => $entityKey,
            'record_id' => $recordId,
            'action' => $action,
            'before' => $before,
            'after' => $after,
        ]);
    }
}
