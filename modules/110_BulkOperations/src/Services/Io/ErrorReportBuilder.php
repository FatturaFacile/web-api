<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Io;

use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationError;
use Modules\BulkOperations\Services\BulkMessages;

/**
 * Builds the downloadable error report of an import: every rejected row with its number in the file, the raw values, the failing
 * column(s) and the human readable error messages in the language of the user who started the import. Rows are streamed from the
 * database in pages, so a report of tens of thousands of rows stays within a constant memory budget.
 */
final class ErrorReportBuilder
{
    private const int Page = 1000;

    public function __construct(private readonly BulkMessages $messages) {}

    /**
     * Writes the report to $path.
     *
     * @return int number of rejected rows written
     */
    public function build(BulkOperation $operation, string $path, string $format = 'csv', ?string $locale = null): int
    {
        $locale ??= (string) $operation->meta('locale', app()->getLocale());
        /** @var list<string> $headers */
        $headers = (array) $operation->meta('file.headers', []);
        $writer = SpreadsheetWriter::open($path, $format === 'xlsx' ? 'xlsx' : 'csv', ';', true);

        $writer->write(array_merge(
            [
                $this->messages->text('BULK.REPORT.row_number', [], $locale),
                $this->messages->text('BULK.REPORT.failing_columns', [], $locale),
                $this->messages->text('BULK.REPORT.error_messages', [], $locale),
            ],
            $headers,
        ));

        $count = 0;

        $errors = BulkOperationError::query()
            ->where('bulk_operation_id', $operation->id)
            ->orderBy('row_number')
            ->orderBy('id')
            ->lazy(self::Page);

        /** @var BulkOperationError $error */
        foreach ($errors as $error) {
            $columns = [];
            $texts = [];

            foreach ($error->issues as $issue) {
                $columns[] = (string) ($issue['column'] ?? $issue['field'] ?? '');
                $texts[] = $this->messages->issue((string) $issue['code'], (array) ($issue['params'] ?? []), $locale);
            }

            $raw = (array) ($error->raw_values ?? []);
            $failing = array_values(array_unique(array_filter($columns, static fn (string $column): bool => $column !== '')));
            $writer->write(array_merge(
                [$error->row_number, implode(', ', $failing), implode(' | ', $texts)],
                array_map(static fn (string $header): mixed => $raw[$header] ?? '', $headers),
            ));
            $count++;
        }

        $writer->close();

        return $count;
    }
}
