<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services;

use App\Models\User;
use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Validation\ValidationException;
use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Jobs\RunExportJob;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Io\SpreadsheetWriter;
use Modules\BulkOperations\Services\Processing\LookupResolver;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;
use Modules\BulkOperations\Services\Update\RecordSelector;
use Modules\BulkOperations\Support\BulkStorage;

/**
 * Queues exports of an entity (CSV or XLSX, chosen columns, filters) and runs them as a streaming job: the records are read in pages of
 * {@see self::Page} and written as they come, so an export of 100,000+ rows keeps a constant memory footprint.
 */
final class ExportService
{
    public const int Page = 1000;

    public function __construct(
        private readonly BulkEntityRegistry $registry,
        private readonly RecordSelector $selector,
        private readonly BulkMessages $messages,
        private readonly BulkStorage $storage,
    ) {}

    /**
     * @param  array<string, mixed>  $input  entity, format, delimiter, bom, columns, filters, search
     */
    public function create(?User $user, array $input): BulkOperation
    {
        $entity = $this->registry->get((string) $input['entity']);

        if (! $entity->exportable) {
            throw ValidationException::withMessages(['entity' => [$this->messages->issue('entity_not_exportable')]]);
        }

        $columns = array_values(array_map('strval', (array) ($input['columns'] ?? [])));
        $columns = $columns === [] ? $entity->fieldNames() : $columns;

        foreach ($columns as $column) {
            if ($entity->field($column) === null) {
                throw ValidationException::withMessages(['columns' => [$this->messages->issue('unknown_field', ['field' => $column])]]);
            }
        }

        $filters = (array) ($input['filters'] ?? []);
        $search = isset($input['search']) ? (string) $input['search'] : null;
        $total = $this->selector->query($entity, [], $filters, $search)->count();

        $operation = new BulkOperation;
        $operation->forceFill([
            'user_id' => $user?->getKey(),
            'type' => BulkOperationType::Export,
            'entity_type' => $entity->key,
            'status' => BulkOperationStatus::Pending,
            'total_rows' => $total,
            'metadata' => [
                'locale' => app()->getLocale(),
                'export' => [
                    'format' => ($input['format'] ?? 'csv') === 'xlsx' ? 'xlsx' : 'csv',
                    'delimiter' => in_array($input['delimiter'] ?? ';', SpreadsheetReader::DELIMITERS, true) ? $input['delimiter'] ?? ';' : ';',
                    'bom' => (bool) ($input['bom'] ?? true),
                    'columns' => $columns,
                    'filters' => $filters,
                    'search' => $search,
                ],
            ],
        ]);
        $operation->save();

        RunExportJob::dispatch($operation->id, (string) $operation->tenant_id);

        return $operation->refresh();
    }

    /**
     * Writes the file of an export operation.
     */
    public function run(BulkOperation $operation): void
    {
        $operation->status = BulkOperationStatus::Processing;
        $operation->started_at = now();
        $operation->save();

        try {
            $entity = $this->registry->get($operation->entity_type);
            /** @var array<string, mixed> $config */
            $config = (array) $operation->meta('export', []);
            $format = (string) ($config['format'] ?? 'csv');
            /** @var list<string> $columns */
            $columns = (array) ($config['columns'] ?? $entity->fieldNames());
            $locale = (string) $operation->meta('locale', app()->getLocale());
            $temporary = $this->storage->temporaryPath('.'.$format);
            $writer = SpreadsheetWriter::open($temporary, $format, (string) ($config['delimiter'] ?? ';'), (bool) ($config['bom'] ?? true));
            $writer->write(array_map(fn (string $column): string => $this->messages->fieldLabel($column, $locale), $columns));

            $written = 0;
            $query = $this->selector->query($entity, [], (array) ($config['filters'] ?? []), isset($config['search']) ? (string) $config['search'] : null);
            $lookups = new LookupResolver;

            $query->chunkById(self::Page, function ($records) use ($entity, $columns, $writer, $lookups, $operation, &$written): void {
                $labels = $this->lookupLabels($entity, $columns, $records->all(), $lookups);

                /** @var Model $record */
                foreach ($records as $record) {
                    $writer->write(array_map(fn (string $column): mixed => $this->cell($entity, $column, $record, $labels), $columns));
                    $written++;
                }

                $operation->processed_rows = $written;
                $operation->save();
            }, $query->getModel()->getKeyName());

            $writer->close();

            $name = sprintf('export-%s-%s.%s', $entity->key, now()->format('Ymd-His'), $format);
            $operation->output_path = $this->storage->adopt($operation, $temporary, $name);
            $operation->file_name = $name;
            $operation->file_disk = BulkStorage::Disk;
            $operation->total_rows = $written;
            $operation->processed_rows = $written;
            $operation->success_rows = $written;
            $operation->status = BulkOperationStatus::Completed;
        } catch (\Throwable $exception) {
            $operation->status = BulkOperationStatus::Failed;
            $operation->failure_reason = mb_substr($exception->getMessage(), 0, 500);
        }

        $operation->completed_at = now();
        $operation->save();
    }

    /**
     * @param  list<string>  $columns
     * @param  list<Model>  $records
     * @return array<string, array<string, string>> field => (id => label)
     */
    private function lookupLabels(BulkEntityDefinition $entity, array $columns, array $records, LookupResolver $lookups): array
    {
        $labels = [];

        foreach ($columns as $column) {
            $field = $entity->requireField($column);

            if ($field->isLookup()) {
                $ids = array_values(array_filter(array_map(static fn (Model $record): ?string => $record->getAttribute($field->column()), $records)));
                $labels[$column] = $lookups->labels($field, $ids);
            }
        }

        return $labels;
    }

    /**
     * @param  array<string, array<string, string>>  $labels
     */
    private function cell(BulkEntityDefinition $entity, string $column, Model $record, array $labels): mixed
    {
        $field = $entity->requireField($column);
        $value = $record->getAttribute($field->column());

        if ($field->isLookup()) {
            return $value === null ? '' : ($labels[$column][(string) $value] ?? '');
        }

        if ($value instanceof CarbonInterface) {
            return $field->type === BulkFieldType::Date ? $value->toDateString() : $value->toDateTimeString();
        }

        return $value;
    }
}
