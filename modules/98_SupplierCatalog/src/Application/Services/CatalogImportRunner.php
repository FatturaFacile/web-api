<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierCatalog\Application\Parsing\FormatDetector;
use Modules\SupplierCatalog\Application\Parsing\LineReader;
use Modules\SupplierCatalog\Application\Parsing\ParseContext;
use Modules\SupplierCatalog\Application\Parsing\ParserFactory;
use Modules\SupplierCatalog\Application\Parsing\RowCounter;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Domain\Enums\ImportStatus;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;
use Modules\SupplierCatalog\Models\CatalogImport;
use Throwable;

/**
 * Runs one catalogue import end to end: format and charset detection, streaming parse, chunked bulk upsert, price diff report.
 * Memory use is bounded by the batch size whatever the size of the file; progress is written to the import row after every batch.
 */
final class CatalogImportRunner
{
    public function __construct(
        private readonly FormatDetector $detector,
        private readonly ParserFactory $parsers,
        private readonly RowCounter $counter,
        private readonly CatalogBatchWriter $writer,
        private readonly DiscountMatrixService $matrices,
        private readonly PriceDiffService $diffs,
    ) {}

    public function run(CatalogImport $import): void
    {
        try {
            $import->forceFill(['status' => ImportStatus::VALIDATING, 'started_at' => now(), 'error_summary' => null])->save();

            $path = Storage::disk((string) config('supplier_catalog.disk'))->path($import->file_path);

            if (! is_file($path) || ! is_readable($path)) {
                throw SupplierCatalogException::because('file_unreadable');
            }

            $format = $import->format === ImportFormat::AUTO ? $this->detector->detect($path) : $import->format;
            $options = $import->options ?? [];
            $charset = $this->charset($path, $format, $options);
            $context = new ParseContext($format, $charset, $import->currency, $import->mapping ?? [], $options);

            $import->forceFill([
                'detected_format' => $format,
                'charset' => $charset,
                'total_rows' => $this->counter->estimate($path, $format),
                'status' => ImportStatus::PARSING,
            ])->save();

            if ($format->isDiscountFile()) {
                $this->importDiscounts($import, $path, $context);
            } else {
                $this->importItems($import, $path, $format, $context);
            }
        } catch (Throwable $exception) {
            $this->fail($import, $exception);
        }
    }

    private function importItems(CatalogImport $import, string $path, ImportFormat $format, ParseContext $context): void
    {
        $tenantId = (string) $import->tenant_id;
        $supplierId = (string) $import->supplier_id;
        $resolver = $this->matrices->resolverFor($tenantId, $supplierId);
        $report = $this->diffs->open($import);
        $batchSize = max(100, (int) config('supplier_catalog.batch_size', 2000));
        $totals = ['processed' => 0, 'inserted' => 0, 'updated' => 0, 'skipped' => 0, 'compared' => 0, 'changed' => 0, 'above' => 0];

        /** @var list<CatalogRecord> $batch */
        $batch = [];

        $flush = function () use (&$batch, &$totals, $import, $report, $resolver, $tenantId, $supplierId, $context): void {
            if ($batch === []) {
                return;
            }

            $records = $batch;
            $batch = [];

            $result = DB::transaction(function () use ($records, $tenantId, $supplierId, $import, $resolver, $report, $context): BatchResult {
                $result = $this->writer->write($tenantId, $supplierId, (string) $import->id, $records, $resolver, (float) $import->diff_threshold, $context->currency);
                $this->diffs->append($report, $result->diffRows);

                return $result;
            });

            foreach ($result->errors as $error) {
                $context->error($error['line'], $error['message']);
            }

            $totals['processed'] += count($records);
            $totals['inserted'] += $result->inserted;
            $totals['updated'] += $result->updated;
            $totals['skipped'] += $result->skipped;
            $totals['compared'] += $result->compared;
            $totals['changed'] += $result->changed;
            $totals['above'] += $result->aboveThreshold;

            $this->progress($import, $totals, $context);
        };

        foreach ($this->parsers->make($format)->parse($path, $context) as $record) {
            $batch[] = $record;

            if (count($batch) >= $batchSize) {
                $flush();
            }
        }

        $flush();

        $import->forceFill(['status' => ImportStatus::DIFF_ANALYZING])->save();
        $this->diffs->finalize($report, ['compared' => $totals['compared'], 'changed' => $totals['changed'], 'above' => $totals['above'], 'new' => $totals['inserted']]);
        $this->progress($import, $totals, $context);

        $import->forceFill([
            'status' => ImportStatus::COMPLETED,
            'finished_at' => now(),
            'total_rows' => $totals['processed'],
            'options' => array_merge($import->options ?? [], array_filter(['learned' => $context->learned])),
        ])->save();
    }

    private function importDiscounts(CatalogImport $import, string $path, ParseContext $context): void
    {
        $rules = $this->parsers->discountParser()->parse($path, $context);
        $counts = $this->matrices->importRules((string) $import->tenant_id, (string) $import->supplier_id, (string) $import->id, 'metel', $rules);

        $import->forceFill(['status' => ImportStatus::DIFF_ANALYZING])->save();
        $repriced = $this->matrices->reprice((string) $import->tenant_id, (string) $import->supplier_id);

        $import->forceFill([
            'status' => ImportStatus::COMPLETED,
            'finished_at' => now(),
            'processed_rows' => $counts['inserted'] + $counts['updated'],
            'total_rows' => $counts['inserted'] + $counts['updated'],
            'inserted_rows' => $counts['inserted'],
            'updated_rows' => $counts['updated'],
            'error_rows' => $context->errorCount,
            'error_log' => $context->errors === [] ? null : $context->errors,
            'options' => array_merge($import->options ?? [], ['repriced_items' => $repriced]),
        ])->save();
    }

    /**
     * @param  array<string, int>  $totals
     */
    private function progress(CatalogImport $import, array $totals, ParseContext $context): void
    {
        DB::table('supplier_catalog_imports')->where('id', $import->id)->update([
            'processed_rows' => $totals['processed'],
            'inserted_rows' => $totals['inserted'],
            'updated_rows' => $totals['updated'],
            'skipped_rows' => $totals['skipped'],
            'error_rows' => $context->errorCount,
            'error_log' => $context->errors === [] ? null : json_encode($context->errors, JSON_UNESCAPED_UNICODE),
            'updated_at' => now()->format('Y-m-d H:i:s'),
        ]);

        $import->processed_rows = $totals['processed'];
    }

    /**
     * @param  array<string, mixed>  $options
     */
    private function charset(string $path, ImportFormat $format, array $options): string
    {
        if (isset($options['charset']) && is_string($options['charset']) && $options['charset'] !== '') {
            return $options['charset'];
        }

        return match ($format) {
            ImportFormat::BMECAT_12, ImportFormat::BMECAT_2005 => 'UTF-8',
            default => LineReader::detectCharset($path, $format->legacyCharset()),
        };
    }

    private function fail(CatalogImport $import, Throwable $exception): void
    {
        $summary = $exception instanceof SupplierCatalogException
            ? trim($exception->errorCode().' '.json_encode($exception->context(), JSON_UNESCAPED_UNICODE))
            : $exception->getMessage();

        $import->forceFill([
            'status' => ImportStatus::FAILED,
            'finished_at' => now(),
            'error_summary' => mb_substr($summary, 0, 2000),
        ])->save();

        report($exception);
    }
}
