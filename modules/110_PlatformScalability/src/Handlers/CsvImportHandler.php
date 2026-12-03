<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Handlers;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Facades\Validator;
use Modules\PlatformScalability\Contracts\TaskHandler;
use Modules\PlatformScalability\Support\TaskContext;
use Modules\PlatformScalability\Support\TaskResult;
use RuntimeException;

/**
 * Bulk CSV import: the uploaded file is read from the shared disk as a stream (flat memory), every row is validated, valid rows are written in
 * transactions of `chunk` rows, and every rejected row goes to a downloadable error report (line, reason) instead of stopping the import.
 */
abstract class CsvImportHandler implements TaskHandler
{
    protected const int CHUNK = 200;

    public function queue(): string
    {
        return 'imports';
    }

    /**
     * Validation rules of one row (keys are the CSV columns).
     *
     * @return array<string, mixed>
     */
    abstract protected function rules(string $tenantId): array;

    /**
     * Writes one validated row.
     *
     * @param  array<string, mixed>  $row
     */
    abstract protected function persist(array $row, string $tenantId): void;

    /**
     * Value that identifies a row inside the file (rows repeating it are rejected); null for no duplicate check.
     *
     * @param  array<string, mixed>  $row
     */
    protected function uniqueKey(array $row): ?string
    {
        return null;
    }

    public function estimateRows(array $parameters): ?int
    {
        $path = (string) ($parameters['input_path'] ?? '');

        if ($path === '') {
            return null;
        }

        $disk = Storage::disk((string) config('scalability.tasks.disk'));
        $stream = $disk->readStream($path);

        if (! is_resource($stream)) {
            return null;
        }

        $lines = 0;

        while (($line = fgets($stream)) !== false) {
            if (trim($line) !== '') {
                $lines++;
            }
        }

        fclose($stream);

        return max(0, $lines - 1);
    }

    /**
     * Writes the buffered rows in one transaction and returns how many there were.
     *
     * @param  list<array<string, mixed>>  $rows
     */
    private function flush(array $rows, string $tenantId): int
    {
        if ($rows === []) {
            return 0;
        }

        DB::transaction(function () use ($rows, $tenantId): void {
            foreach ($rows as $row) {
                $this->persist($row, $tenantId);
            }
        });

        return count($rows);
    }

    public function handle(TaskContext $context): TaskResult
    {
        $path = (string) $context->task->input_path;
        $stream = $context->disk()->readStream($path);

        if (! is_resource($stream)) {
            throw new RuntimeException('The uploaded file is no longer available.');
        }

        $header = fgetcsv($stream, null, ',', '"', '\\');

        if (! is_array($header)) {
            fclose($stream);
            throw new RuntimeException('The file has no header row.');
        }

        $columns = array_map(static fn ($name): string => strtolower(trim(preg_replace('/^\xEF\xBB\xBF/', '', (string) $name) ?? '')), $header);
        $tenantId = $context->tenantId();
        $rules = $this->rules($tenantId);
        $total = $context->task->total_rows;
        $errors = fopen('php://temp/maxmemory:1048576', 'w+b');

        if ($errors === false) {
            fclose($stream);
            throw new RuntimeException('The error report stream cannot be opened.');
        }

        fputcsv($errors, ['line', 'error'], ',', '"', '\\');

        $line = 1;
        $processed = 0;
        $failed = 0;
        $inserted = 0;
        $maxErrors = (int) config('scalability.tasks.max_error_rows', 1000);
        $seen = [];
        $buffer = [];

        while (($cells = fgetcsv($stream, null, ',', '"', '\\')) !== false) {
            $line++;

            if ($cells === [null]) {
                continue;
            }

            $processed++;
            $row = [];

            foreach ($columns as $index => $name) {
                $value = $cells[$index] ?? null;
                $row[$name] = $value === '' ? null : $value;
            }

            $validator = Validator::make($row, $rules);
            $reason = $validator->fails() ? implode('; ', $validator->errors()->all()) : null;
            $key = $reason === null ? $this->uniqueKey($row) : null;

            if ($key !== null) {
                if (isset($seen[$key])) {
                    $reason = (string) __('scalability.errors.duplicate_in_file', ['key' => $key]);
                }

                $seen[$key] = true;
            }

            if ($reason !== null) {
                $failed++;

                if ($failed <= $maxErrors) {
                    fputcsv($errors, [$line, $reason], ',', '"', '\\');
                }
            } else {
                // Empty cells are left out so the column defaults of the table apply.
                $buffer[] = array_filter($validator->validated(), static fn ($value): bool => $value !== null);

                if (count($buffer) >= self::CHUNK) {
                    $inserted += $this->flush($buffer, $tenantId);
                    $buffer = [];
                }
            }

            $context->progress($processed, $total, $failed);

            if ($processed % 500 === 0 && $context->shouldStop()) {
                break;
            }
        }

        fclose($stream);
        $inserted += $this->flush($buffer, $tenantId);
        $context->progress($processed, $processed, $failed, true);

        $reportPath = null;

        if ($failed > 0) {
            rewind($errors);
            $reportPath = $context->path('errors.csv');
            $context->disk()->writeStream($reportPath, $errors);
        }

        fclose($errors);
        $context->disk()->delete($path);

        return new TaskResult(['processed' => $processed, 'imported' => $inserted, 'rejected' => $failed], null, null, null, $reportPath);
    }
}
