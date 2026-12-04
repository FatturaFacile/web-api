<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Handlers;

use Modules\PlatformScalability\Contracts\TaskHandler;
use Modules\PlatformScalability\Services\DataQuery;
use Modules\PlatformScalability\Services\StreamExporter;
use Modules\PlatformScalability\Support\DataSources;
use Modules\PlatformScalability\Support\Export\RowWriters;
use Modules\PlatformScalability\Support\TaskContext;
use Modules\PlatformScalability\Support\TaskResult;

/**
 * Large exports of any DataSource in csv, json, ndjson or xml. The rows are streamed into a spill-to-disk temporary stream (flat memory) and then moved
 * to the shared task disk, so the result survives the worker and any container can serve the download.
 */
final class ExportTaskHandler implements TaskHandler
{
    public function __construct(
        private readonly DataSources $sources,
        private readonly DataQuery $queries,
        private readonly StreamExporter $exporter,
    ) {}

    public function type(): string
    {
        return 'export';
    }

    public function queue(): string
    {
        return 'reports';
    }

    public function estimateRows(array $parameters): int
    {
        $source = $this->sources->get((string) ($parameters['resource'] ?? ''));

        return $this->queries->filtered($source, $parameters)->count();
    }

    public function handle(TaskContext $context): TaskResult
    {
        $parameters = $context->parameters();
        $source = $this->sources->get((string) ($parameters['resource'] ?? ''));
        $format = (string) ($parameters['format'] ?? 'csv');
        $writer = RowWriters::make($format);
        $total = $context->task->total_rows;
        $stream = fopen('php://temp/maxmemory:1048576', 'w+b');

        if ($stream === false) {
            throw new \RuntimeException('The temporary export stream cannot be opened.');
        }

        try {
            $rows = $this->exporter->write(
                $stream,
                $source,
                $parameters,
                $format,
                fn (int $count) => $context->progress($count, $total),
                fn (): bool => $context->shouldStop(),
            );

            rewind($stream);

            $name = $source->key.'-'.now()->format('Ymd-His').'.'.$writer->extension();
            $path = $context->path($name);
            $context->disk()->writeStream($path, $stream);
        } finally {
            fclose($stream);
        }

        $context->progress($rows, $rows, 0, true);

        return new TaskResult(['rows' => $rows, 'resource' => $source->key, 'format' => $format], $path, $name, explode(';', $writer->mime())[0]);
    }
}
